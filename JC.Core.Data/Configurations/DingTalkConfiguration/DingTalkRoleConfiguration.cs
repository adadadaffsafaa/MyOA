using JC.Core.Data.Entity;
using JC.Core.Data.Entity.DingTalkConfiguration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations
{
    /// <summary>
    /// DingTalkRoles表信息配置
    /// </summary>
    public class DingTalkRoleConfiguration : IEntityTypeConfiguration<DingTalkRolesEntity>
    {
        public void Configure(EntityTypeBuilder<DingTalkRolesEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Updater);
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.Name).HasMaxLength(36).IsRequired();
            builder.Property(e => e.Description).HasMaxLength(50).IsRequired();
            builder.ToTable("DingTalkRoles");
        }
    }
}
