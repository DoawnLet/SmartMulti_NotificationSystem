using Notification.Application.DTOs;
using Notification.Domain.Entity;
using Notification.Domain.Enum;
using Notification.Infrastructure.Data;

namespace Notification.Worker.Channels;

public class InAppChannelSender : INotificationChannelSender
{
    private readonly AppDbContext _dbContext;

    public InAppChannelSender(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public NotificationChannel Channel => NotificationChannel.InApp;

    public async Task<IReadOnlyCollection<User>> SendAsync(
        NotificationMessage message,
        IReadOnlyCollection<User> users,
        CancellationToken cancellationToken
    )
    {
        var userNotifications = users.Select(u => new UserNotification
        {
            Id = Guid.NewGuid(),
            UserId = u.Id,
            NotificationId = message.NotificationId,
            IsRead = false,
            ReceivedAt = DateTime.UtcNow,
        });

        await _dbContext.UserNotifications.AddRangeAsync(userNotifications, cancellationToken);
        return Array.Empty<User>();
    }
}
