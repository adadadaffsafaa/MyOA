using JC.Core.Data.Entity.XJData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.XJData
{
    /// <summary>
    /// 新装跟进表-映射配置
    /// </summary>
    public class InstallConfiguration : IEntityTypeConfiguration<InstallEntity>
    {
        public void Configure(EntityTypeBuilder<InstallEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.DataSource);

            //builder.HasMany(e => e.CKSIMInfo).WithOne(e => e.install).HasForeignKey(e => e.InstallID);//多对一

            builder.ToTable("Install");
        }

    }
}
