using JC.Core.Data.Entity.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Notifications
{
    /// <summary>
    /// 通知提醒配置表配置
    /// </summary>
    public class NotificationConfigConfiguration : IEntityTypeConfiguration<NotificationConfigEntity>
    {
        public void Configure(EntityTypeBuilder<NotificationConfigEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.NotificationType).HasMaxLength(100).IsRequired();
            builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
            builder.Property(e => e.MessageTemplate).HasMaxLength(500);
            builder.Property(e => e.Type).HasMaxLength(50);
            builder.Property(e => e.PlaySound);
            builder.Property(e => e.ShowNotification);
            builder.Property(e => e.IsEnabled);
            builder.Property(e => e.Remark).HasMaxLength(500);
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.Creator).HasMaxLength(50);
            builder.Property(e => e.Updater).HasMaxLength(50);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.IsDeleted);

            // 配置一对多关系
            builder.HasMany(e => e.Users)
                .WithOne(u => u.NotificationConfig)
                .HasForeignKey(u => u.NotificationConfigId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable("NotificationConfig");
        }
    }
}

