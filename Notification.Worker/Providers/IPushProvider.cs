namespace Notification.Worker.Providers;

public interface IPushProvider
{
    Task<bool> SendToUserTopicAsync(
        Guid userId,
        string title,
        string content,
        CancellationToken cancellationToken
    );
}
