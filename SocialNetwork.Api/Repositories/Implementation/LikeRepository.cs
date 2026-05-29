using Microsoft.EntityFrameworkCore;
using SocialNetwork.Api.Data;
using SocialNetwork.Api.Repositories.Interfaces;

namespace SocialNetwork.Api.Repositories.Implementation
{
    public class LikeRepository : ILikeRepository
    {
        private readonly AppDbContext _db;

        public LikeRepository(AppDbContext db) => _db = db;

        public async Task<Like?> GetAsync(int userId, int postId) =>
            await _db.Likes.FirstOrDefaultAsync(l => l.UserId == userId && l.PostId == postId);

        public async Task<Like> CreateAsync(Like like)
        {
            _db.Likes.Add(like);
            await _db.SaveChangesAsync();
            return like;
        }

        public async Task DeleteAsync(Like like)
        {
            _db.Likes.Remove(like);
            await _db.SaveChangesAsync();
        }
    }
}
