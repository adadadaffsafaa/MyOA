using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations
{
    /// <summary>
    /// Area表信息配置
    /// </summary>
    public class DistributionAreaConfiguration : IEntityTypeConfiguration<DistributionAreaEntity>
    {
        public void Configure(EntityTypeBuilder<DistributionAreaEntity> builder)
        {
            builder.ToTable("DistributionAreas");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasMaxLength(36);
            builder.Property(x => x.AreaName).IsRequired().HasMaxLength(100);            
            builder.Property(x => x.XJAreaName).HasMaxLength(100);
            builder.Property(x => x.JFAreaName).HasMaxLength(20);           
        }
    }
}
