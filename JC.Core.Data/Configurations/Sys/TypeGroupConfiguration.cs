using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations
{
    /// <summary>
    /// User表信息配置
    /// </summary>
    public class TypeGroupConfiguration : IEntityTypeConfiguration<TypeGroupEntity>
    {
        public void Configure(EntityTypeBuilder<TypeGroupEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.TypeGroupCode).HasMaxLength(20).IsRequired();
            builder.Property(e => e.TypeGroupName).HasMaxLength(20).IsRequired();            
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
           // builder.HasOne(e => e.TypeGroup).WithMany(e => e.Types).HasForeignKey(e => e.TypeGroupId);
            builder.ToTable("TypeGroup");
        }
    }
}
