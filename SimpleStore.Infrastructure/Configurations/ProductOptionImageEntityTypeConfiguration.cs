using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Configurations {
    public class ProductOptionImageEntityTypeConfiguration : IEntityTypeConfiguration<ProductOptionImage> {
        public void Configure(EntityTypeBuilder<ProductOptionImage> builder) {
            builder.HasOne(i => i.ProductOption)
                .WithMany(po => po.ProductOptionImages)
                .HasForeignKey(i => i.ProductOptionId)
                .HasPrincipalKey(po => po.ProductOptionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
