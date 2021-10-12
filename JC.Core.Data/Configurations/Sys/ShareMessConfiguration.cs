using JC.Core.Data.Entity.Sys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.Sys
{
    /// <summary>
    /// 技术心得-ShareMess表配置
    /// </summary>
    public class ShareMessConfiguration : IEntityTypeConfiguration<ShareMessEntity>
    {
        public void Configure(EntityTypeBuilder<ShareMessEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.troubleMess).IsRequired();
            builder.Property(e => e.shareMess).IsRequired();
            builder.Property(e => e.shareMan).IsRequired();
            builder.Property(e => e.shareDate).IsRequired();
            //实体中继承baseEntity的字段
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            //映射实体关联
            builder.HasOne(e => e.Users).WithMany(e => e.ShareMess).HasForeignKey(e => e.UserId);//主
            builder.ToTable("ShareMess");
        }
    }
}
