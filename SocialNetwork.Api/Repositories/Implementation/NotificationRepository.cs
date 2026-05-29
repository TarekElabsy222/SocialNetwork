using Microsoft.EntityFrameworkCore;
using SocialNetwork.Api.Data;
using SocialNetwork.Api.Models.Entities;
using SocialNetwork.Api.Repositories.Interfaces;

namespace SocialNetwork.Api.Repositories.Implementation
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly AppDbContext _db;

        public NotificationRepository(AppDbContext db) => _db = db;

        public async Task<List<Notification>> GetByUserIdAsync(int userId) =>
            await _db.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .ToListAsync();

        public async Task<int> GetUnreadCountAsync(int userId) =>
            await _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);

        public async Task<Notification?> GetByIdAsync(int id) =>
            await _db.Notifications.FindAsync(id);

        public async Task<Notification> CreateAsync(Notification notification)
        {
            _db.Notifications.Add(notification);
            await _db.SaveChangesAsync();
            return notification;
        }

        public async Task MarkAllReadAsync(int userId)
        {
            var notifications = await _db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var n in notifications)
                n.IsRead = true;

            await _db.SaveChangesAsync();
        }

        public async Task MarkOneReadAsync(Notification notification)
        {
            notification.IsRead = true;
            await _db.SaveChangesAsync();
        }
    }
}
