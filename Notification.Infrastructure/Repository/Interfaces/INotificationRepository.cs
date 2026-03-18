using System;
using Notification.Domain.Entity;

namespace Notification.Infrastructure.Repository.Interfaces;

public interface INotificationRepository
{
    Task<Notifications> GetByIdAsync(Guid id);
    Task<IEnumerable<Notifications>> GetAllAsync();

    Task AddAsync(Notifications notification);
    Task UpdateAsync(Notifications notification);
    Task DeleteAsync(Guid id);
}
