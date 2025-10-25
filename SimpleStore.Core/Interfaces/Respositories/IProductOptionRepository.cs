using Microsoft.Identity.Client;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Interfaces.Respositories {
    public interface IProductOptionRepository {
        public Task AddProductOptionAsync (ProductOption productOption);
        public Task UpdateProductOptionAsync (ProductOption productOption);
        public Task DeleteProductOptionAsync (int productOptionId);
        public Task DeleteAllProductOptionsForProductAsync (int productId);
        public Task<ProductOption?> GetProductOptionAsync (int productOptionId);
        public Task<bool> DoesProductOptionExistsAsync (int productOptionId);
        public Task<IEnumerable<ProductOption>> GetProductOptionsAsync (int page,int limit, int? productId = null,bool withDetails = false);

        public Task<int?> GetSellerIdAsync(int productOptionId);
        public Task<int?> GetUserIdAsync(int productOptionId);
    }
}
