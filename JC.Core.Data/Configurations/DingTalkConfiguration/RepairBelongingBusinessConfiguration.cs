using JC.Core.Data.Entity.DingTalkConfiguration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Configurations.DingTalkConfiguration
{
    public class RepairBelongingBusinessConfiguration : IEntityTypeConfiguration<RepairBelongingBusinessEntity>
    {
        public void Configure(EntityTypeBuilder<RepairBelongingBusinessEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CostomerUnit);
            builder.Property(e => e.CarNum);
            builder.Property(e => e.TerminalID);
            builder.Property(e => e.BelongingBusiness);
            builder.ToTable("RepairBelongingBusiness");
        }
    }
}
