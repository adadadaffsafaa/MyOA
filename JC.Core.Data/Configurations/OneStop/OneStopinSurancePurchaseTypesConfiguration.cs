using JC.Core.Data.Entity.OneStop;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Configurations.OneStop
{
    /// <summary>
    /// 一站式保险购买种类实体
    /// </summary>
    public class OneStopinSurancePurchaseTypesConfiguration : IEntityTypeConfiguration<OneStopinSurancePurchaseTypesEntity>
    {
        public void Configure(EntityTypeBuilder<OneStopinSurancePurchaseTypesEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.DataSource);
            builder.Property(e => e.CarNum);
            builder.Property(e => e.TerminalID);
            builder.Property(e => e.InSuranceTypes);
            builder.Property(e => e.InSuranceFees);
            builder.Property(e => e.CommissionOneMoney);
            builder.Property(e => e.CommissionOneRatio);
            builder.Property(e => e.CommissionTwoMoney);
            builder.Property(e => e.CommissionTwoRatio);
            builder.Property(e => e.OneStopinSuranceId);

            builder.ToTable("OneStopinSurancePurchaseTypes");
        }
    }
}
