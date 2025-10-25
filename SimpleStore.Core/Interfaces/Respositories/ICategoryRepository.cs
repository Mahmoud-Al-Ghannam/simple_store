using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Interfaces.Respositories {
    public interface ICategoryRepository {
    
        public Task AddCategoryAsync (Category category);
        public Task DeleteCategoryAsync (int categoryId);
        public Task<IEnumerable<Category>> GetCategoriesAsync (int page,int limit);
        public Task<Category?> GetCategoryAsync (int categoryId);
        public Task<bool> DoesCategoryExistsAsync (int categoryId);
    }
}
