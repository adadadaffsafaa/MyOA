using JC.Core.Data.Entity.OtherTasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.OtherTasks
{
    /// <summary>
    /// 任务类型角色配置表配置
    /// </summary>
    public class TaskTypeRoleConfigConfiguration : IEntityTypeConfiguration<TaskTypeRoleConfigEntity>
    {
        public void Configure(EntityTypeBuilder<TaskTypeRoleConfigEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);

            builder.Property(e => e.TaskCategory).HasMaxLength(50).IsRequired();
            builder.Property(e => e.TaskType).HasMaxLength(100).IsRequired();
            builder.Property(e => e.RoleId).HasMaxLength(36).IsRequired();
            builder.Property(e => e.RoleName).HasMaxLength(100);
            builder.Property(e => e.Remark);

            // 创建唯一索引，防止同一任务类别和任务类型重复配置同一角色
            builder.HasIndex(e => new { e.TaskCategory, e.TaskType, e.RoleId })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.ToTable("TaskTypeRoleConfig");
        }
    }
}

