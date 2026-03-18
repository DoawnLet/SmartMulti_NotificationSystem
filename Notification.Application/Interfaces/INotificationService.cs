using System;
using Notification.Application.DTOs;
using Notification.Application.DTOs.Requests;

namespace Notification.Application.Interfaces;

public interface INotificationService
{
    Task CreateNotificationAsync(CreateNotificationRequest request);

    Task<IEnumerable<NotificationDTO>> GetUserNotificationsAsync(Guid userId);

    Task MarkAsReadAsync(Guid userNotificationId);
}