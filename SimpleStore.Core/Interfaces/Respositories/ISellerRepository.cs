using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Interfaces.Respositories {
    public interface ISellerRepository {
        public Task AddSellerAsync(Seller seller);
        public Task<IEnumerable<Seller>> GetSellersAsync(int page, int limit);
        public Task<Seller?> GetSellerAsync(int sellerId);
        public Task<Seller?> GetSellerByUserIdAsync(int userId);
        public Task<Seller?> GetSellerByUsernameAsync(string username);
        public Task<bool> DoesSellerExistsAsync(int sellerId);
        public Task<bool> DoesSellerExistsByUserIdAsync(int userId);
        public Task UpdateSellerAsync(Seller seller);
    }
}
