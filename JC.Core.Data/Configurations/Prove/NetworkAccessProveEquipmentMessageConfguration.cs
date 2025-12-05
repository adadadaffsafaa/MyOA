using JC.Core.Data.Entity.Prove;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Prove
{
    public class NetworkAccessProveEquipmentMessageConfguration : IEntityTypeConfiguration<NetworkAccessProveEquipmentMessageEntity>
	{
		public void Configure(EntityTypeBuilder<NetworkAccessProveEquipmentMessageEntity> builder)
		{
			builder.HasKey(e => e.Id);
			builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
			builder.Property(e => e.IsDeleted).IsRequired();
			builder.Property(e => e.CreateDateTime).IsRequired();
			builder.Property(e => e.Creator).IsRequired();
			builder.Property(e => e.UpdateTime);
			builder.Property(e => e.Updater);
			builder.Property(e => e.EquipmentName);
			builder.Property(e => e.EquipmentModel);
			builder.Property(e => e.Manufacturer);
			builder.Property(e => e.Batch);
			builder.Property(e => e.GpsDeviceType);
			builder.Property(e => e.GpsDeviceMode);

			builder.ToTable("NetworkAccessProveEquipmentMessage");
		}
	}
}
