
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Data.Entity.XJData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.OtherTasks
{
    public class ExitWebTaskConfiguration : IEntityTypeConfiguration<ExitWebTaskEntity>
    {
        public void Configure(EntityTypeBuilder<ExitWebTaskEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
			builder.Property(e => e.IsDeleted).IsRequired();
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);

			builder.Property(e => e.BasicInformationId);
			builder.Property(e => e.CostomerUnit);
			builder.Property(e => e.CostomerType);
			builder.Property(e => e.BelongingBusiness);
			builder.Property(e => e.BelongingBusinessId);
			builder.Property(e => e.ChangeBelongingBusiness);
			builder.Property(e => e.ChangeBelongingBusinessId);
			builder.Property(e => e.ChangeCarNum);
			builder.Property(e => e.ChangeCostomerUnit);
			builder.Property(e => e.ChangeCarType);
			builder.Property(e => e.Owners);
			builder.Property(e => e.OwnersContact);
			builder.Property(e => e.CarNum);
			builder.Property(e => e.TerminalID);
			builder.Property(e => e.CarType);
			builder.Property(e => e.HandleState);
			builder.Property(e => e.HandleTime);
			builder.Property(e => e.HandleName);
			builder.Property(e => e.HandleNameId);
			builder.Property(e => e.Remarks);
			builder.Property(e => e.HandleRemarks);
			builder.Property(e => e.TaskType);
			builder.Property(e => e.BatchPlaceOrderId);
			builder.Property(e => e.ExitWebUpdateMoneyState);
			builder.Property(e => e.DataSource);

			builder.ToTable("ExitWebTask");
        }
    }
}
