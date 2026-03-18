using System;

namespace Notification.Application.DTOs;

public class NotificationDTO
{
    public Guid Id { get; set; }

    public string Title { get; set; }

    public string Content { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }
}
