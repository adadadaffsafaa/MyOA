using JC.Core.Data.Entity.logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations
{
    /// <summary>
    /// 通知推送记录表配置
    /// </summary>
    public class NotificationLogConfiguration : IEntityTypeConfiguration<NotificationLogEntity>
    {
        public void Configure(EntityTypeBuilder<NotificationLogEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreatedTime).IsRequired();
            builder.Property(e => e.UserId);
            builder.Property(e => e.UpdatedTime);
            builder.Property(e => e.ErrorMessage);
            builder.Property(e => e.Status);
            builder.Property(e => e.UserRealName);
            builder.Property(e => e.NotificationType);
            builder.Property(e => e.Title);
            builder.Property(e => e.Content);
            builder.Property(e => e.PlaySound);
            builder.Property(e => e.ShowNotification);
            builder.Property(e => e.IsRead);
            builder.Property(e => e.ReadTime);
        }
    }
}


