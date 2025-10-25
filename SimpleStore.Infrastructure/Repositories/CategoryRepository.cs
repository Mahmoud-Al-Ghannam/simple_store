using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces.Respositories;
using SimpleStore.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimpleStore.Core.DTOs.TranslationDTOs;

namespace SimpleStore.Infrastructure.Repositories {
    public class CategoryRepository : ICategoryRepository {

        private readonly ApplicationDbContext _dbContext;

        public CategoryRepository(ApplicationDbContext dbContext) {
            _dbContext = dbContext;
        }

        public async Task AddCategoryAsync(Category category) {
            category.CategoryId = 0;
            await _dbContext.AddAsync(category);
        }

        public async Task DeleteCategoryAsync(int categoryId) {
            await _dbContext.Categories.Where(c => c.CategoryId == categoryId).ExecuteDeleteAsync();
        }

        public async Task<bool> DoesCategoryExistsAsync(int categoryId) {
            return await _dbContext.Categories.AnyAsync(c => c.CategoryId == categoryId);
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync(int page, int limit) {
            var categoriesWithTranslations = await _dbContext.Categories
                .GroupJoin(
                    _dbContext.Translations.Where(t => t.EntityType.ToLower() == nameof(Category).ToLower()),
                    c => c.CategoryId,
                    t => t.EntityId,
                    (c,t) => new {Category = c,Translations = t}
                )
                .Skip((page-1)*limit).Take(limit).ToListAsync();

            IEnumerable<Category> categories = categoriesWithTranslations.Select(item => new Category() { 
                CategoryId = item.Category.CategoryId,
                ParentCategoryId = item.Category.ParentCategoryId,
                ParentCategory = item.Category.ParentCategory,
                Translations = item.Translations.GroupBy(t => t.LanguageCode).Select(groupFieldsTranslationsForLanguage => {
                    List<Translation> fieldsTranslationsForLanguage = groupFieldsTranslationsForLanguage.ToList();
                    return new CategoryTranslationDTO() {
                        LanguageCode = groupFieldsTranslationsForLanguage.Key,
                        Name = fieldsTranslationsForLanguage.FirstOrDefault(t => t.FieldName.ToLower() == nameof(CategoryTranslationDTO.Name).ToLower())?.FieldValue ?? string.Empty,
                    };
                })
            });
            
            return categories;
        }

        public async Task<Category?> GetCategoryAsync(int categoryId) {
            var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.CategoryId == categoryId);
            return category;
        }
    }
}
