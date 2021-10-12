using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.Business
{
    /// <summary>
    /// 巡检数据-XJData表配置
    /// </summary>
    public class XJDataConfiguration : IEntityTypeConfiguration<XJDataEntity>
    {
        public void Configure(EntityTypeBuilder<XJDataEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CBLId);
            builder.Property(e => e.MotorCadeid);
            builder.Property(e => e.CostomerName);
            builder.Property(e => e.CostomerLevel);
            builder.Property(e => e.CostomerType);
            builder.Property(e => e.LoginName);
            builder.Property(e => e.XJDate);
            builder.Property(e => e.Area);
            builder.Property(e => e.BossTel);
            builder.Property(e => e.Business);
            builder.Property(e => e.XJAreaName);
            builder.Property(e => e.JFAreaName);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.CBLAccount);
            builder.Property(e => e.UserType);
            builder.Property(e => e.MotorCadeName);
            builder.Property(e => e.CarNum);
            builder.Property(e => e.SumNum);
            builder.Property(e => e.NormalNum);
            builder.Property(e => e.AbnormalNum);
            builder.Property(e => e.ProcessNum);
            builder.Property(e => e.NomaintainNum);
            builder.Property(e => e.Gttime);

            //实体中继承baseEntity的字段
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();

            builder.ToTable("XJData");
        }
    }
}
