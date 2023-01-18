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
    class CustomerContactConfiguration : IEntityTypeConfiguration<CustomerContactEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerContactEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime);
            builder.Property(e => e.Creator);
            builder.Property(e => e.CreatorId);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdaterId);
            builder.Property(e => e.IsDeleted);
            builder.Property(e => e.ContactNumber);
            builder.Property(e => e.ContactPerson);
        }
    }
}
