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
    public class CarAbnormalConfiguration : IEntityTypeConfiguration<CarAbnormalEntity>
    {
        public void Configure(EntityTypeBuilder<CarAbnormalEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.TerminalID);
            builder.Property(e => e.SimID);
            builder.Property(e => e.CarNum);
            builder.Property(e => e.CarNumber);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.CBLId);
            builder.Property(e => e.DriverTel);
            builder.Property(e => e.Gttime);
            builder.Property(e => e.IsMaintain);

            //实体中继承baseEntity的字段
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();

            builder.HasOne(e => e.MotorCadeInfo).WithMany(e => e.CarAbnormal).HasForeignKey(e => e.MotorCadeInfoId);//主：关联车队MotorCadeInfo
            builder.HasOne(e => e.XJData).WithMany(e => e.CarAbnormal).HasForeignKey(e => e.XJDataID);//主：关联巡检数据

            builder.ToTable("CarAbnormal");
        }

    }
}
