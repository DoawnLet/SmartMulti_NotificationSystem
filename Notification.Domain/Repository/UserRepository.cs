using System;
using Notification.Domain.Repository.Interfaces;

namespace Notification.Domain.Repository;

public class UserRepository : IUserRepository
{
    public Task AddAsync(Entity.User user)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Entity.User>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Entity.User> GetByEmailAsync(string email)
    {
        throw new NotImplementedException();
    }

    public Task<Entity.User> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Entity.User user)
    {
        throw new NotImplementedException();
    }
}
