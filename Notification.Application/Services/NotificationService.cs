using System.Text.Json;
using Notification.Application.DTOs;
using Notification.Application.DTOs.Requests;
using Notification.Application.Interfaces;
using Notification.Application.Observability;
using Notification.Domain.Entity;
using Notification.Domain.Interfaces;
using Notification.Infrastructure.Data;
using Notification.Infrastructure.Repository.Interfaces;

namespace Notification.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notiRepo;
        private readonly IUserRepository _userRepo;
        private readonly IUserNotificationRepository _userNotiRepo;
        private readonly AppDbContext _dbContext;
        private readonly Notification.Domain.Interfaces.INotificationTemplateService _templateService;
        private readonly Notification.Domain.Interfaces.IContentSecurityService _contentSecurityService;
        private readonly Notification.Domain.Interfaces.IAuditLogService _auditLogService;

        public NotificationService(
            INotificationRepository notiRepo,
            IUserRepository userRepo,
            IUserNotificationRepository userNotiRepo,
            AppDbContext dbContext,
            Notification.Domain.Interfaces.INotificationTemplateService templateService,
            Notification.Domain.Interfaces.IContentSecurityService contentSecurityService,
            Notification.Domain.Interfaces.IAuditLogService auditLogService
        )
        {
            _notiRepo = notiRepo;
            _userRepo = userRepo;
            _userNotiRepo = userNotiRepo;
            _dbContext = dbContext;
            _templateService = templateService;
            _contentSecurityService = contentSecurityService;
            _auditLogService = auditLogService;
        }

        public async Task CreateNotificationAsync(CreateNotificationRequest request)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();
            var messageId = Guid.NewGuid();
            var correlationId = messageId.ToString();

            var (renderedTitle, renderedContent) = string.IsNullOrWhiteSpace(request.TemplateCode)
                ? (request.Title, request.Content)
                : _templateService.Render(
                    request.TemplateCode,
                    request.Locale,
                    request.Data,
                    request.Title,
                    request.Content
                );

            var safeTitle = _contentSecurityService.Sanitize(renderedTitle, 200);
            var safeContent = _contentSecurityService.Sanitize(renderedContent, 4000);
            var safeData = _contentSecurityService.Sanitize(request.Data, 8000);

            var notification = new Notifications
            {
                Id = Guid.NewGuid(),
                Title = safeTitle,
                Content = safeContent,
                Type = request.Type,
                Channel = request.Channel,
                Data = safeData,
                CreatedAt = DateTime.UtcNow,
            };

            await _notiRepo.AddAsync(notification);

            var outboxPayload = new NotificationMessage
            {
                MessageId = messageId,
                NotificationId = notification.Id,
                CorrelationId = correlationId,
                UserId = request.UserId,
                Type = request.Type,
                Channel = request.Channel,
                Locale = request.Locale,
                Title = notification.Title,
                Content = notification.Content,
            };

            await _dbContext.OutboxMessages.AddAsync(
                new OutboxMessages
                {
                    Id = messageId,
                    EventType = nameof(NotificationMessage),
                    Payload = JsonSerializer.Serialize(outboxPayload),
                    RoutingKey = "notification-queue",
                    OccurredAt = DateTime.UtcNow,
                    CreatedAtUtc = DateTime.UtcNow,
                    CorrelationId = notification.Id.ToString(),
                }
            );

            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            NotificationMetrics.NotificationsCreated.Add(1);
            await _auditLogService.WriteAsync(
                action: "notification.created",
                actorId: request.ActorId,
                correlationId: correlationId,
                metadataJson: JsonSerializer.Serialize(
                    new
                    {
                        notificationId = notification.Id,
                        messageId,
                        request.UserId,
                        request.Channel,
                        request.Type,
                        request.Locale,
                        request.TemplateCode,
                    }
                )
            );
        }

        public async Task<IEnumerable<NotificationDTO>> GetUserNotificationsAsync(Guid userId)
        {
            var userNotifications = await _userNotiRepo.GetByUserIdAsync(userId);
            return userNotifications.Select(x => new NotificationDTO
            {
                Id = x.NotificationId,
                Title = x.Notification.Title,
                Content = x.Notification.Content,
                IsRead = x.IsRead,
                CreatedAt = x.Notification.CreatedAt,
            });
        }

        public async Task MarkAsReadAsync(Guid userNotificationId)
        {
            var userNotification = await _userNotiRepo.GetByIdAsync(userNotificationId);
            userNotification.IsRead = true;
            userNotification.ReadAt = DateTime.UtcNow;
            await _userNotiRepo.UpdateAsync(userNotification);

            await _auditLogService.WriteAsync(
                action: "notification.read",
                actorId: userNotification.UserId.ToString(),
                correlationId: userNotification.NotificationId.ToString(),
                metadataJson: JsonSerializer.Serialize(
                    new
                    {
                        userNotificationId,
                        userNotification.UserId,
                        userNotification.NotificationId,
                        userNotification.ReadAt,
                    }
                )
            );
        }
    }
}
