namespace Notification.Worker.Resilience;

public interface ICircuitBreaker
{
    Task<bool> ExecuteAsync(
        string key,
        Func<CancellationToken, Task<bool>> action,
        CancellationToken cancellationToken
    );
}
