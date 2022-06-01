using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Customer
{
    public class CustomerArchivesConfiguration : IEntityTypeConfiguration<CustomerArchivesEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerArchivesEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.MemberShipGroup).IsRequired();
            builder.Property(e => e.CustomerUnit).IsRequired();

        }
    }
}
