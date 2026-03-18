using System;
using Microsoft.EntityFrameworkCore;
using Notification.Domain.Entity;
using Notification.Infrastructure.Data;
using Notification.Infrastructure.Repository.Interfaces;

namespace Notification.Infrastructure.Repository;

public class NotificationRepository : INotificationRepository
{
    public readonly AppDbContext _context;

    public NotificationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Notifications> GetByIdAsync(Guid id)
    {
        return await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id);
    }

    public async Task<IEnumerable<Notifications>> GetAllAsync()
    {
        return await _context.Notifications.ToListAsync();
    }

    public async Task AddAsync(Notifications notification)
    {
        await _context.Notifications.AddAsync(notification);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Notifications notification)
    {
        _context.Notifications.Update(notification);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        // await _context.Notifications.Where(n => n.Id == id).ExecuteDeleteAsync();
        // await _context.SaveChangesAsync();

        var notification = await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id);
        if (notification != null)
        {
            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();
        }
    }
}
