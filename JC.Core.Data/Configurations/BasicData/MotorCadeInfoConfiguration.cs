using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.BasicData
{
    public class MotorCadeInfoConfiguration : IEntityTypeConfiguration<MotorCadeInfoEntity>
    {
        public void Configure(EntityTypeBuilder<MotorCadeInfoEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasOne(e => e.XJUser).WithMany(e => e.MotorCadeInfos).HasForeignKey(e => e.XJUserId);
            //builder.HasOne(e => e.DistributionArea).WithMany(e => e.MotorCadeInfos).HasForeignKey(e => e.MotorCadeAreaId);
            //builder.HasMany(e => e.CarAbnormal).WithOne(e => e.MotorCadeInfo).HasForeignKey(e => e.MotorCadeInfoId);//关联子表：异常账号下的车辆
            builder.ToTable("motorcadeinfo");
        }
    }
}
