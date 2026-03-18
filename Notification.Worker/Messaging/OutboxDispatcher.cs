using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Notification.Application.DTOs;
using Notification.Application.Observability;
using Notification.Domain.Interfaces;
using Notification.Infrastructure.Data;

namespace Notification.Worker.Messaging;

public class OutboxDispatcher : BackgroundService
{
    private const int BatchSize = 100;
    private const int MaxRetryCount = 20;
    private static readonly TimeSpan IdleDelay = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan BusyDelay = TimeSpan.FromMilliseconds(300);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxDispatcher> _logger;

    public OutboxDispatcher(IServiceScopeFactory scopeFactory, ILogger<OutboxDispatcher> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var processedCount = 0;

            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var publisher = scope.ServiceProvider.GetRequiredService<IMessageQuery>();

            var pendingMessages = await dbContext
                .OutboxMessages.Where(x => x.PublishedAtUtc == null && x.RetryCount < MaxRetryCount)
                .OrderBy(x => x.CreatedAtUtc)
                .Take(BatchSize)
                .ToListAsync(stoppingToken);

            foreach (var outboxMessage in pendingMessages)
            {
                try
                {
                    if (outboxMessage.EventType != nameof(NotificationMessage))
                    {
                        throw new InvalidOperationException(
                            $"Unsupported event type '{outboxMessage.EventType}' in outbox."
                        );
                    }

                    var payload = JsonSerializer.Deserialize<NotificationMessage>(
                        outboxMessage.Payload
                    );
                    if (payload is null)
                    {
                        throw new InvalidOperationException(
                            "Outbox payload cannot be deserialized."
                        );
                    }

                    await publisher.PublishAsync(payload);

                    outboxMessage.PublishedAtUtc = DateTime.UtcNow;
                    outboxMessage.LastError = null;
                    processedCount++;
                    NotificationMetrics.OutboxPublished.Add(1);
                }
                catch (Exception ex)
                {
                    outboxMessage.RetryCount += 1;
                    outboxMessage.LastError =
                        ex.Message.Length > 2000 ? ex.Message[..2000] : ex.Message;
                }
            }

            if (pendingMessages.Count > 0)
            {
                await dbContext.SaveChangesAsync(stoppingToken);

                if (processedCount > 0)
                {
                    _logger.LogInformation(
                        "Outbox dispatcher processed {ProcessedCount}/{TotalCount} messages.",
                        processedCount,
                        pendingMessages.Count
                    );
                }
            }

            await Task.Delay(pendingMessages.Count == 0 ? IdleDelay : BusyDelay, stoppingToken);
        }
    }
}
