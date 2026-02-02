using JC.Core.Data.Entity.DailySummary;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.DailySummary
{
    /// <summary>
    /// 每日汇总配置
    /// </summary>
    public class DailySummaryConfiguration : IEntityTypeConfiguration<DailySummaryEntity>
    {
        public void Configure(EntityTypeBuilder<DailySummaryEntity> builder)
        {
            builder.ToTable("DailySummary");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasMaxLength(50);
            builder.Property(x => x.BussinessName).HasMaxLength(100);
            builder.Property(x => x.BussinessId).HasMaxLength(50);
            builder.Property(x => x.BussinessDUserId).HasMaxLength(100);
            builder.Property(x => x.InstallCars).HasColumnType("text");
            builder.Property(x => x.MaintainCars).HasColumnType("text");
            builder.HasIndex(x => new { x.BussinessId, x.SummaryDate, x.IsDeleted });
        }
    }
}





