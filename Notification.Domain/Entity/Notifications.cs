using System;
using Notification.Domain.Enum;

namespace Notification.Domain.Entity;

public class Notifications
{
    public Guid Id { get; set; }

    public string Title { get; set; }

    public string Content { get; set; }

    public NotificationType Type { get; set; }

    public NotificationChannel Channel { get; set; }

    public string Data { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ScheduledAt { get; set; }

    public bool IsBroadcast { get; set; }

    // Navigation
    public ICollection<UserNotification> UserNotifications { get; set; }
}
