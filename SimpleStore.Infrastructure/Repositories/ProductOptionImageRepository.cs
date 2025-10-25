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
    public class ProductOptionImageRepository : IProductOptionImageRepository {

        private readonly ApplicationDbContext _dbContext;

        public ProductOptionImageRepository(ApplicationDbContext dbContext) {
            _dbContext = dbContext;
        }

        public async Task AddImageAsync(ProductOptionImage image) {
            image.ProductOptionImageId = 0;
            await _dbContext.AddAsync(image);
        }

        public async Task DeleteAllImagesForProductAsync(int productId) {
            await _dbContext.ProductOptionImages
                .Include(i => i.ProductOption)
                .Where(i => i.ProductOption.ProductId == productId)
                .ExecuteDeleteAsync();
        }

        public async Task DeleteAllImagesForProductOptionAsync(int productOptionId) {
            await _dbContext.ProductOptionImages
                .Where(i => i.ProductOptionId == productOptionId)
                .ExecuteDeleteAsync();
        }

        public async Task DeleteImageAsync(int productOptionImageId) {
            await _dbContext.ProductOptionImages
                .Where(i => i.ProductOptionImageId == productOptionImageId)
                .ExecuteDeleteAsync();
        }

        public async Task<bool> DoesImageExistsAsync(int productOptionImageId) {
            return await _dbContext.ProductOptionImages.AnyAsync(i => i.ProductOptionImageId == productOptionImageId);
        }

        public async Task<ProductOptionImage?> GetImageAsync(int productOptionImageId) {
            return await _dbContext.ProductOptionImages.FirstOrDefaultAsync(i => i.ProductOptionImageId == productOptionImageId);
        }

        public async Task<IEnumerable<ProductOptionImage>> GetImagesForProductOptionAsync(int productOptionId) {
            return await _dbContext.ProductOptionImages.Where(i => i.ProductOptionId == productOptionId).ToListAsync();
        }

        public async Task<int?> GetSellerIdAsync(int productOptionImageId) {
            return await _dbContext.ProductOptionImages
                .Where(i => i.ProductOptionImageId == productOptionImageId)
                .Include(i => i.ProductOption)
                .ThenInclude(o => o.Product)
                .Select(i => i.ProductOption.Product.SellerId)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetUserIdAsync(int productOptionImageId) {
            return await _dbContext.ProductOptionImages
                .Where(i => i.ProductOptionImageId == productOptionImageId)
                .Include(i => i.ProductOption)
                .ThenInclude(o => o.Product)
                .ThenInclude(p => p.Seller)
                .Select(i => i.ProductOption.Product.Seller.UserId)
                .FirstOrDefaultAsync();
        }

        public Task UpdateImageAsync(ProductOptionImage image) {
            _dbContext.Update(image);
            return Task.CompletedTask;
        }
    }
}
