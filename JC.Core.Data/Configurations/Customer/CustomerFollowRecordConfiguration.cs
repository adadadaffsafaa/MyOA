using JC.Core.Data.Entity.Customer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Customer
{
    public class CustomerFollowRecordConfiguration : IEntityTypeConfiguration<CustomerFollowRecordEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerFollowRecordEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime);
            builder.Property(e => e.Creator);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Updater);
            builder.Property(e => e.IsDeleted);
            builder.Property(e => e.FollowUpMode);
            builder.Property(e => e.CustomerArchivesId);
            builder.Property(e => e.CustomerContactId);
            builder.Property(e => e.FollowUpPersonId);
            builder.Property(e => e.CustomerName);
            builder.Property(e => e.FollowUpPerson);
            builder.Property(e => e.FollowUpType);
            builder.Property(e => e.LastFollowUpDate); 
            builder.Property(e => e.NextFollowUpDate);
            builder.Property(e => e.FollowUpDescription);
            builder.Property(e => e.Address);
            builder.Property(e => e.DataSource);
        }
    }
}
