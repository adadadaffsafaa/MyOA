using JC.Core.Data.Entity.XJData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.XJData
{
    public class HistoryMaintainDataConfigurationPath : IEntityTypeConfiguration<HistoryMaintainDataEntity>
    {
        public void Configure(EntityTypeBuilder<HistoryMaintainDataEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            			builder.Property(e => e.CostomerName);
			builder.Property(e => e.CostomerType);
			builder.Property(e => e.Area);
			builder.Property(e => e.MotorCadeName);
			builder.Property(e => e.MotorCadeTel);
			builder.Property(e => e.BossTel);
			builder.Property(e => e.Bussiness);
			builder.Property(e => e.CarNum);
			builder.Property(e => e.CarNumber);
			builder.Property(e => e.DriverTel);
			builder.Property(e => e.AbnormalType);
			builder.Property(e => e.AbnormalTime);
			builder.Property(e => e.MaintainDate);
			builder.Property(e => e.MaintainMatter);
			builder.Property(e => e.troubleMess);
			builder.Property(e => e.maintainMess);
			builder.Property(e => e.ProcessMess);
			builder.Property(e => e.DutyMan);
			builder.Property(e => e.WorkMan);
			builder.Property(e => e.WorkMan1);
			builder.Property(e => e.IsSign);
			builder.Property(e => e.Remarks);
			builder.Property(e => e.MaintainData_ID);
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);


            builder.ToTable("HistoryMaintainData");
        }
    }
}
