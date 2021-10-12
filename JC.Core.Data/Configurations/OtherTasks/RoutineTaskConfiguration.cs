
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Data.Entity.XJData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.OtherTasks
{
    public class RoutineTaskConfiguration : IEntityTypeConfiguration<RoutineTaskEntity>
    {
        public void Configure(EntityTypeBuilder<RoutineTaskEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
          
			builder.Property(e => e.TaskType);
			builder.Property(e => e.FinanceHandleState);
			builder.Property(e => e.CustomerHandleState);
			builder.Property(e => e.CostomerUnit);
			builder.Property(e => e.CostomerName);
			builder.Property(e => e.ContactTel);
			builder.Property(e => e.CostomerType);
			builder.Property(e => e.OaOperator);
			builder.Property(e => e.Ordertime);
			builder.Property(e => e.BusinessId);
			builder.Property(e => e.Bussiness);
			builder.Property(e => e.TaskDescribe);
			builder.Property(e => e.FinanceFollowSituation);
			builder.Property(e => e.CostomerFollowSituation);
			builder.Property(e => e.Enclosure);
			builder.Property(e => e.IsDeleted).IsRequired();
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);


            builder.ToTable("RoutineTask");
        }
    }
}
