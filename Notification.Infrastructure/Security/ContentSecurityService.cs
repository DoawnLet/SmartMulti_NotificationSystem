using System.Text.RegularExpressions;
using Notification.Domain.Interfaces;

namespace Notification.Infrastructure.Security;

public class ContentSecurityService : IContentSecurityService
{
    private static readonly Regex ScriptRegex = new(
        "<script.*?>.*?</script>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled
    );

    public string Sanitize(string? input, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var cleaned = ScriptRegex.Replace(input, string.Empty).Trim();
        cleaned = cleaned.Replace("\0", string.Empty);

        return cleaned.Length <= maxLength ? cleaned : cleaned[..maxLength];
    }
}
