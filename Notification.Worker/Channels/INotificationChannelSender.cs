using Notification.Application.DTOs;
using Notification.Domain.Entity;
using Notification.Domain.Enum;

namespace Notification.Worker.Channels;

public interface INotificationChannelSender
{
    NotificationChannel Channel { get; }

    Task<IReadOnlyCollection<User>> SendAsync(
        NotificationMessage message,
        IReadOnlyCollection<User> users,
        CancellationToken cancellationToken
    );
}
