using System;

namespace Notification.Domain.Entity;

public class NotificationPreference
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public bool EmailEnabled { get; set; }

    public bool PushEnabled { get; set; }

    public bool InAppEnabled { get; set; }

    public bool SmsEnabled { get; set; }

    public bool MarketingEnabled { get; set; }

    public bool SystemEnabled { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Navigation
    public User User { get; set; }
}
