using JC.Core.Data.Entity.XJData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.XJData
{
    /// <summary>
    /// 仓库SIM卡表-映射配置
    /// </summary>
    public class CKSIMInfoConConfiguration : IEntityTypeConfiguration<CKSIMInfoEntity>
    {
        public void Configure(EntityTypeBuilder<CKSIMInfoEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.DataSource);

            //实体中继承baseEntity的字段
            //builder.HasOne(e => e.install).WithMany(e => e.CKSIMInfo).HasForeignKey(e => e.InstallID);//一对多

            builder.ToTable("CKSIMInfoCon");
        }

    }
}
