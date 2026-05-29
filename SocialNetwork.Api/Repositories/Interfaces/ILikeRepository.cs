namespace SocialNetwork.Api.Repositories.Interfaces
{
    public interface ILikeRepository
    {
        public Task<Like?> GetAsync(int userId, int postId);
        public Task<Like> CreateAsync(Like like);
        public Task DeleteAsync(Like like);
    }
}
