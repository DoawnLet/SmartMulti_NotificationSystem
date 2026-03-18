using Notification.Infrastructure.Security;
using Notification.Infrastructure.Templating;
using Xunit;

namespace Notification.Tests;

public class TemplateAndSecurityTests
{
    [Fact]
    public void TemplateService_Should_Render_And_Fallback_Locale()
    {
        var service = new NotificationTemplateService();

        var (title, content) = service.Render(
            templateCode: "refund_done",
            locale: "fr-FR",
            dataJson: "{\"orderId\":\"ORD-1\",\"amount\":\"$10\"}",
            fallbackTitle: "fallback",
            fallbackContent: "fallback"
        );

        Assert.Equal("Refund completed", title);
        Assert.Contains("ORD-1", content);
        Assert.Contains("$10", content);
    }

    [Fact]
    public void ContentSecurityService_Should_Remove_Script_Tag()
    {
        var service = new ContentSecurityService();

        var result = service.Sanitize("<script>alert('x')</script>Hello", 200);

        Assert.Equal("Hello", result);
    }
}
