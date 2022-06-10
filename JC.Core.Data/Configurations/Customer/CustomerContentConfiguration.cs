using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JC.Core.Data.Entity;

namespace JC.Core.Data.Configurations.Customer
{
    public class CustomerContentConfiguration : IEntityTypeConfiguration<CustomerContentEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerContentEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime);
            builder.Property(e => e.Creator);
            builder.Property(e => e.CustomerArchivesId);
            builder.Property(e => e.ModifiedContent);
        }
    }
}
