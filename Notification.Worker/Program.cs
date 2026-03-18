using Microsoft.EntityFrameworkCore;
using Notification.Domain.Interfaces;
using Notification.Infrastructure.Data;
using Notification.Infrastructure.Messaging;
using Notification.Infrastructure.Repository;
using Notification.Infrastructure.Repository.Interfaces;
using Notification.Worker.Channels;
using Notification.Worker.Consumers;
using Notification.Worker.Messaging;
using Notification.Worker.Providers;
using Notification.Worker.Resilience;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserNotificationRepository, UserNotificationRepository>();
builder.Services.AddScoped<IMessageQuery, RabbitMqPublisher>();
builder.Services.AddSingleton<ICircuitBreaker, InMemoryCircuitBreaker>();

builder.Services.AddHttpClient(
    "fcm",
    client =>
    {
        client.BaseAddress = new Uri("https://fcm.googleapis.com/");
    }
);

builder.Services.AddScoped<IPushProvider, FcmPushProvider>();

builder.Services.AddScoped<NotificationDeliveryOrchestrator>();
builder.Services.AddScoped<INotificationChannelSender, InAppChannelSender>();
builder.Services.AddScoped<INotificationChannelSender, EmailChannelSender>();
builder.Services.AddScoped<INotificationChannelSender, PushChannelSender>();
builder.Services.AddScoped<NotificationConsumer>();

builder.Services.AddHostedService<RabbitMqListener>();
builder.Services.AddHostedService<OutboxDispatcher>();

var host = builder.Build();
await host.RunAsync();
