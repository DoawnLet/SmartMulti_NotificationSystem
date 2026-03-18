namespace Notification.Application.Interfaces;

public interface IContentSecurityService
{
    string Sanitize(string? input, int maxLength);
}
