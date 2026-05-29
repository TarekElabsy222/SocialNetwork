using Microsoft.EntityFrameworkCore;
using SocialNetwork.Api.Data;
using SocialNetwork.Api.Models.Entities;
using SocialNetwork.Api.Repositories.Interfaces;

namespace SocialNetwork.Api.Repositories.Implementation
{
    public class CommentRepository : ICommentRepository
    {
        private readonly AppDbContext _db;

        public CommentRepository(AppDbContext db) => _db = db;

        public async Task<Comment?> GetByIdAsync(int id) =>
            await _db.Comments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<List<Comment>> GetByPostIdAsync(int postId) =>
            await _db.Comments
                .Include(c => c.User)
                .Where(c => c.PostId == postId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();

        public async Task<Comment> CreateAsync(Comment comment)
        {
            _db.Comments.Add(comment);
            await _db.SaveChangesAsync();
            return comment;
        }

        public async Task DeleteAsync(Comment comment)
        {
            _db.Comments.Remove(comment);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Comment comment)
        {
            _db.Comments.Update(comment);
            await _db.SaveChangesAsync();
        }
    }
}
