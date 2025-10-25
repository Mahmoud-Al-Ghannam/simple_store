using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Interfaces.Respositories {
    public interface IProductRepository {
        public Task AddProductAsync(Product product);
        public Task UpdateProductAsync(Product product);
        public Task DeleteProductAsync(int productId);
        public Task<Product?> GetProductAsync(int productId,bool withDetails = false);
        public Task<bool> DoesProductExistsAsync(int productId);
        public Task<IEnumerable<Product>> GetProductsAsync(int page,int limit, bool withDetails = false);

        public Task<int> GetProductOptionsCountAsync (int productId);

        public Task<int?> GetSellerIdAsync (int productId);
        public Task<int?> GetUserIdAsync (int productId);
    }
}
