using Notification.Domain.Entity;
using Notification.Domain.Interfaces;
using Notification.Infrastructure.Data;

namespace Notification.Infrastructure.Auditing;

public class AuditLogService : IAuditLogService
{
    private readonly AppDbContext _dbContext;

    public AuditLogService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task WriteAsync(
        string action,
        string? actorId,
        string? correlationId,
        string? metadataJson
    )
    {
        await _dbContext.AuditLogs.AddAsync(
            new AuditLog
            {
                Id = Guid.NewGuid(),
                Action = action,
                ActorId = actorId,
                CorrelationId = correlationId,
                MetadataJson = metadataJson,
                CreatedAtUtc = DateTime.UtcNow,
            }
        );

        await _dbContext.SaveChangesAsync();
    }
}
