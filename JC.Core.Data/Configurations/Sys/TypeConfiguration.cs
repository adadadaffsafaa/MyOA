using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations
{
    /// <summary>
    /// User表信息配置
    /// </summary>
    public class TypeConfiguration : IEntityTypeConfiguration<TypeEntity>
    {
        public void Configure(EntityTypeBuilder<TypeEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.TypeCode).HasMaxLength(20).IsRequired();
            builder.Property(e => e.TypeName).HasMaxLength(20).IsRequired();            
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.HasOne(e => e.TypeGroup).WithMany(e => e.Types).HasForeignKey(e => e.TypeGroupId);
            builder.ToTable("Type");
        }
    }
}
