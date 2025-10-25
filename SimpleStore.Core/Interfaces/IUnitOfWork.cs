using Microsoft.EntityFrameworkCore.Storage;
using SimpleStore.Core.Interfaces.Respositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Core.Interfaces {
    public interface IUnitOfWork : IDisposable {
        public ILanguageRepository Languages { get;  }
        public  ICategoryRepository Categories { get;  }
        public ITranslationRepository Translations { get;  }
        public IBrandRepository Brands { get;  }
        public IUserRepository Users { get;  }
        public ISellerRepository Sellers { get;  }
        public IRequestLogRepository RequestLogs { get;  }
        public IProductRepository Products { get;  }
        public IProductOptionRepository ProductOptions { get;  }
        public IProductOptionImageRepository ProductOptionImages { get;  }


        public Task<int> SaveChangesAsync (CancellationToken cancellationToken = default);
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
