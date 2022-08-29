using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Customer
{
    public class IndustryCustomerAccountConfiguration : IEntityTypeConfiguration<IndustryCustomerAccountEntity>
    {
        public void Configure(EntityTypeBuilder<IndustryCustomerAccountEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Creator);
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.MemberShipGroup);
            builder.Property(e => e.CustomerUnit);
            builder.Property(e => e.CustomerUnitId);
            builder.Property(e => e.CustomerType);
            builder.Property(e => e.FirstSigner);
            builder.Property(e => e.FirstSignerId);
            builder.Property(e => e.FirstSigningTime);
            builder.Property(e => e.BelongingBusinessId);
            builder.Property(e => e.BelongingBusiness);
            builder.Property(e => e.CarCount);
            builder.Property(e => e.Money);
            builder.Property(e => e.FeeType);
            builder.Property(e => e.BusinessContacts);

        }
    }
}
