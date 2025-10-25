using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SimpleStore.Core.DTOs.TranslationDTOs;
using SimpleStore.Core.Entities;
using SimpleStore.Infrastructure.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Data {
    public class ApplicationDbContext : DbContext {

        private readonly IConfiguration _configuration;
        public ApplicationDbContext (IConfiguration configuration ) {
            this._configuration = configuration;
        }


        public DbSet<Language> Languages { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Seller> Sellers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Translation> Translations { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductOption> ProductOptions { get; set; }
        public DbSet<ProductOptionImage> ProductOptionImages { get; set; }
        public DbSet<RequestLog> RequestLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options) {
            base.OnConfiguring(options);
            options.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Ignore<ProductTranslationDTO>();
            modelBuilder.Ignore<BrandTranslationDTO>();
            modelBuilder.Ignore<CategoryTranslationDTO>();

            new ProductEntityTypeConfiguration().Configure(modelBuilder.Entity<Product>());
            new ProductOptionEntityTypeConfiguration().Configure(modelBuilder.Entity<ProductOption>());
            new ProductOptionImageEntityTypeConfiguration().Configure(modelBuilder.Entity<ProductOptionImage>());
            new CategoryEntityTypeConfiguration().Configure(modelBuilder.Entity<Category>());
            new UserEntityTypeConfiguration().Configure(modelBuilder.Entity<User>());
            new SellerEntityTypeConfiguration().Configure(modelBuilder.Entity<Seller>());
            new TranslationEntityTypeConfiguration().Configure(modelBuilder.Entity<Translation>());
            new LanguageEntityTypeConfiguration().Configure(modelBuilder.Entity<Language>());
            new BrandEntityTypeConfiguration().Configure(modelBuilder.Entity<Brand>());
            new RequestLogEntityTypeConfiguration().Configure(modelBuilder.Entity<RequestLog>());
        }
    }
}