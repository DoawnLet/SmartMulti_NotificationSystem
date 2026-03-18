using Microsoft.Extensions.DependencyInjection;
using Notification.Domain.Interfaces;
using Notification.Infrastructure.Auditing;
using Notification.Infrastructure.Messaging;
using Notification.Infrastructure.Repository;
using Notification.Infrastructure.Repository.Interfaces;
using Notification.Infrastructure.Security;
using Notification.Infrastructure.Templating;

namespace Notification.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserNotificationRepository, UserNotificationRepository>();
        services.AddScoped<IMessageQuery, RabbitMqPublisher>();
        services.AddScoped<INotificationTemplateService, NotificationTemplateService>();
        services.AddScoped<IContentSecurityService, ContentSecurityService>();
        services.AddScoped<IAuditLogService, AuditLogService>();

        return services;
    }
}
