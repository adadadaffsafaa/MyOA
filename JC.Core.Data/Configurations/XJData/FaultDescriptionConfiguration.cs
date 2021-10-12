using JC.Core.Data.Entity.XJData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.XJData
{
    /// <summary>
    /// 巡检车辆的故障描述-映射配置
    /// </summary>
    public class FaultDescriptionConfiguration : IEntityTypeConfiguration<FaultDescriptionEntity>
    {
        public void Configure(EntityTypeBuilder<FaultDescriptionEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            

            //实体中继承baseEntity的字段
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();


            builder.ToTable("FaultDescription");
        }

    }
}
