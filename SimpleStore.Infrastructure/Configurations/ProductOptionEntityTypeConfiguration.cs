using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Configurations {
    public class ProductOptionEntityTypeConfiguration : IEntityTypeConfiguration<ProductOption> {
        public void Configure(EntityTypeBuilder<ProductOption> builder) {
            builder.HasOne(po => po.Product)
                .WithMany(p => p.ProductOptions)
                .HasForeignKey(po => po.ProductId)
                .HasPrincipalKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
