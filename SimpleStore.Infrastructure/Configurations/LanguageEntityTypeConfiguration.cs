using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleStore.Core.Entities;

namespace SimpleStore.Infrastructure {
    internal class LanguageEntityTypeConfiguration : IEntityTypeConfiguration<Language> {
        public void Configure(EntityTypeBuilder<Language> builder) {
            builder.HasIndex(l => l.Name).IsUnique();
            builder.HasIndex(l => l.Code).IsUnique();
        }
    }
}