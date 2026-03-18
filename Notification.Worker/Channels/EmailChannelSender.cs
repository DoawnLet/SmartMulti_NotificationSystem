using Notification.Application.DTOs;
using Notification.Domain.Entity;
using Notification.Domain.Enum;

namespace Notification.Worker.Channels;

public class EmailChannelSender : INotificationChannelSender
{
    private readonly ILogger<EmailChannelSender> _logger;

    public EmailChannelSender(ILogger<EmailChannelSender> logger)
    {
        _logger = logger;
    }

    public NotificationChannel Channel => NotificationChannel.Email;

    public Task<IReadOnlyCollection<User>> SendAsync(
        NotificationMessage message,
        IReadOnlyCollection<User> users,
        CancellationToken cancellationToken
    )
    {
        foreach (var user in users.Where(x => !string.IsNullOrWhiteSpace(x.Email)))
        {
            _logger.LogInformation(
                "Email notification queued for user {UserId} and notification {NotificationId}",
                user.Id,
                message.NotificationId
            );
        }

        return Task.FromResult<IReadOnlyCollection<User>>(Array.Empty<User>());
    }
}
