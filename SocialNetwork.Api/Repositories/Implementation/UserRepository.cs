using Microsoft.EntityFrameworkCore;
using SocialNetwork.Api.Data;
using SocialNetwork.Api.Repositories.Interfaces;

namespace SocialNetwork.Api.Repositories.Implementation
{
    public class UserRepository : IUserRepository
    {

        #region Fields
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) => _db = db;
        #endregion

        #region Handle Functions
        public async Task<User> CreateAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<bool> EmailExistsAsync(string email) =>
        await _db.Users.AnyAsync(u => u.Email == email);

        public async Task<User?> GetByEmailAsync(string email) =>
        await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        public async Task<User?> GetByIdAsync(int id) => await _db.Users.FindAsync(id);

        public async Task<User?> GetByUsernameAsync(string username) =>
           await _db.Users.FirstOrDefaultAsync(u => u.Username == username);

        public async Task<List<User>> SearchAsync(string query) =>
        await _db.Users
            .Where(u => u.Username.Contains(query) || u.Email.Contains(query))
            .Take(20)
            .ToListAsync();

        public async Task UpdateAsync(User user)
        {
            _db.Users.Update(user);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> UsernameExistsAsync(string username) =>
            await _db.Users.AnyAsync(u => u.Username == username);
        
        #endregion
    }
}
