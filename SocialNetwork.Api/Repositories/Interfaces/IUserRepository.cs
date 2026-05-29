namespace SocialNetwork.Api.Repositories.Interfaces
{
    public interface IUserRepository
    {
        public Task<User?> GetByIdAsync(int id);
        public Task<User?> GetByEmailAsync(string email);
        public Task<User?> GetByUsernameAsync(string username);
        public Task<bool> EmailExistsAsync(string email);
        public Task<bool> UsernameExistsAsync(string username);
        public Task<User> CreateAsync(User user);
        public Task UpdateAsync(User user);
        public Task<List<User>> SearchAsync(string query);
    }
}
