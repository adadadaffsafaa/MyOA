using JC.Core.Data.Entity.Customer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Configurations.Customer
{
    class RecordEntryIndustryConfiguration
    {
        public void Configure(EntityTypeBuilder<RecordEntryIndustryEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CostomerUnit);
            builder.Property(e => e.CarSum);
            builder.Property(e => e.EntryCarNum);
            builder.Property(e => e.EntryAmounts);
            builder.Property(e => e.CustomerType);
            builder.Property(e => e.EntryBusiness);
            builder.Property(e => e.CostType);
            builder.Property(e => e.CreateDateTime);
            builder.Property(e => e.BelongingBusinessId);
            builder.ToTable("RecordEntryIndustry");
        }
    }
}
