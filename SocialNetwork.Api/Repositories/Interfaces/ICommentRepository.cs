using SocialNetwork.Api.Models.Entities;

namespace SocialNetwork.Api.Repositories.Interfaces
{
    public interface ICommentRepository
    {
        public Task<Comment?> GetByIdAsync(int id);
        public Task<List<Comment>> GetByPostIdAsync(int postId);
        public Task<Comment> CreateAsync(Comment comment);
        public Task UpdateAsync(Comment comment);
        public Task DeleteAsync(Comment comment);
    }
}
