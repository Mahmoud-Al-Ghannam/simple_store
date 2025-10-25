using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Interfaces.Respositories {
    public interface IBrandRepository {
        public Task AddBrandAsync(Brand brand);
        public Task DeleteBrandAsync(int brandId);
        public Task UpdateBrandAsync(Brand brand);
        public Task<IEnumerable<Brand>> GetBrandsAsync(int page, int limit);
        public Task<Brand?> GetBrandAsync(int brandId);
        public Task<bool> DoesBrandExistsAsync(int brandId);
    }
}
