using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace SimpleStore.Infrastructure.Configurations {
    internal class TranslationEntityTypeConfiguration : IEntityTypeConfiguration<Translation> {
        public void Configure(EntityTypeBuilder<Translation> builder) {
            builder
                .HasIndex(t => new { t.LanguageCode,t.EntityType, t.EntityId, t.FieldName })
                .IsUnique();
        }
    }
}
