using System.Collections.Concurrent;

namespace Notification.Worker.Resilience;

public class InMemoryCircuitBreaker : ICircuitBreaker
{
    private enum CircuitState
    {
        Closed,
        Open,
        HalfOpen,
    }

    private sealed class CircuitEntry
    {
        public CircuitState State { get; set; } = CircuitState.Closed;
        public int ConsecutiveFailures { get; set; }
        public DateTime OpenUntilUtc { get; set; }
        public int HalfOpenCalls { get; set; }
        public object SyncRoot { get; } = new();
    }

    private readonly IConfiguration _configuration;
    private readonly ILogger<InMemoryCircuitBreaker> _logger;
    private readonly ConcurrentDictionary<string, CircuitEntry> _entries = new();

    public InMemoryCircuitBreaker(
        IConfiguration configuration,
        ILogger<InMemoryCircuitBreaker> logger
    )
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<bool> ExecuteAsync(
        string key,
        Func<CancellationToken, Task<bool>> action,
        CancellationToken cancellationToken
    )
    {
        var entry = _entries.GetOrAdd(key, _ => new CircuitEntry());
        var threshold = GetInt("CircuitBreaker:FailureThreshold", 5);
        var openSeconds = GetInt("CircuitBreaker:OpenSeconds", 30);
        var halfOpenMaxCalls = GetInt("CircuitBreaker:HalfOpenMaxCalls", 1);

        lock (entry.SyncRoot)
        {
            if (entry.State == CircuitState.Open)
            {
                if (DateTime.UtcNow < entry.OpenUntilUtc)
                {
                    _logger.LogWarning(
                        "Circuit breaker short-circuited provider {ProviderKey}. Open until {OpenUntilUtc}.",
                        key,
                        entry.OpenUntilUtc
                    );
                    return false;
                }

                entry.State = CircuitState.HalfOpen;
                entry.HalfOpenCalls = 0;
            }

            if (entry.State == CircuitState.HalfOpen && entry.HalfOpenCalls >= halfOpenMaxCalls)
            {
                _logger.LogWarning(
                    "Circuit breaker half-open quota reached for provider {ProviderKey}.",
                    key
                );
                return false;
            }

            if (entry.State == CircuitState.HalfOpen)
            {
                entry.HalfOpenCalls += 1;
            }
        }

        bool success;
        try
        {
            success = await action(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Provider {ProviderKey} call threw exception.", key);
            success = false;
        }

        lock (entry.SyncRoot)
        {
            if (success)
            {
                if (entry.State != CircuitState.Closed)
                {
                    _logger.LogInformation(
                        "Circuit breaker closed again for provider {ProviderKey}.",
                        key
                    );
                }

                entry.State = CircuitState.Closed;
                entry.ConsecutiveFailures = 0;
                entry.HalfOpenCalls = 0;
                entry.OpenUntilUtc = default;
                return true;
            }

            entry.ConsecutiveFailures += 1;

            if (entry.State == CircuitState.HalfOpen || entry.ConsecutiveFailures >= threshold)
            {
                entry.State = CircuitState.Open;
                entry.OpenUntilUtc = DateTime.UtcNow.AddSeconds(openSeconds);
                entry.HalfOpenCalls = 0;

                _logger.LogWarning(
                    "Circuit breaker opened for provider {ProviderKey}. Failures={Failures}, open {OpenSeconds}s.",
                    key,
                    entry.ConsecutiveFailures,
                    openSeconds
                );
            }
        }

        return false;
    }

    private int GetInt(string key, int defaultValue)
    {
        return _configuration.GetValue<int?>(key) ?? defaultValue;
    }
}
