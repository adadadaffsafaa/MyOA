using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations
{
    /// <summary>
    /// User表信息配置
    /// </summary>
    public class UserConfiguration : IEntityTypeConfiguration<UserEntity>
    {
        public void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.LoginName).HasMaxLength(20).IsRequired();
            builder.Property(e => e.RealName).HasMaxLength(20).IsRequired();
            builder.Property(e => e.Email);
            builder.Property(e => e.Password).HasMaxLength(50).IsRequired();
            builder.Property(e => e.IsSuperMan).IsRequired();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.HasOne(e => e.Department).WithMany(e => e.Users).HasForeignKey(e => e.DepartmentId);
            builder.HasMany(e => e.ShareMess).WithOne(e => e.Users).HasForeignKey(e => e.UserId);//关联子表
            builder.ToTable("Users");
        }
    }
}
