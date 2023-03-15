using JC.Core.Data.Entity.Install;
using JC.Core.Data.Entity.XJData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.XJData
{
    /// <summary>
    /// 新装配件表-映射配置
    /// </summary>
    public class partsConfiguration : IEntityTypeConfiguration<partsEntity>
    {
        public void Configure(EntityTypeBuilder<partsEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.DataSource);

            builder.ToTable("parts");
        }

    }
}
