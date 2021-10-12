using JC.Core.Data.Entity.XJData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.XJData
{
    /// <summary>
    /// 异常车辆-映射配置
    /// </summary>
    public class CarXJAbnormalTimeConfiguration : IEntityTypeConfiguration<CarXJAbnormalTimeEntity>
    {
        public void Configure(EntityTypeBuilder<CarXJAbnormalTimeEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
          

            //实体中继承baseEntity的字段
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.XJTime);

            builder.ToTable("CarXJAbnormalTime");
        }

    }
}
