using SocialNetwork.Api.Models.Entities;

namespace SocialNetwork.Api.Repositories.Interfaces
{
    public interface INotificationRepository
    {
        public Task<List<Notification>> GetByUserIdAsync(int userId);
        public Task<int> GetUnreadCountAsync(int userId);
        public Task<Notification?> GetByIdAsync(int id);
        public Task MarkAllReadAsync(int userId);
        public Task MarkOneReadAsync(Notification notification);
        public Task<Notification> CreateAsync(Notification notification);
    }
}
