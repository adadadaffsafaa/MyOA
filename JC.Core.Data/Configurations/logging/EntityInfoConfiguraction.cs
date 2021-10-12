using JC.Core.Data.Entity.logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.logging
{
    public class EntityInfoConfiguraction : IEntityTypeConfiguration<EntityInfoEntity>
    {
        public void Configure(EntityTypeBuilder<EntityInfoEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.ClassName).IsRequired();
            builder.Property(e => e.Name).IsRequired();
            builder.Property(e => e.DataLogEnabled).IsRequired();
            builder.Property(e => e.PropertyNamesJson).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.ToTable("EntityInfo");
        }
    }
}
