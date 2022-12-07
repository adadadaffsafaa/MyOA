using JC.Core.Data.Entity;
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
    public class IndustryRecordedDetailsConfiguration : IEntityTypeConfiguration<IndustryRecordedDetailsEntity>
    {
        public void Configure(EntityTypeBuilder<IndustryRecordedDetailsEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.EntryBusiness);
            builder.Property(e => e.EntryMoney);
            builder.Property(e => e.EntryTime);
            builder.Property(e => e.EntryType);
            builder.Property(e => e.IndustryCustomerAccountId);
            builder.Property(e => e.EntryBusinessId);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.IsDeleted);
            builder.ToTable("IndustryRecordedDetails");
        }
    }
}
