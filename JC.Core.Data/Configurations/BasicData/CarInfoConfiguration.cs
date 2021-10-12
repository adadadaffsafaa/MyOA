using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.BasicData
{
    public class CarInfoConfiguration : IEntityTypeConfiguration<CarInfoEntity>
    {
        public void Configure(EntityTypeBuilder<CarInfoEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasOne(e => e.MotorCadeInfo).WithMany(e => e.CarInfos).HasForeignKey(e => e.MotorCadeInfoId);
            builder.ToTable("carinfo");
        }
    }
}
