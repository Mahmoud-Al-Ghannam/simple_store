using Microsoft.EntityFrameworkCore;
using SimpleStore.Core.Constants.Enums;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces.Respositories;
using SimpleStore.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Repositories {
    public class UserRepository : IUserRepository {

        private readonly ApplicationDbContext _dbContext;

        public UserRepository(ApplicationDbContext dbContext) {
            _dbContext = dbContext;
        }

        public async Task AddUserAsync(User user) {
            user.UserId = 0;
            await _dbContext.AddAsync(user);
        }

        public async Task<bool> DoesUserExistsAsync(int userId) {
            return await _dbContext.Users.AnyAsync(u => u.UserId == userId);
        }

        public async Task<bool> DoesUserExistsByUsernameAsync(string username) {
            return await _dbContext.Users.AnyAsync(u => u.Username.ToLower() == username.ToLower());
        }

        public async Task<User?> GetUserAsync(int userId) {
            return await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<User?> GetUserByUsernameAsync(string username) {
            return await _dbContext.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
        }

        public async Task<IEnumerable<UserRoles>> GetUserRolesAsync(int userId) {
            List<UserRoles> roles = new List<UserRoles>();

            User? user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (await _dbContext.Sellers.AnyAsync(s => s.UserId == userId))
                roles.Add(UserRoles.Seller);

            if (user != null && user.IsAdmin) 
                roles.Add(UserRoles.Admin);
            
            return roles;
        }

        public async Task<IEnumerable<User>> GetUsersAsync(int page, int limit) {
            return await _dbContext.Users.Skip((page-1)*limit).Take(limit).ToListAsync(); 
        }

        public Task UpdateUserAsync(User user) {
            _dbContext.Users.Update(user);
            _dbContext.Entry(user).Property(u => u.CreatedAt).IsModified = false;
            return Task.CompletedTask;
        }
    }
}
