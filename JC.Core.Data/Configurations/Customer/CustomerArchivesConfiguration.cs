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
            builder.Property(e => e.CreateDateTime);
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.MemberShipGroup);
            builder.Property(e => e.CustomerUnit);
            builder.Property(e => e.CustomerType);
            builder.Property(e => e.Principal);
            builder.Property(e => e.PrincipalPhone);
            builder.Property(e => e.PrincipalDuty);
            builder.Property(e => e.FirstSigner);
            builder.Property(e => e.FirstSignerId);
            builder.Property(e => e.FirstSigningTime);
            builder.Property(e => e.Address);
            builder.Property(e => e.BelongingBusinessId);
            builder.Property(e => e.BelongingBusiness);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Creator);
            builder.Property(e => e.IsIntention);
            builder.Property(e => e.CustomerLevel);
            builder.Property(e => e.ContractStartDate);
            builder.Property(e => e.ContractExpireDate);
            builder.Property(e => e.NextFollowRemindTerm);
            builder.Property(e => e.Enclosure);
            builder.Property(e => e.DataSource);

        }
    }
}
