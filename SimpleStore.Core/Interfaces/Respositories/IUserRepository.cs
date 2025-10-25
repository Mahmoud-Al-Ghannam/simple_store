using SimpleStore.Core.Constants.Enums;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Interfaces.Respositories {
    public interface IUserRepository {
        public Task AddUserAsync(User user);
        public Task UpdateUserAsync(User user);
        public Task<IEnumerable<User>> GetUsersAsync(int page, int limit);
        public Task<User?> GetUserAsync(int userId);
        public Task<User?> GetUserByUsernameAsync(string username);
        public Task<bool> DoesUserExistsAsync(int userId);
        public Task<bool> DoesUserExistsByUsernameAsync(string username);

        public Task<IEnumerable<UserRoles>> GetUserRolesAsync(int userId);
    }
}
