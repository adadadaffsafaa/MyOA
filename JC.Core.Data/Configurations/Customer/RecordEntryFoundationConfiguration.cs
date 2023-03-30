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
    class RecordEntryFoundationConfiguration
    {
        public void Configure(EntityTypeBuilder<RecordEntryFoundationEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CostomerUnit);
            builder.Property(e => e.EntryDate);
            builder.Property(e => e.EntryAmount);
            builder.Property(e => e.PreferentialAmount);
            builder.Property(e => e.PreferentialMonths);
            builder.Property(e => e.CustomerType);
            builder.Property(e => e.CreateDateTime);
            builder.Property(e => e.CostType);
            builder.Property(e => e.EntryBusiness);
            builder.Property(e => e.EntryBusinessId);
            builder.Property(e => e.TerminalID);
            builder.Property(e => e.EntryType);
            builder.Property(e => e.SelfMadeNumber);
            builder.Property(e => e.ReceivablesTime);
            builder.Property(e => e.NextTimePayDate);
            builder.Property(e => e.BelongingBusiness);
            builder.Property(e => e.BelongingBusinessId);
            builder.Property(e => e.CarType);
            builder.ToTable("RecordEntryFoundation");
        }
    }
}
