using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations
{
    public class TGroupConfiguration : IEntityTypeConfiguration<TGroupEntity>
    {
        public void Configure(EntityTypeBuilder<TGroupEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.GroupName);
            builder.Property(e => e.ParentGroupId);
            builder.Property(e => e.TeamLeader);
            builder.Property(e => e.TeamLeaderId);
            builder.Property(e => e.Description);
            builder.Property(e => e.Creator);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);


            builder.ToTable("TGroup");
        }
    }
}
