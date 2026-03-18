using System;
using Notification.Domain.Entity;
using Notification.Domain.Enum;

namespace Notification.Application.DTOs.Requests;

public class CreateNotificationRequest
{
    public Guid? UserId { get; set; }

    public string? ActorId { get; set; }

    public string Locale { get; set; } = "en-US";

    public string? TemplateCode { get; set; }

    public string Title { get; set; }

    public string Content { get; set; }

    public NotificationType Type { get; set; }

    public NotificationChannel Channel { get; set; }

    public string Data { get; set; }
}
