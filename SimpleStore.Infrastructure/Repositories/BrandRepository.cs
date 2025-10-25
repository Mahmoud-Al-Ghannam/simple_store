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
    public class BrandRepository : IBrandRepository {

        private readonly ApplicationDbContext _dbContext;

        public BrandRepository(ApplicationDbContext dbContext) {
            _dbContext = dbContext;
        }

        public async Task AddBrandAsync(Brand brand) {
            brand.BrandId = 0;
            await _dbContext.AddAsync(brand);
        }

        public async Task DeleteBrandAsync(int brandId) {
            await _dbContext.Brands.Where(b => b.BrandId == brandId).ExecuteDeleteAsync();
        }

        public async Task<bool> DoesBrandExistsAsync(int brandId) {
            return await _dbContext.Brands.AnyAsync(c => c.BrandId == brandId);
        }

        public async Task<Brand?> GetBrandAsync(int brandId) {
            var brand = await _dbContext.Brands.FirstOrDefaultAsync(b => b.BrandId == brandId);
            return brand;
        }

        public async Task<IEnumerable<Brand>> GetBrandsAsync(int page, int limit) {
            var brandsWithTranslations = await _dbContext.Brands
                .GroupJoin(
                    _dbContext.Translations.Where(t => t.EntityType.ToLower() == nameof(Brand).ToLower()),
                    b => b.BrandId,
                    t => t.EntityId,
                    (b, t) => new { Brand = b, Translations = t }
                )
                .Skip((page - 1) * limit).Take(limit).ToListAsync();

            IEnumerable<Brand> brands = brandsWithTranslations.Select(item => new Brand() {
                BrandId = item.Brand.BrandId,
                CreatedAt = item.Brand.CreatedAt,
                LogoUrl = item.Brand.LogoUrl,
                Translations = item.Translations.GroupBy(t => t.LanguageCode).Select(groupFieldsTranslationsForLanguage => {
                    List<Translation> fieldsTranslationsForLanguage = groupFieldsTranslationsForLanguage.ToList();
                    return new BrandTranslationDTO() {
                        LanguageCode = groupFieldsTranslationsForLanguage.Key,
                        Name = fieldsTranslationsForLanguage.FirstOrDefault(t => t.FieldName.ToLower() == nameof(BrandTranslationDTO.Name).ToLower())?.FieldValue ?? string.Empty,
                    };
                })
            });

            return brands;
        }

        public Task UpdateBrandAsync(Brand brand) {
            _dbContext.Update(brand);
            _dbContext.Entry(brand).Property(b => b.CreatedAt).IsModified = false;
            return Task.CompletedTask;
        }
    }
}
