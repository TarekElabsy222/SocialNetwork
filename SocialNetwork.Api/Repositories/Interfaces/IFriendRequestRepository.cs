using SocialNetwork.Api.Models.Entities;

namespace SocialNetwork.Api.Repositories.Interfaces
{
    public interface IFriendRequestRepository
    {
        public Task<FriendRequest?> GetByIdAsync(int id);
        public Task<FriendRequest?> GetBySenderAndReceiverAsync(int senderId, int receiverId);
        public Task<List<FriendRequest>> GetSentAsync(int userId);
        public Task<List<FriendRequest>> GetFriendsAsync(int userId);
        public Task<FriendRequest> CreateAsync(FriendRequest request);
        public Task<List<FriendRequest>> GetPendingReceivedAsync(int userId);
        public Task UpdateAsync(FriendRequest request);
        public Task DeleteAsync(FriendRequest request);
    }
}
