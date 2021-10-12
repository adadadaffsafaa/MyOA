using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Finance
{
    public class InstallBatchAccountConfiguration : IEntityTypeConfiguration<InstallBatchAccountEntity>
    {
        public void Configure(EntityTypeBuilder<InstallBatchAccountEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.BasicInformationIds);
			builder.Property(e => e.CarNums);
            builder.Property(e => e.BusinessId);
            builder.Property(e => e.Business);
            builder.Property(e => e.EntryBusinessId);
            builder.Property(e => e.EntryBusiness);
            builder.Property(e => e.MarketFee);
            builder.Property(e => e.Remarks);
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);


            builder.ToTable("InstallBatchAccount");
        }
    }
}
