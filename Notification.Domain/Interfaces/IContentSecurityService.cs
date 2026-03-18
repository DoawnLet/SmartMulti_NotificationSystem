namespace Notification.Domain.Interfaces;

public interface IContentSecurityService
{
    string Sanitize(string? input, int maxLength);
}
