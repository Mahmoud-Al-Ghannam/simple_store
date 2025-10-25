using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SimpleStore.Core.Interfaces;
using SimpleStore.Core.Interfaces.Respositories;
using SimpleStore.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Data {
    public class UnitOfWork : IUnitOfWork {

        private readonly ApplicationDbContext _dbContext;
        private IDbContextTransaction? _dbTransaction;
        public UnitOfWork(ApplicationDbContext dbContext) {
            dbContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
            _dbContext = dbContext;
            Brands = new BrandRepository(_dbContext);
            Languages = new LanguageRepository(_dbContext);
            Categories = new CategoryRepository(_dbContext);
            Translations = new TranslationRepository(_dbContext);
            Users = new UserRepository(_dbContext);
            Sellers = new SellerRepository(_dbContext);
            RequestLogs = new RequestLogRepository(_dbContext);
            Products = new ProductRepository(_dbContext);
            ProductOptions = new ProductOptionRepository(_dbContext);
            ProductOptionImages = new ProductOptionImageRepository(_dbContext);
        }

        public ILanguageRepository Languages { get; }
        public ICategoryRepository Categories { get; }
        public ITranslationRepository Translations { get; }
        public IBrandRepository Brands { get; }
        public IUserRepository Users { get; }
        public ISellerRepository Sellers { get; }
        public IRequestLogRepository RequestLogs { get; }
        public IProductRepository Products { get; }
        public IProductOptionRepository ProductOptions { get; }
        public IProductOptionImageRepository ProductOptionImages { get; }

        public async Task<IDbContextTransaction> BeginTransactionAsync() {
            _dbTransaction = await _dbContext.Database.BeginTransactionAsync();
            return _dbTransaction;
        }

        public async Task CommitTransactionAsync() {
            if (_dbTransaction == null) {
                throw new InvalidOperationException("No transation started");
            }

            try {
                await _dbContext.SaveChangesAsync();
                await _dbTransaction.CommitAsync();
            }
            catch (Exception) {
                await _dbTransaction.RollbackAsync();
                throw;
            }
            finally {
                await _dbTransaction.DisposeAsync();
                _dbTransaction = null;
            }
        }

        public void Dispose() {
            _dbTransaction?.Dispose();
            _dbTransaction = null;
            _dbContext.Dispose();
        }

        public async Task RollbackTransactionAsync() {
            if (_dbTransaction == null) return;
            try {
                await _dbTransaction.RollbackAsync();
            }
            finally {
                await _dbTransaction.DisposeAsync();
                _dbTransaction = null;
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
