using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations
{
    /// <summary>
    /// 用户变更记录表信息配置
    /// </summary>
    public class UserChangeContentConfiguration : IEntityTypeConfiguration<UserChangeContentEntity>
    {
        public void Configure(EntityTypeBuilder<UserChangeContentEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Updater);
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.UserName);
            builder.Property(e => e.UserId);
            builder.Property(e => e.GroupName);
            builder.Property(e => e.GroupId);
            builder.Property(e => e.DepartmentName);
            builder.Property(e => e.DepartmentId);
            builder.Property(e => e.StartTime).IsRequired();
            builder.Property(e => e.EndTime);
            builder.Property(e => e.UserState);
            builder.Property(e => e.Remarks);
            builder.ToTable("UserChangeContent");
        }
    }
}
