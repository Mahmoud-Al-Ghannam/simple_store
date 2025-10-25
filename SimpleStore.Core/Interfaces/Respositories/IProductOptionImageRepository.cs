using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Interfaces.Respositories {
    public interface IProductOptionImageRepository {
        public Task AddImageAsync (ProductOptionImage image);
        public Task UpdateImageAsync(ProductOptionImage image);
        public Task DeleteImageAsync(int productOptionImageId);
        public Task DeleteAllImagesForProductOptionAsync(int productOptionId);
        public Task DeleteAllImagesForProductAsync(int productId);
        public Task<ProductOptionImage?> GetImageAsync(int productOptionImageId);
        public Task<bool> DoesImageExistsAsync (int productOptionImageId);
        public Task<IEnumerable<ProductOptionImage>> GetImagesForProductOptionAsync(int productOptionId);
        public Task<int?> GetSellerIdAsync (int productOptionImageId);
        public Task<int?> GetUserIdAsync (int productOptionImageId);
    }
}
