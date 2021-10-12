using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations
{
    public class BatchMarketFeeConfiguration : IEntityTypeConfiguration<BatchMarketFeeEntity>
    {
        public void Configure(EntityTypeBuilder<BatchMarketFeeEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.ServiceFeeRecordsIds); 
            builder.Property(e => e.InstallPaymentIds);
            builder.Property(e => e.MarketFee);
			builder.Property(e => e.Remarks);
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);


            builder.ToTable("BatchMarketFee");
        }
    }
}
