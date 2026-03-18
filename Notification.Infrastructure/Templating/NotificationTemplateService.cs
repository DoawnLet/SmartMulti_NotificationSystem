using System.Text.Json;
using Notification.Domain.Interfaces;

namespace Notification.Infrastructure.Templating;

public class NotificationTemplateService : INotificationTemplateService
{
    private static readonly Dictionary<string, (string Title, string Content)> Templates = new()
    {
        ["return_approved:en-US"] = (
            "Return approved",
            "Your return request for order {{orderId}} has been approved."
        ),
        ["return_approved:vi-VN"] = (
            "Yeu cau doi tra da duoc duyet",
            "Yeu cau doi tra cho don {{orderId}} da duoc duyet."
        ),
        ["refund_done:en-US"] = (
            "Refund completed",
            "Your refund {{amount}} for order {{orderId}} has been completed."
        ),
        ["refund_done:vi-VN"] = (
            "Hoan tien thanh cong",
            "Khoan hoan tien {{amount}} cho don {{orderId}} da hoan tat."
        ),
    };

    public (string Title, string Content) Render(
        string templateCode,
        string locale,
        string? dataJson,
        string fallbackTitle,
        string fallbackContent
    )
    {
        var key = $"{templateCode}:{locale}";
        if (
            !Templates.TryGetValue(key, out var template)
            && !Templates.TryGetValue($"{templateCode}:en-US", out template)
        )
        {
            return (fallbackTitle, fallbackContent);
        }

        var tokens = ParseTokens(dataJson);
        return (ApplyTokens(template.Title, tokens), ApplyTokens(template.Content, tokens));
    }

    private static Dictionary<string, string> ParseTokens(string? dataJson)
    {
        if (string.IsNullOrWhiteSpace(dataJson))
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        try
        {
            var parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(dataJson);
            return parsed ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private static string ApplyTokens(string template, IReadOnlyDictionary<string, string> tokens)
    {
        var rendered = template;
        foreach (var token in tokens)
        {
            rendered = rendered.Replace(
                "{{" + token.Key + "}}",
                token.Value,
                StringComparison.OrdinalIgnoreCase
            );
        }

        return rendered;
    }
}
