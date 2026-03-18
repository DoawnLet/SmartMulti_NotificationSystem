using System;
using System.Collections.Generic;
using System.Text;
using Notification.Domain.Entity;
using Notification.Domain.Enum;

namespace Notification.Application.DTOs
{
    public class NotificationMessage
    {
        public Guid MessageId { get; set; }

        public Guid NotificationId { get; set; }

        public string CorrelationId { get; set; } = string.Empty;

        public Guid? UserId { get; set; }

        public NotificationType Type { get; set; }

        public NotificationChannel Channel { get; set; }

        public string Locale { get; set; } = "en-US";

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
    }
}
