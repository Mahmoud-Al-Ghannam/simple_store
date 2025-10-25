using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Configurations {
    public class SellerEntityTypeConfiguration : IEntityTypeConfiguration<Seller> {
        public void Configure(EntityTypeBuilder<Seller> builder) {
            builder.HasOne<User>(s => s.User)
                .WithOne()
                .HasForeignKey<Seller>(s => s.UserId)
                .HasPrincipalKey<User>(u => u.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
