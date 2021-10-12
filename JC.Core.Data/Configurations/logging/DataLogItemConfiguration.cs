using JC.Core.Data.Entity.logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.logging
{
    public class DataLogItemConfiguration : IEntityTypeConfiguration<DataLogItemEntity>
    {
        public void Configure(EntityTypeBuilder<DataLogItemEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.Field).IsRequired();
            builder.Property(e => e.FieldName);
            builder.Property(e => e.OriginalValue);
            builder.Property(e => e.NewValue);
            builder.Property(e => e.DataType);
            builder.HasOne(e => e.DataLog).WithMany(e => e.LogItems).HasForeignKey(e => e.DataLogId);
            builder.ToTable("DataLogItem");
        }
    }
}
