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
    public class DingTalkNoticeConfiguration : IEntityTypeConfiguration<DingTalkNoticeEntity>
    {
        public void Configure(EntityTypeBuilder<DingTalkNoticeEntity> builder)
        {
            // 主键
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            
            builder.Property(e => e.Content);
            builder.Property(e => e.NoticeName);
            builder.Property(e => e.NoticeUserId);
            builder.Property(e => e.NoticeDUserId);
            builder.Property(e => e.NoticeTime);
            builder.Property(e => e.AssociationId);
            builder.Property(e => e.Type);
            builder.Property(e => e.SendStatus);
        }
    }
}
