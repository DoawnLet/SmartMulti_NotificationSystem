namespace Notification.Domain.Interfaces;

public interface IAuditLogService
{
    Task WriteAsync(string action, string? actorId, string? correlationId, string? metadataJson);
}
