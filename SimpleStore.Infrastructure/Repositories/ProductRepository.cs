using Microsoft.EntityFrameworkCore;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces.Respositories;
using SimpleStore.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Repositories {
    public class ProductRepository : IProductRepository {

        private readonly ApplicationDbContext _dbContext;

        public ProductRepository(ApplicationDbContext dbContext) {
            _dbContext = dbContext;
        }

        public async Task AddProductAsync(Product product) {
            product.ProductId = 0;
            await _dbContext.AddAsync(product);
        }

        public async Task DeleteProductAsync(int productId) {
            await _dbContext.Products
                .Where(p => p.ProductId == productId)
                .ExecuteDeleteAsync();
        }

        public async Task<bool> DoesProductExistsAsync(int productId) {
            return await _dbContext.Products.AnyAsync(o => o.ProductId == productId);
        }

        public async Task<Product?> GetProductAsync(int productId,bool withDetails = false) {
            var query = _dbContext.Products.Where(p=> p.ProductId == productId).AsQueryable();
            if (withDetails) {
                query = query.Include(p => p.ProductOptions).ThenInclude(o => o.ProductOptionImages);
                query = query.Include(p => p.Seller).Include(p => p.Brand).Include (p => p.Category);
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task<int> GetProductOptionsCountAsync(int productId) {
            return await _dbContext.ProductOptions.Where(o => o.ProductId == productId).CountAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsAsync(int page, int limit, bool withDetails = false) {
            var query = _dbContext.Products.AsQueryable();
            if (withDetails) {
                query = query.Include(p => p.ProductOptions).ThenInclude(o => o.ProductOptionImages);
                query = query.Include(p => p.Seller).Include(p => p.Brand).Include(p => p.Category);
            }

            var productsWithTranslations = await _dbContext.Products
                .GroupJoin(
                    _dbContext.Translations.Where(t => t.EntityType.ToLower() == nameof(Product).ToLower()),
                    p => p.ProductId,
                    t => t.EntityId,
                    (p, t) => new { Product = p, Translations = t }
                )
                .Skip((page-1) * limit).Take(limit).ToListAsync();

            IEnumerable<Product> products = productsWithTranslations.Select(item => {
                var product = item.Product;
                product.Translations = item.Translations.GroupBy(t => t.LanguageCode).Select(groupFieldsTranslationsForLanguage => {
                    List<Translation> fieldsTranslationsForLanguage = groupFieldsTranslationsForLanguage.ToList();
                    return new ProductTranslationDTO() {
                        LanguageCode = groupFieldsTranslationsForLanguage.Key,
                        Name = fieldsTranslationsForLanguage.FirstOrDefault(t => t.FieldName.ToLower() == nameof(ProductTranslationDTO.Name).ToLower())?.FieldValue ?? string.Empty,
                        Description = fieldsTranslationsForLanguage.FirstOrDefault(t => t.FieldName.ToLower() == nameof(ProductTranslationDTO.Description).ToLower())?.FieldValue ?? string.Empty,
                    };
                });

                return product;
            });

            return products;
        }

        public async Task<int?> GetSellerIdAsync(int productId) {
            return await _dbContext.Products
                .Where(i => i.ProductId == productId)
                .Select(p => p.SellerId)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetUserIdAsync(int productId) {
            return await _dbContext.Products
                .Where(i => i.ProductId == productId)
                .Include(p => p.Seller)
                .Select(p => p.Seller.UserId)
                .FirstOrDefaultAsync();
        }

        public Task UpdateProductAsync(Product product) {
            _dbContext.Update(product);
            return Task.CompletedTask;
        }
    }
}
