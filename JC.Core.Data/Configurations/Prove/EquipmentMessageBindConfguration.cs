using JC.Core.Data.Entity.Prove;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Prove
{
    public class EquipmentMessageBindConfguration : IEntityTypeConfiguration<EquipmentMessageBindEntity>
	{
		public void Configure(EntityTypeBuilder<EquipmentMessageBindEntity> builder)
		{
			builder.HasKey(e => e.Id);
			builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
			builder.Property(e => e.IsDeleted).IsRequired();
			builder.Property(e => e.CreateDateTime).IsRequired();
			builder.Property(e => e.Creator).IsRequired();
			builder.Property(e => e.UpdateTime);
			builder.Property(e => e.Updater);
			builder.Property(e => e.EquipmentName);
			builder.Property(e => e.EquipmentMessageId);

			builder.ToTable("EquipmentMessageBind");
		}
	}
}
