using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations
{
    public class UserClassFieldConfiguration : IEntityTypeConfiguration<UserClassFieldEntity>
    {
        public void Configure(EntityTypeBuilder<UserClassFieldEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.UserId);
            builder.Property(e => e.ClassName);
            builder.Property(e => e.EntityField);
            builder.Property(e => e.EntityFieldDescribe);
            builder.Property(e => e.Creator);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.ToTable("UserClassField");
        }
    }
}
