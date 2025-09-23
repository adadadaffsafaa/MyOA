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
    public class CustomerArcovenantConfiguration : IEntityTypeConfiguration<CustomerArcovenantEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerArcovenantEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Creator);
            builder.Property(e => e.CreateDateTime);
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.CustomerArchivesId);
            builder.Property(e => e.CustomerUnit);
            builder.Property(e => e.CovenantName);
            builder.Property(e => e.CovenantStartDate);
            builder.Property(e => e.CovenantExpireDate);
            builder.Property(e => e.Enclosure);
        }
    }
}
