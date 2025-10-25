using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleStore.Infrastructure.Configurations {
    public class RequestLogEntityTypeConfiguration : IEntityTypeConfiguration<RequestLog> {
        public void Configure(EntityTypeBuilder<RequestLog> builder) {
            builder
                .Property(r => r.CreatedAt)
                .HasDefaultValueSql("GetDate()")
                .Metadata.SetBeforeSaveBehavior(PropertySaveBehavior.Ignore);

            builder.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .HasPrincipalKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
