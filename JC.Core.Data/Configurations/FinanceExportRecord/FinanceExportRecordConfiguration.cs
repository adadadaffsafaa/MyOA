using JC.Core.Data.Entity.Finance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.FinanceExportRecord
{
    public class FinanceExportRecordConfiguration : IEntityTypeConfiguration<FinanceExportRecordEntity>
    {
        public void Configure(EntityTypeBuilder<FinanceExportRecordEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            			builder.Property(e => e.ExportNameType);
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);


            builder.ToTable("FinanceExportRecord");
        }
    }
}
