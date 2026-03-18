using System.Diagnostics.Metrics;

namespace Notification.Application.Observability;

public static class NotificationMetrics
{
    private static readonly Meter Meter = new("NotificationSystem", "1.0.0");

    public static readonly Counter<long> NotificationsCreated = Meter.CreateCounter<long>(
        "notifications.created"
    );

    public static readonly Counter<long> OutboxPublished = Meter.CreateCounter<long>(
        "outbox.published"
    );

    public static readonly Counter<long> ConsumerProcessed = Meter.CreateCounter<long>(
        "consumer.processed"
    );

    public static readonly Counter<long> ConsumerDuplicates = Meter.CreateCounter<long>(
        "consumer.duplicates"
    );

    public static readonly Counter<long> ConsumerFailures = Meter.CreateCounter<long>(
        "consumer.failures"
    );

    public static readonly Counter<long> RetryScheduled = Meter.CreateCounter<long>(
        "consumer.retry.scheduled"
    );

    public static readonly Counter<long> DeadLettered = Meter.CreateCounter<long>(
        "consumer.deadlettered"
    );
}
