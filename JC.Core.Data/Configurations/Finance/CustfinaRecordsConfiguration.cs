using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Finance
{
    public class CustfinaRecordsConfiguration : IEntityTypeConfiguration<CustfinaRecordsEntity>
    {
		public void Configure(EntityTypeBuilder<CustfinaRecordsEntity> builder)
		{
			builder.HasKey(e => e.Id);
			builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
			builder.Property(e => e.IsDeleted).IsRequired();
			builder.Property(e => e.CreateDateTime).IsRequired();
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);
			builder.Property(e => e.CustfinaId);
			builder.Property(e => e.CollectionType);
			builder.Property(e => e.CustfinaData);
			builder.Property(e => e.ServiceFeeIds);
		
			builder.ToTable("CustfinaRecords");
		}
	}
}
