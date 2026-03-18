using Notification.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notification.Infrastructure.Repository.Interfaces
{
    public interface IUserNotificationRepository
    {
        Task<UserNotification> GetByIdAsync(Guid id);

        Task<IEnumerable<UserNotification>> GetByUserIdAsync(Guid userId);

        Task AddAsync(UserNotification userNotification);

        Task AddRangeAsync(IEnumerable<UserNotification> userNotifications);

        Task UpdateAsync(UserNotification userNotification);
    }
}