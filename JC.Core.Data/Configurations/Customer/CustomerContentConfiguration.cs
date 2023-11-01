using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JC.Core.Data.Entity;

namespace JC.Core.Data.Configurations.Customer
{
    public class CustomerContentConfiguration : IEntityTypeConfiguration<CustomerArchivesChangeContentEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerArchivesChangeContentEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime);
            builder.Property(e => e.Creator);
            builder.Property(e => e.CustomerArchivesId);
            builder.Property(e => e.ModifiedContent);
            builder.Property(e => e.BelongingBusiness);
            builder.Property(e => e.BelongingBusinessId);
            builder.Property(e => e.IndustryTransferIntentionTime);
            builder.Property(e => e.IntentionTransferIndustryTime);
        }
    }
}
