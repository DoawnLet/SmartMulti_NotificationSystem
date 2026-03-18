namespace Notification.Domain.Interfaces;

public interface IMessageQuery
{
    Task PublishAsync<T>(T message);
}
