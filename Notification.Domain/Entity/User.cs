using System;

namespace Notification.Domain.Entity;

public class User
{
    public Guid Id { get; set; }

    public string UserName { get; set; }

    public string Email { get; set; }

    public string PhoneNumber { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties
    public ICollection<UserNotification> UserNotifications { get; set; }

    public NotificationPreference NotificationPreference { get; set; }
}