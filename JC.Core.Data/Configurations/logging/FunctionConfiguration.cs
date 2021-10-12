using JC.Core.Data.Entity.logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.logging
{
    public class FunctionConfiguration : IEntityTypeConfiguration<FunctionEntity>
    {
        public void Configure(EntityTypeBuilder<FunctionEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.Name).HasMaxLength(100).IsRequired();
            builder.Property(e => e.Area).HasMaxLength(100);
            builder.Property(e => e.Controller).HasMaxLength(100).IsRequired();
            builder.Property(e => e.Action).HasMaxLength(100).IsRequired();
            builder.Property(e => e.FunctionType).IsRequired();
            builder.Property(e => e.IsTypeChanged);
            builder.Property(e => e.OperateLogEnabled).IsRequired();
            builder.Property(e => e.DataLogEnabled).IsRequired();
            builder.Property(e => e.CacheExpirationSeconds);
            builder.Property(e => e.IsCacheSliding);
            builder.Property(e => e.PlatformToken);
            builder.Property(e => e.Url);
            builder.Property(e => e.IsController);
            builder.Property(e => e.IsAjax);
            builder.Property(e => e.IsChild);
            builder.Property(e => e.IsLocked);
            builder.Property(e => e.IsCustom);
            builder.Property(e => e.IsDeleted);
            builder.ToTable("Function");
        }
    }
}
