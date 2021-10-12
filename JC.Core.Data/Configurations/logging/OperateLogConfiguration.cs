using JC.Core.Data.Entity.logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.logging
{
    public class OperateLogConfiguration : IEntityTypeConfiguration<OperateLogEntity>
    {
        public void Configure(EntityTypeBuilder<OperateLogEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.DataId).HasMaxLength(36).IsRequired();
            builder.Property(e => e.FunctionName).IsRequired();
            builder.Property(e => e.OperatorId).IsRequired();
            builder.Property(e => e.OperatorLoginName).IsRequired();
            builder.Property(e => e.OperatorName).IsRequired();
            builder.Property(e => e.OperatorType).IsRequired();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.ToTable("OperateLog");
        }
    }
}
