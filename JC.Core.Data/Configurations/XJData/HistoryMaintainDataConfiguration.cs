using JC.Core.Data.Entity.XJData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.XJData
{
    /// <summary>
    /// 历史巡检数据-映射配置
    /// </summary>
    public class HistoryMaintainDataConfiguration : IEntityTypeConfiguration<HistoryMaintainDataEntity>
    {
        public void Configure(EntityTypeBuilder<HistoryMaintainDataEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();

            //实体中继承baseEntity的字段
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();

            builder.ToTable("HistoryMaintainData");
        }
    }
}
