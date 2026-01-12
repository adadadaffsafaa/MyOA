using JC.Core.Data.Entity.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Notifications
{
    /// <summary>
    /// 通知配置用户关联表配置
    /// </summary>
    public class NotificationConfigUserConfiguration : IEntityTypeConfiguration<NotificationConfigUserEntity>
    {
        public void Configure(EntityTypeBuilder<NotificationConfigUserEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.NotificationConfigId).HasMaxLength(36).IsRequired();
            builder.Property(e => e.UserId).HasMaxLength(36).IsRequired();
            builder.Property(e => e.UserRealName).HasMaxLength(50);
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.Creator).HasMaxLength(50);
            builder.Property(e => e.Updater).HasMaxLength(50);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.IsDeleted);

            // 创建唯一索引，防止重复添加同一用户
            builder.HasIndex(e => new { e.NotificationConfigId, e.UserId })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.ToTable("NotificationConfigUser");
        }
    }
}

