using JC.Core.Data.Entity.Prove;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Prove
{
    public class IntelligentVideoNetworkAccessProveConfguration : IEntityTypeConfiguration<IntelligentVideoNetworkAccessProveEntity>
	{
		public void Configure(EntityTypeBuilder<IntelligentVideoNetworkAccessProveEntity> builder)
		{
			builder.HasKey(e => e.Id);
			builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
			builder.Property(e => e.IsDeleted).IsRequired();
			builder.Property(e => e.CreateDateTime).IsRequired();
			builder.Property(e => e.Creator).IsRequired();
			builder.Property(e => e.UpdateTime);
			builder.Property(e => e.Updater);
			builder.Property(e => e.PrintedTime);
			builder.Property(e => e.Printed);
			builder.Property(e => e.CarOwner);
			builder.Property(e => e.Contacts);
			builder.Property(e => e.ContactPhone);
			builder.Property(e => e.CarNum);
			builder.Property(e => e.LicensePlateColor);
			builder.Property(e => e.TerminalID);
			builder.Property(e => e.EquipmentName);
			builder.Property(e => e.FrameNumber);
			builder.Property(e => e.NetworkAccessType);
			builder.Property(e => e.MonitoringDeviceModel);
			builder.Property(e => e.Manufacturer);
			builder.Property(e => e.AnnouncementBatch);
			builder.Property(e => e.InstallPosition);
			builder.Property(e => e.ComplyWithSuBiao);
			builder.Property(e => e.InstallTest);
			builder.Property(e => e.NetworkAccessDate);
			builder.Property(e => e.CameraNum);
			builder.Property(e => e.HandleState);
			builder.Property(e => e.IsPrinted);
			builder.Property(e => e.BatchPlaceAnOrderId);
			builder.Property(e => e.BelongingBusiness);
			builder.Property(e => e.BelongingBusinessId);
			builder.Property(e => e.ProveNumber);
			builder.Property(e => e.ProveType);
			builder.Property(e => e.Remarks);
			builder.Property(e => e.CarOwnerAllyProveUrlAddress);
			builder.Property(e => e.CarrierManageAllyProveUrlAddress);

			builder.ToTable("IntelligentVideoNetworkAccessProve");
		}

	}
}
