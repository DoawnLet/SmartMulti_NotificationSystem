using System;

namespace Notification.Domain.Entity;

public class OutboxMessages
{
    public Guid Id { get; set; }

    public string EventType { get; set; }

    public string Payload { get; set; }

    public string? RoutingKey { get; set; }

    public DateTime OccurredAt { get; set; }
    public DateTime CreatedAtUtc { get; set; } // when inserted to outbox
    public DateTime? PublishedAtUtc { get; set; } // null = pending
    public int RetryCount { get; set; } // publish retries
    public string? LastError { get; set; } // last failure reason
    public string? CorrelationId { get; set; }
}
