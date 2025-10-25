using Microsoft.EntityFrameworkCore;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces.Respositories;
using SimpleStore.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Repositories {
    public class SellerRepository : ISellerRepository {

        private readonly ApplicationDbContext _dbContext;

        public SellerRepository(ApplicationDbContext dbContext) {
            _dbContext = dbContext;
        }

        public async Task AddSellerAsync(Seller seller) {
            seller.SellerId = 0;
            seller.UserId = 0;
            await _dbContext.AddAsync(seller);
        }

        public async Task<bool> DoesSellerExistsAsync(int sellerId) {
            return await _dbContext.Sellers.AnyAsync(s => s.SellerId == sellerId);
        }

        public async Task<bool> DoesSellerExistsByUserIdAsync(int userId) {
            return await _dbContext.Sellers.AnyAsync(s => s.UserId == userId);
        }

        public async Task<Seller?> GetSellerAsync(int sellerId) {
            return await _dbContext.Sellers.Include(s=>s.User).FirstOrDefaultAsync(s => s.SellerId == sellerId);
        }

        public async Task<Seller?> GetSellerByUserIdAsync(int userId) {
            return await _dbContext.Sellers.Include(s => s.User).FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<Seller?> GetSellerByUsernameAsync(string username) {
            return await _dbContext.Sellers.Include(s => s.User).FirstOrDefaultAsync(s => s.User.Username.ToLower() == username);
        }

        public async Task<IEnumerable<Seller>> GetSellersAsync(int page, int limit) {
            IEnumerable<Seller> sellers = await _dbContext.Sellers.Skip((page-1) * limit).Take(limit)
                .Include(s => s.User).ToListAsync();

            return sellers;
        }

        public Task UpdateSellerAsync(Seller seller) {
            _dbContext.Sellers.Update(seller);
            _dbContext.Entry(seller.User).Property(u => u.CreatedAt).IsModified = false;
            return Task.CompletedTask;
        }
    }
}
