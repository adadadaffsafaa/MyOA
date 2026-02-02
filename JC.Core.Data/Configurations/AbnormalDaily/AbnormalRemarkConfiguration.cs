using JC.Core.Data.Entity.AbnormalDaily;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.AbnormalDaily
{
    /// <summary>
    /// 异常说明表映射配置
    /// </summary>
    public class AbnormalRemarkConfiguration : IEntityTypeConfiguration<AbnormalRemarkEntity>
    {
        public void Configure(EntityTypeBuilder<AbnormalRemarkEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            builder.Property(e => e.AbnormalId).IsRequired();
            builder.Property(e => e.RoleType).HasMaxLength(50).IsRequired();
            builder.Property(e => e.Content).IsRequired();
            builder.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
            builder.Property(e => e.CreatedTime).IsRequired();

            builder.HasIndex(e => e.AbnormalId).HasDatabaseName("Idx_AbnormalId");
            builder.HasIndex(e => e.RoleType).HasDatabaseName("Idx_RoleType");
            builder.HasIndex(e => e.CreatedTime).HasDatabaseName("Idx_CreatedTime");

            builder.ToTable("AbnormalRemark");
        }
    }
}


