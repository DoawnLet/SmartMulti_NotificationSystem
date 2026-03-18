using System;

namespace Notification.Domain.Entity;

public class AuditLog
{
    public Guid Id { get; set; }
    public string Action { get; set; }
    public string? ActorId { get; set; }
    public string? CorrelationId { get; set; }
    public string? MetadataJson { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
