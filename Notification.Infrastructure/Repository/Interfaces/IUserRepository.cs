using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Notification.Domain.Entity;

namespace Notification.Infrastructure.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(Guid id);

        Task<User> GetByEmailAsync(string email);

        Task<IEnumerable<User>> GetAllAsync();

        Task AddAsync(User user);

        Task UpdateAsync(User user);

        Task DeleteAsync(Guid id);
    }
}