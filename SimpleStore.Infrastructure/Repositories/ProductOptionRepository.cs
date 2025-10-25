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
    public class ProductOptionRepository : IProductOptionRepository {

        private readonly ApplicationDbContext _dbContext;

        public ProductOptionRepository(ApplicationDbContext dbContext) {
            _dbContext = dbContext;
        }

        public async Task AddProductOptionAsync(ProductOption productOption) {
            productOption.ProductOptionId = 0;
            await _dbContext.AddAsync(productOption);
        }

        public async Task DeleteAllProductOptionsForProductAsync(int productId) {
            await _dbContext.ProductOptions
                .Where(o => o.ProductId == productId)
                .ExecuteDeleteAsync();
        }

        public async Task DeleteProductOptionAsync(int productOptionId) {
            await _dbContext.ProductOptions
                .Where(o => o.ProductOptionId == productOptionId)
                .ExecuteDeleteAsync();
        }

        public async Task<bool> DoesProductOptionExistsAsync(int productOptionId) {
            return await _dbContext.ProductOptions.AnyAsync(o => o.ProductOptionId == productOptionId);
        }

        public async Task<ProductOption?> GetProductOptionAsync(int productOptionId) {
            return await _dbContext.ProductOptions
                .Where(o => o.ProductOptionId == productOptionId)
                .Include(o => o.ProductOptionImages)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<ProductOption>> GetProductOptionsAsync(int page, int limit, int? productId = null, bool withDetails = false) {
            var query = _dbContext.ProductOptions.Where(o => (productId == null || o.ProductId == productId));
            if (withDetails) {
                query = query.Include(o => o.ProductOptionImages);
            }

            return await query.Skip((page - 1) * limit).Take(limit).ToListAsync();
        }

        public async Task<int?> GetSellerIdAsync(int productOptionId) {
            return await _dbContext.ProductOptions
                .Where(i => i.ProductOptionId == productOptionId)
                .Include(o => o.Product)
                .Select(o => o.Product.SellerId)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetUserIdAsync(int productOptionId) {
            return await _dbContext.ProductOptions
                .Where(i => i.ProductOptionId == productOptionId)
                .Include(o => o.Product)
                .ThenInclude(p => p.Seller)
                .Select(o => o.Product.Seller.UserId)
                .FirstOrDefaultAsync();
        }

        public Task UpdateProductOptionAsync(ProductOption productOption) {
            _dbContext.Update(productOption);
            return Task.CompletedTask;
        }
    }
}
