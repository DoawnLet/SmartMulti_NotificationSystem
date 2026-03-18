using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Notification.Application.DTOs;
using Notification.Domain.Entity;
using Notification.Domain.Enum;
using Notification.Infrastructure.Data;
using Notification.Worker.Channels;
using Notification.Worker.Consumers;
using Xunit;

namespace Notification.Tests;

public class ConsumerReliabilityTests
{
    [Fact]
    public async Task Consumer_Should_Be_Idempotent_For_Same_MessageId()
    {
        await using var db = CreateContext();
        var user = SeedUser(db);
        var notification = SeedNotification(db, NotificationChannel.InApp);
        await db.SaveChangesAsync();

        var sender = new InAppChannelSender(db);
        var orchestrator = new NotificationDeliveryOrchestrator(db, new[] { sender });
        var consumer = new NotificationConsumer(db, orchestrator);

        var messageId = Guid.NewGuid();
        var message = new NotificationMessage
        {
            MessageId = messageId,
            NotificationId = notification.Id,
            UserId = user.Id,
            CorrelationId = messageId.ToString(),
            Channel = NotificationChannel.InApp,
            Type = NotificationType.System,
            Locale = "en-US",
            Title = "T",
            Content = "C",
        };

        await consumer.ProcessAsync(message);
        await consumer.ProcessAsync(message);

        Assert.Equal(1, await db.ProcessMessages.CountAsync());
        Assert.Equal(1, await db.UserNotifications.CountAsync());
    }

    [Fact]
    public async Task Consumer_Should_Fail_When_Notification_Does_Not_Exist()
    {
        await using var db = CreateContext();
        var user = SeedUser(db);
        await db.SaveChangesAsync();

        var sender = new InAppChannelSender(db);
        var orchestrator = new NotificationDeliveryOrchestrator(db, new[] { sender });
        var consumer = new NotificationConsumer(db, orchestrator);

        var messageId = Guid.NewGuid();
        var message = new NotificationMessage
        {
            MessageId = messageId,
            NotificationId = Guid.NewGuid(),
            UserId = user.Id,
            CorrelationId = messageId.ToString(),
            Channel = NotificationChannel.InApp,
            Type = NotificationType.System,
            Locale = "en-US",
            Title = "T",
            Content = "C",
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => consumer.ProcessAsync(message));
        Assert.Equal(0, await db.ProcessMessages.CountAsync());
    }

    [Fact]
    public async Task Consumer_Should_Handle_Small_Broadcast_Load()
    {
        await using var db = CreateContext();

        for (var i = 0; i < 20; i++)
        {
            db.Users.Add(
                new User
                {
                    Id = Guid.NewGuid(),
                    UserName = $"u{i}",
                    Email = $"u{i}@example.com",
                    PhoneNumber = "000",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    NotificationPreference = new NotificationPreference
                    {
                        Id = Guid.NewGuid(),
                        UserId = Guid.Empty,
                        EmailEnabled = true,
                        PushEnabled = true,
                        InAppEnabled = true,
                        SmsEnabled = true,
                        MarketingEnabled = true,
                        SystemEnabled = true,
                        UpdatedAt = DateTime.UtcNow,
                    },
                }
            );
        }

        var notification = SeedNotification(db, NotificationChannel.InApp);
        await db.SaveChangesAsync();

        var sender = new InAppChannelSender(db);
        var orchestrator = new NotificationDeliveryOrchestrator(db, new[] { sender });
        var consumer = new NotificationConsumer(db, orchestrator);

        for (var i = 0; i < 5; i++)
        {
            var msgId = Guid.NewGuid();
            await consumer.ProcessAsync(
                new NotificationMessage
                {
                    MessageId = msgId,
                    NotificationId = notification.Id,
                    UserId = null,
                    CorrelationId = msgId.ToString(),
                    Channel = NotificationChannel.InApp,
                    Type = NotificationType.System,
                    Locale = "en-US",
                    Title = "Load",
                    Content = "Test",
                }
            );
        }

        Assert.Equal(5, await db.ProcessMessages.CountAsync());
        Assert.Equal(100, await db.UserNotifications.CountAsync());
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"notif-tests-{Guid.NewGuid():N}")
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        return new AppDbContext(options);
    }

    private static User SeedUser(AppDbContext db)
    {
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            UserName = "user",
            Email = "user@example.com",
            PhoneNumber = "111",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            NotificationPreference = new NotificationPreference
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                EmailEnabled = true,
                PushEnabled = true,
                InAppEnabled = true,
                SmsEnabled = true,
                MarketingEnabled = true,
                SystemEnabled = true,
                UpdatedAt = DateTime.UtcNow,
            },
        };

        db.Users.Add(user);
        return user;
    }

    private static Notifications SeedNotification(AppDbContext db, NotificationChannel channel)
    {
        var noti = new Notifications
        {
            Id = Guid.NewGuid(),
            Title = "title",
            Content = "content",
            Data = "{}",
            Channel = channel,
            Type = NotificationType.System,
            CreatedAt = DateTime.UtcNow,
            IsBroadcast = true,
        };

        db.Notifications.Add(noti);
        return noti;
    }
}
