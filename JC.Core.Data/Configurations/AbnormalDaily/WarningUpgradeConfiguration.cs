using JC.Core.Data.Entity.AbnormalDaily;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.AbnormalDaily
{
    /// <summary>
    /// 升级预警表映射配置
    /// </summary>
    public class WarningUpgradeConfiguration : IEntityTypeConfiguration<WarningUpgradeEntity>
    {
        public void Configure(EntityTypeBuilder<WarningUpgradeEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(100).IsRequired();
            builder.Property(e => e.AbnormalId).HasMaxLength(100).IsRequired();
            builder.Property(e => e.BizId).HasMaxLength(100).IsRequired();
            builder.Property(e => e.BizType).HasMaxLength(50).IsRequired();
            builder.Property(e => e.OldWarningLevel);
            builder.Property(e => e.NewWarningLevel).IsRequired();
            builder.Property(e => e.WarningRuleId).HasMaxLength(100);
            builder.Property(e => e.CustomerInfo).HasMaxLength(200);
            builder.Property(e => e.CreatedTime).IsRequired();
            builder.Property(e => e.IsPushed).IsRequired().HasDefaultValue(false);
            builder.Property(e => e.PushedTime);

            builder.HasIndex(e => e.AbnormalId).HasDatabaseName("Idx_AbnormalId");
            builder.HasIndex(e => e.IsPushed).HasDatabaseName("Idx_IsPushed");
            builder.HasIndex(e => e.BizId).HasDatabaseName("Idx_BizId");
            builder.HasIndex(e => e.BizType).HasDatabaseName("Idx_BizType");
            builder.HasIndex(e => new { e.OldWarningLevel, e.NewWarningLevel }).HasDatabaseName("Idx_UpgradeLevel");
            builder.HasIndex(e => e.CreatedTime).HasDatabaseName("Idx_CreatedTime");

            builder.ToTable("WarningUpgrade");
        }
    }
}

