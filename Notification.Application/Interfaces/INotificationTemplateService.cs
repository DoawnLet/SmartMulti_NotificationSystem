namespace Notification.Application.Interfaces;

public interface INotificationTemplateService
{
    (string Title, string Content) Render(
        string templateCode,
        string locale,
        string? dataJson,
        string fallbackTitle,
        string fallbackContent
    );
}
