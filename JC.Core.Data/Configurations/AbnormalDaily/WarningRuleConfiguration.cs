using JC.Core.Data.Entity.AbnormalDaily;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.AbnormalDaily
{
    /// <summary>
    /// 预警规则表映射配置
    /// </summary>
    public class WarningRuleConfiguration : IEntityTypeConfiguration<WarningRuleEntity>
    {
        public void Configure(EntityTypeBuilder<WarningRuleEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            builder.Property(e => e.BizType).HasMaxLength(50).IsRequired();
            builder.Property(e => e.DispatchStatus).HasMaxLength(50).IsRequired();
            builder.Property(e => e.OverdueHours).HasColumnType("double");
            builder.Property(e => e.CustomerLevel).HasMaxLength(100);
            builder.Property(e => e.CustomerType).HasMaxLength(100);
            builder.Property(e => e.WarningLevel).IsRequired();
            builder.Property(e => e.Priority).IsRequired().HasDefaultValue(0);
            builder.Property(e => e.IsEnabled).IsRequired().HasDefaultValue(true);
            builder.Property(e => e.CreatedTime).IsRequired();
            builder.Property(e => e.UpdatedTime).IsRequired();

            builder.HasIndex(e => new { e.BizType, e.DispatchStatus }).HasDatabaseName("Idx_BizType_DispatchStatus");
            builder.HasIndex(e => new { e.BizType, e.CustomerLevel }).HasDatabaseName("Idx_BizType_CustomerLevel");
            builder.HasIndex(e => new { e.BizType, e.CustomerType }).HasDatabaseName("Idx_BizType_CustomerType");
            builder.HasIndex(e => e.Priority).HasDatabaseName("Idx_Priority");
            builder.HasIndex(e => e.IsEnabled).HasDatabaseName("Idx_IsEnabled");

            builder.ToTable("WarningRule");
        }
    }
}



