using Microsoft.EntityFrameworkCore;
using Notification.Application.DTOs;
using Notification.Application.Observability;
using Notification.Domain.Entity;
using Notification.Domain.Enum;
using Notification.Infrastructure.Data;

namespace Notification.Worker.Channels;

public class NotificationDeliveryOrchestrator
{
    private readonly AppDbContext _dbContext;
    private readonly IReadOnlyDictionary<NotificationChannel, INotificationChannelSender> _senders;

    public NotificationDeliveryOrchestrator(
        AppDbContext dbContext,
        IEnumerable<INotificationChannelSender> senders
    )
    {
        _dbContext = dbContext;
        _senders = senders.ToDictionary(x => x.Channel, x => x);
    }

    public async Task DeliverAsync(NotificationMessage message, CancellationToken cancellationToken)
    {
        var notification = await _dbContext.Notifications.FirstOrDefaultAsync(
            x => x.Id == message.NotificationId,
            cancellationToken
        );

        if (notification is null)
        {
            throw new InvalidOperationException("Notification not found for dispatch.");
        }

        var targetUsers = await ResolveUsersAsync(message, cancellationToken);

        if (!_senders.TryGetValue(notification.Channel, out var sender))
        {
            throw new InvalidOperationException(
                $"No sender configured for channel '{notification.Channel}'."
            );
        }

        var filteredUsers = ApplyPreferences(notification.Channel, notification.Type, targetUsers);

        if (filteredUsers.Count == 0)
        {
            return;
        }

        await sender.SendAsync(message, filteredUsers, cancellationToken);

        NotificationMetrics.ConsumerProcessed.Add(filteredUsers.Count);
    }

    private async Task<List<User>> ResolveUsersAsync(
        NotificationMessage message,
        CancellationToken cancellationToken
    )
    {
        if (message.UserId.HasValue)
        {
            var user = await _dbContext
                .Users.Include(x => x.NotificationPreference)
                .FirstOrDefaultAsync(x => x.Id == message.UserId.Value, cancellationToken);

            return user is null ? new List<User>() : new List<User> { user };
        }

        return await _dbContext
            .Users.Include(x => x.NotificationPreference)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    private static List<User> ApplyPreferences(
        NotificationChannel channel,
        NotificationType type,
        IReadOnlyCollection<User> users
    )
    {
        return users
            .Where(user =>
            {
                var pref = user.NotificationPreference;
                if (pref is null)
                {
                    return channel == NotificationChannel.InApp;
                }

                var channelEnabled = channel switch
                {
                    NotificationChannel.InApp => pref.InAppEnabled,
                    NotificationChannel.Email => pref.EmailEnabled,
                    NotificationChannel.Push => pref.PushEnabled,
                    _ => false,
                };

                if (!channelEnabled)
                {
                    return false;
                }

                return type switch
                {
                    NotificationType.Promotion => pref.MarketingEnabled,
                    _ => pref.SystemEnabled,
                };
            })
            .ToList();
    }
}
