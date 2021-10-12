using JC.Core.Data.Entity.XJData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.XJData
{
    /// <summary>
    /// 客户信息表-映射配置
    /// </summary>
    public class CustomerInfoConfiguration : IEntityTypeConfiguration<CustomerInfoEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerInfoEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            

            //实体中继承baseEntity的字段
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();


            builder.ToTable("CustomerInfo");
        }

    }
}
