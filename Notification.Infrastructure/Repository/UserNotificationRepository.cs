using Microsoft.EntityFrameworkCore;
using Notification.Domain.Entity;
using Notification.Infrastructure.Data;
using Notification.Infrastructure.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Infrastructure.Repository
{
    public class UserNotificationRepository : IUserNotificationRepository
    {
        private readonly AppDbContext _context;

        public UserNotificationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserNotification> GetByIdAsync(Guid id)
            => await _context.UserNotifications
                .Include(x => x.Notification)
                .FirstOrDefaultAsync(x => x.Id == id)
               ?? throw new KeyNotFoundException($"UserNotification {id} not found.");

        public async Task<IEnumerable<UserNotification>> GetByUserIdAsync(Guid userId)
            => await _context.UserNotifications
                .Include(x => x.Notification)
                .Where(x => x.UserId == userId && !x.IsDeleted)
                .OrderByDescending(x => x.ReceivedAt)
                .ToListAsync();

        public async Task AddAsync(UserNotification userNotification)
        {
            await _context.UserNotifications.AddAsync(userNotification);
            await _context.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<UserNotification> userNotifications)
        {
            await _context.UserNotifications.AddRangeAsync(userNotifications);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(UserNotification userNotification)
        {
            _context.UserNotifications.Update(userNotification);
            await _context.SaveChangesAsync();
        }
    }
}