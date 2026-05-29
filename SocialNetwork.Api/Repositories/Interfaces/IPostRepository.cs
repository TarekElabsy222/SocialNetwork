using SocialNetwork.Api.Models.Entities;

namespace SocialNetwork.Api.Repositories.Interfaces
{
    public interface IPostRepository
    {
        public Task<Post?> GetByIdAsync(int id);
        public Task<List<Post>> GetAllAsync(int page, int pageSize);
        public Task<List<Post>> GetByUserIdAsync(int userId);
        public Task<Post> CreateAsync(Post post);
        public Task UpdateAsync(Post post);
        public Task DeleteAsync(Post post);
    }
}
