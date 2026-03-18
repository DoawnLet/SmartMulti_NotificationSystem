using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Notification.Application.DTOs;
using Notification.Application.Observability;
using Notification.Worker.Consumers;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Notification.Worker.Messaging;

public class RabbitMqListener : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<RabbitMqListener> _logger;

    private const string QueueName = "notification-queue";
    private const string RetryQueueName = "notification-retry-queue";
    private const string DeadLetterQueueName = "notification-dead-letter-queue";
    private const string RetryHeader = "x-retry-count";

    private readonly int _maxRetryCount;
    private readonly int _baseRetryDelaySeconds;

    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqListener(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<RabbitMqListener> logger
    )
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
        _maxRetryCount = _configuration.GetValue<int?>("RabbitMQ:MaxRetryCount") ?? 5;
        _baseRetryDelaySeconds =
            _configuration.GetValue<int?>("RabbitMQ:BaseRetryDelaySeconds") ?? 5;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:Host"] ?? "localhost",
            UserName = _configuration["RabbitMQ:Username"] ?? "guest",
            Password = _configuration["RabbitMQ:Password"] ?? "guest",
        };

        _connection = await factory.CreateConnectionAsync(cancellationToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await _channel.QueueDeclareAsync(
            queue: DeadLetterQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken
        );

        var retryQueueArgs = new Dictionary<string, object?>
        {
            ["x-dead-letter-exchange"] = string.Empty,
            ["x-dead-letter-routing-key"] = QueueName,
        };

        await _channel.QueueDeclareAsync(
            queue: RetryQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: retryQueueArgs,
            cancellationToken: cancellationToken
        );

        var mainQueueArgs = new Dictionary<string, object?>
        {
            ["x-dead-letter-exchange"] = string.Empty,
            ["x-dead-letter-routing-key"] = DeadLetterQueueName,
        };

        await _channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: mainQueueArgs,
            cancellationToken: cancellationToken
        );

        await base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new AsyncEventingBasicConsumer(_channel!);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var message = JsonSerializer.Deserialize<NotificationMessage>(json);

                if (message is not null)
                {
                    using var scope = _scopeFactory.CreateScope();
                    var processor =
                        scope.ServiceProvider.GetRequiredService<NotificationConsumer>();
                    await processor.ProcessAsync(message);
                }

                await _channel!.BasicAckAsync(ea.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                var retryCount = GetRetryCount(ea.BasicProperties?.Headers);
                NotificationMetrics.ConsumerFailures.Add(1);

                if (retryCount >= _maxRetryCount)
                {
                    _logger.LogError(
                        ex,
                        "Message moved to DLQ after max retries ({RetryCount}). DeliveryTag={DeliveryTag}",
                        retryCount,
                        ea.DeliveryTag
                    );
                    NotificationMetrics.DeadLettered.Add(1);
                    await _channel!.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false);
                    return;
                }

                var delaySeconds = (int)Math.Pow(2, retryCount) * _baseRetryDelaySeconds;
                var retryProps = new BasicProperties
                {
                    Persistent = true,
                    Expiration = (delaySeconds * 1000).ToString(),
                    Headers = CopyHeaders(ea.BasicProperties?.Headers),
                };

                retryProps.Headers ??= new Dictionary<string, object?>();
                retryProps.Headers[RetryHeader] = retryCount + 1;
                NotificationMetrics.RetryScheduled.Add(1);

                _logger.LogWarning(
                    ex,
                    "Retrying message. Attempt={Attempt} DelaySeconds={DelaySeconds} DeliveryTag={DeliveryTag}",
                    retryCount + 1,
                    delaySeconds,
                    ea.DeliveryTag
                );

                await _channel!.BasicPublishAsync(
                    exchange: string.Empty,
                    routingKey: RetryQueueName,
                    mandatory: false,
                    basicProperties: retryProps,
                    body: ea.Body
                );

                await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            }
        };

        await _channel!.BasicConsumeAsync(queue: QueueName, autoAck: false, consumer: consumer);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_channel is not null)
            await _channel.CloseAsync(cancellationToken);
        if (_connection is not null)
            await _connection.CloseAsync(cancellationToken);
        await base.StopAsync(cancellationToken);
    }

    private static int GetRetryCount(IDictionary<string, object?>? headers)
    {
        if (headers is null || !headers.TryGetValue(RetryHeader, out var raw) || raw is null)
        {
            return 0;
        }

        return raw switch
        {
            byte b => b,
            sbyte sb => sb,
            short s => s,
            ushort us => us,
            int i => i,
            uint ui => (int)ui,
            long l => (int)l,
            ulong ul => (int)ul,
            byte[] bytes when int.TryParse(Encoding.UTF8.GetString(bytes), out var parsed) =>
                parsed,
            _ => 0,
        };
    }

    private static Dictionary<string, object?> CopyHeaders(IDictionary<string, object?>? headers)
    {
        return headers is null
            ? new Dictionary<string, object?>()
            : headers.ToDictionary(k => k.Key, v => v.Value);
    }
}
