using Microsoft.EntityFrameworkCore;
using Notification.Application.DTOs;
using Notification.Application.Observability;
using Notification.Domain.Entity;
using Notification.Infrastructure.Data;
using Notification.Worker.Channels;

namespace Notification.Worker.Consumers;

public class NotificationConsumer
{
    private readonly AppDbContext _dbContext;
    private readonly NotificationDeliveryOrchestrator _deliveryOrchestrator;
    private const string ConsumerName = nameof(NotificationConsumer);

    public NotificationConsumer(
        AppDbContext dbContext,
        NotificationDeliveryOrchestrator deliveryOrchestrator
    )
    {
        _dbContext = dbContext;
        _deliveryOrchestrator = deliveryOrchestrator;
    }

    public async Task ProcessAsync(NotificationMessage message)
    {
        var messageId =
            message.MessageId == Guid.Empty ? message.NotificationId : message.MessageId;

        var alreadyProcessed = await _dbContext.ProcessMessages.AnyAsync(x =>
            x.MessageId == messageId && x.ConsumerName == ConsumerName
        );
        if (alreadyProcessed)
        {
            NotificationMetrics.ConsumerDuplicates.Add(1);
            return;
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        await _deliveryOrchestrator.DeliverAsync(message, CancellationToken.None);

        await _dbContext.ProcessMessages.AddAsync(
            new ProcessMessage
            {
                Id = Guid.NewGuid(),
                MessageId = messageId,
                ConsumerName = ConsumerName,
                ProcessedAt = DateTime.UtcNow,
            }
        );

        try
        {
            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
            NotificationMetrics.ConsumerProcessed.Add(1);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();

            // Another worker instance may have inserted the same MessageId concurrently.
            var nowProcessed = await _dbContext.ProcessMessages.AnyAsync(x =>
                x.MessageId == messageId && x.ConsumerName == ConsumerName
            );
            if (!nowProcessed)
            {
                NotificationMetrics.ConsumerFailures.Add(1);
                throw;
            }
        }
    }
}
