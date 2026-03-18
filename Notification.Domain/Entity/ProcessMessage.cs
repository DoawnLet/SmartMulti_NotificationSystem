using System;

namespace Notification.Domain.Entity;

public class ProcessMessage
{
    public Guid Id { get; set; }

    public Guid MessageId { get; set; }

    public string ConsumerName { get; set; }
    public DateTime ProcessedAt { get; set; }
}
