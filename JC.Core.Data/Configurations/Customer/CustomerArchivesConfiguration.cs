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
            builder.Property(e => e.CustomerType).IsRequired();
            builder.Property(e => e.Principal).IsRequired();
            builder.Property(e => e.PrincipalPhone).IsRequired();
            builder.Property(e => e.PrincipalId).IsRequired();
            builder.Property(e => e.FirstSignatory).IsRequired();
            builder.Property(e => e.FirstSignatoryId).IsRequired();
            builder.Property(e => e.BelongingBusinessId).IsRequired();
            builder.Property(e => e.BelongingBusiness).IsRequired();
            builder.Property(e => e.ModifiedContents).IsRequired();
            builder.Property(e => e.Updater).IsRequired();
            builder.Property(e => e.UpdateTime).IsRequired();
            builder.Property(e => e.Creator).IsRequired();

        }
    }
}
