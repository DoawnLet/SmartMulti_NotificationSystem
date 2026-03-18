using Notification.Application.DTOs;
using Notification.Domain.Entity;
using Notification.Domain.Enum;
using Notification.Worker.Providers;

namespace Notification.Worker.Channels;

public class PushChannelSender : INotificationChannelSender
{
    private readonly IPushProvider _pushProvider;
    private readonly ILogger<PushChannelSender> _logger;

    public PushChannelSender(IPushProvider pushProvider, ILogger<PushChannelSender> logger)
    {
        _pushProvider = pushProvider;
        _logger = logger;
    }

    public NotificationChannel Channel => NotificationChannel.Push;

    public async Task<IReadOnlyCollection<User>> SendAsync(
        NotificationMessage message,
        IReadOnlyCollection<User> users,
        CancellationToken cancellationToken
    )
    {
        var failedUsers = new List<User>();

        foreach (var user in users)
        {
            var sent = await _pushProvider.SendToUserTopicAsync(
                user.Id,
                message.Title,
                message.Content,
                cancellationToken
            );

            if (!sent)
            {
                failedUsers.Add(user);
                continue;
            }

            _logger.LogInformation(
                "Push notification sent to user topic user-{UserId} for notification {NotificationId}",
                user.Id,
                message.NotificationId
            );
        }

        return failedUsers;
    }
}
