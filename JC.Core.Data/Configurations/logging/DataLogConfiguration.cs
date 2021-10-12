using JC.Core.Data.Entity.logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.logging
{
    public class DataLogConfiguration : IEntityTypeConfiguration<DataLogEntity>
    {
        public void Configure(EntityTypeBuilder<DataLogEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.EntityName).HasMaxLength(500).IsRequired();
            builder.Property(e => e.Name).IsRequired();
            builder.Property(e => e.EntityKey).HasMaxLength(36).IsRequired();
            builder.Property(e => e.OperateType).IsRequired();
            builder.Property(e => e.OperateId).IsRequired();
            builder.HasOne(e => e.OperateLog).WithMany(e => e.DataLogs).HasForeignKey(e => e.OperateId);
            builder.ToTable("DataLog");
        }
    }
}
