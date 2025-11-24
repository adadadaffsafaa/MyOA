using JC.Core.Data.Entity.Customer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Configurations.Finance
{
    public class PaymentSingleExportRecordConfiguration : IEntityTypeConfiguration<PaymentSingleExportRecordEntity>
    {
        public void Configure(EntityTypeBuilder<PaymentSingleExportRecordEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.CostomerUnit);
            builder.ToTable("PaymentSingleExportRecord");
        }
    }
}
