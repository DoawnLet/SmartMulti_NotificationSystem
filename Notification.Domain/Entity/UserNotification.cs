using System;

namespace Notification.Domain.Entity;

public class UserNotification
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid NotificationId { get; set; }

    public bool IsRead { get; set; }

    public DateTime ReceivedAt { get; set; }

    public DateTime? ReadAt { get; set; }

    public bool IsDeleted { get; set; }

    // Navigation
    public User User { get; set; }

    public Notifications Notification { get; set; }
}