using JC.Core.Data.Entity.DingTalkConfiguration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Configurations.DingTalkConfiguration
{
    /// <summary>
    /// DingTalkRolesMenu表信息配置
    /// </summary>
    public class DingTalkRolesMenuConfiguration : IEntityTypeConfiguration<DingTalkRolesMenuEntity>
    {
        public void Configure(EntityTypeBuilder<DingTalkRolesMenuEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Updater);
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.DingTalkRoleId).HasMaxLength(36).IsRequired();
            builder.Property(e => e.DingTalkMenuId).HasMaxLength(36).IsRequired();
            builder.ToTable("DingTalkRolesMenu");
        }
    }
}
