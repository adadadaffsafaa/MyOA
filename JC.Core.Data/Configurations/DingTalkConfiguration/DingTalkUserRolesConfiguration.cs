using JC.Core.Data.Entity.DingTalkConfiguration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.DingTalkConfiguration
{
    /// <summary>
    /// DingTalkUserRoles表信息配置
    /// </summary>
    public class DingTalkUserRolesConfiguration : IEntityTypeConfiguration<DingTalkUserRolesEntity>
    {
        public void Configure(EntityTypeBuilder<DingTalkUserRolesEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Updater);
            builder.Property(e => e.DingTalkRoleId).IsRequired();
            builder.Property(e => e.UserId).IsRequired();
            
            builder.ToTable("DingTalkUserRoles");
        }
    }
}
