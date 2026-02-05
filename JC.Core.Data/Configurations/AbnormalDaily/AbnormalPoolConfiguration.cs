using JC.Core.Data.Entity.AbnormalDaily;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.AbnormalDaily
{
    /// <summary>
    /// 异常池主表映射配置
    /// </summary>
    public class AbnormalPoolConfiguration : IEntityTypeConfiguration<AbnormalPoolEntity>
    {
        public void Configure(EntityTypeBuilder<AbnormalPoolEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            builder.Property(e => e.BizId).HasMaxLength(100).IsRequired();
            builder.Property(e => e.BizType).HasMaxLength(50).IsRequired();
            builder.Property(e => e.CurrentStatus).HasMaxLength(100);
            builder.Property(e => e.DispatchStatus).HasMaxLength(50).IsRequired();
            builder.Property(e => e.ExplainStatus).HasMaxLength(50).IsRequired().HasDefaultValue("PendingExplain");
            builder.Property(e => e.WarningLevel);
            builder.Property(e => e.OverdueHours).IsRequired().HasDefaultValue(0.0).HasColumnType("double");
            builder.Property(e => e.FirstAbnormalTime).IsRequired();
            builder.Property(e => e.LastScanTime).IsRequired();
            builder.Property(e => e.IsClosed).IsRequired().HasDefaultValue(false);
            builder.Property(e => e.CloseReason).HasMaxLength(50);
            builder.Property(e => e.Area).HasMaxLength(100);
            builder.Property(e => e.UserId).HasMaxLength(100);
            builder.Property(e => e.UserName).HasMaxLength(100);
            builder.Property(e => e.BizInfo).HasMaxLength(200);
            builder.Property(e => e.CreatedTime).IsRequired();
            builder.Property(e => e.UpdatedTime).IsRequired();

            builder.HasIndex(e => e.BizId).IsUnique().HasDatabaseName("UK_BizId");
            builder.HasIndex(e => e.BizType).HasDatabaseName("Idx_BizType");
            builder.HasIndex(e => e.DispatchStatus).HasDatabaseName("Idx_DispatchStatus");
            builder.HasIndex(e => e.ExplainStatus).HasDatabaseName("Idx_ExplainStatus");
            builder.HasIndex(e => e.WarningLevel).HasDatabaseName("Idx_WarningLevel");
            builder.HasIndex(e => e.IsClosed).HasDatabaseName("Idx_IsClosed");
            builder.HasIndex(e => e.LastScanTime).HasDatabaseName("Idx_LastScanTime");
            builder.HasIndex(e => e.Area).HasDatabaseName("Idx_Area");
            builder.HasIndex(e => e.UserId).HasDatabaseName("Idx_UserId");

            builder.ToTable("AbnormalPool");
        }
    }
}

