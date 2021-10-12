using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.YjCar
{
    public class YjCarConfiguration : IEntityTypeConfiguration<YjCarEntity>
    {
        public void Configure(EntityTypeBuilder<YjCarEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.TerminalId);
			builder.Property(e => e.CarNum);
			builder.Property(e => e.SelfMadeNumber);
			builder.Property(e => e.DrivePhoneNum);
			builder.Property(e => e.TankLong);
			builder.Property(e => e.TankWide);
			builder.Property(e => e.TankHigh);
			builder.Property(e => e.IsNeedle);
			builder.Property(e => e.IsPumpCar);
			builder.Property(e => e.Account);
			builder.Property(e => e.MotorcadeName);
			builder.Property(e => e.YjCarnumber);
			builder.Property(e => e.CustomerType);
			builder.Property(e => e.CustomerLevel);
			builder.Property(e => e.Region);
			builder.Property(e => e.MotorcadeContacts);
			builder.Property(e => e.BoosPhoneNum);
			builder.Property(e => e.Business);
			builder.Property(e => e.CommunicateDays);
			builder.Property(e => e.MaintainDays);
			builder.Property(e => e.Remarks);
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);
            builder.Property(e => e.CBL_AccountId);
            builder.Property(e => e.CBL_MotorcadeId);

            builder.ToTable("YjCar");
        }
    }
}
