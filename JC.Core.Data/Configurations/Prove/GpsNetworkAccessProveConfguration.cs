using JC.Core.Data.Entity.Prove;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Prove
{
    public class GpsNetworkAccessProveConfguration : IEntityTypeConfiguration<GpsNetworkAccessProveEntity>
	{
		public void Configure(EntityTypeBuilder<GpsNetworkAccessProveEntity> builder)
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
			builder.Property(e => e.CarType);
			builder.Property(e => e.CarBrand);
			builder.Property(e => e.CarModel);
			builder.Property(e => e.FrameNumber);
			builder.Property(e => e.QuasiTractionTotalMass);
			builder.Property(e => e.ApprovedLoadCapacity);
			builder.Property(e => e.ApprovedPassengerCapacity);
			builder.Property(e => e.VehicleTerminalModel);
			builder.Property(e => e.NetworkAccessType);
			builder.Property(e => e.ProduceFactory);
			builder.Property(e => e.AnnouncementBatch);
			builder.Property(e => e.GpsDeviceMode);
			builder.Property(e => e.GpsDeviceType);
			builder.Property(e => e.InstallMethod);
			builder.Property(e => e.SimCardNumber);
			builder.Property(e => e.EquipmentName);
			builder.Property(e => e.NetworkAccessDate);
			builder.Property(e => e.IsPrinted);
			builder.Property(e => e.HandledBy);
			builder.Property(e => e.HandledByPhone);
			builder.Property(e => e.HandleState);
			builder.Property(e => e.BatchPlaceAnOrderId);
			builder.Property(e => e.BelongingBusiness);
			builder.Property(e => e.BelongingBusinessId);
			builder.Property(e => e.ProveNumber);
			builder.Property(e => e.ProveType);
			builder.Property(e => e.Remarks);
			builder.Property(e => e.CarOwnerAllyProveUrlAddress);
			builder.Property(e => e.CarrierManageAllyProveUrlAddress);

			builder.ToTable("GpsNetworkAccessProve");
		}
	}
}
