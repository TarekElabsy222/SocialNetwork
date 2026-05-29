using Microsoft.EntityFrameworkCore;
using SocialNetwork.Api.Data;
using SocialNetwork.Api.Models.Entities;
using SocialNetwork.Api.Repositories.Interfaces;

namespace SocialNetwork.Api.Repositories.Implementation
{
    public class FriendRequestRepository : IFriendRequestRepository
    {
        private readonly AppDbContext _db;

        public FriendRequestRepository(AppDbContext db) => _db = db;

        public async Task<FriendRequest?> GetByIdAsync(int id) =>
            await _db.FriendRequests
                .Include(f => f.Sender)
                .Include(f => f.Receiver)
                .FirstOrDefaultAsync(f => f.Id == id);

        public async Task<FriendRequest?> GetBySenderAndReceiverAsync(int senderId, int receiverId) =>
            await _db.FriendRequests
                .Include(f => f.Sender)
                .Include(f => f.Receiver)
                .FirstOrDefaultAsync(f => f.SenderId == senderId && f.ReceiverId == receiverId);

        public async Task<List<FriendRequest>> GetPendingReceivedAsync(int userId) =>
            await _db.FriendRequests
                .Include(f => f.Sender)
                .Include(f => f.Receiver)
                .Where(f => f.ReceiverId == userId && f.Status == FriendRequestStatus.Pending)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

        public async Task<List<FriendRequest>> GetSentAsync(int userId) =>
            await _db.FriendRequests
                .Include(f => f.Sender)
                .Include(f => f.Receiver)
                .Where(f => f.SenderId == userId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

        public async Task<List<FriendRequest>> GetFriendsAsync(int userId) =>
            await _db.FriendRequests
                .Include(f => f.Sender)
                .Include(f => f.Receiver)
                .Where(f => f.Status == FriendRequestStatus.Accepted &&
                            (f.SenderId == userId || f.ReceiverId == userId))
                .ToListAsync();

        public async Task<FriendRequest> CreateAsync(FriendRequest request)
        {
            _db.FriendRequests.Add(request);
            await _db.SaveChangesAsync();
            return request;
        }

        public async Task UpdateAsync(FriendRequest request)
        {
            _db.FriendRequests.Update(request);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(FriendRequest request)
        {
            _db.FriendRequests.Remove(request);
            await _db.SaveChangesAsync();
        }
    }
}