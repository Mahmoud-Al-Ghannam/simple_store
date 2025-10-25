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
    public class UserEntityTypeConfiguration : IEntityTypeConfiguration<User> {
        public void Configure(EntityTypeBuilder<User> builder) {
            builder.HasOne<Language>(u => u.Language)
                .WithMany()
                .HasForeignKey(u => u.LanguageId)
                .HasPrincipalKey(l => l.LanguageId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Property(u => u.CreatedAt)
                .HasDefaultValueSql("GetDate()")
                .Metadata.SetBeforeSaveBehavior(PropertySaveBehavior.Ignore);
        }
    }
}
