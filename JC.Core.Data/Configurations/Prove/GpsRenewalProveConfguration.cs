using JC.Core.Data.Entity.Prove;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Prove
{
    public class GpsRenewalProveConfguration : IEntityTypeConfiguration<GpsRenewalProveEntity>
    {
        public void Configure(EntityTypeBuilder<GpsRenewalProveEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Updater);
            builder.Property(e => e.IsInvalidated);
            builder.Property(e => e.InvalidatedState);
            builder.Property(e => e.CurrentInvalidatedAuditName);
            builder.Property(e => e.CurrentInvalidatedAuditId);
            builder.Property(e => e.HistoryInvalidatedAuditName);
            builder.Property(e => e.HistoryInvalidatedAuditId);
            builder.Property(e => e.IsPrinted);
            builder.Property(e => e.PrintedTime);
            builder.Property(e => e.Printed);
            builder.Property(e => e.PrintedHandleState);
            builder.Property(e => e.GeneratedTime);
            builder.Property(e => e.Generated);
            builder.Property(e => e.GeneratedState);
            builder.Property(e => e.IsFreight);
            builder.Property(e => e.FreightTime);
            builder.Property(e => e.Freight);
            builder.Property(e => e.FreightHandleState);
            builder.Property(e => e.RevertFreightHandleState);
            builder.Property(e => e.PaymentState);
            builder.Property(e => e.IsWrittenOff);
            builder.Property(e => e.ProveNumber);
            builder.Property(e => e.Money);
            builder.Property(e => e.CarOwner);
            builder.Property(e => e.CarNum);
            builder.Property(e => e.TerminalID);
            builder.Property(e => e.VehicleTerminalModel);
            builder.Property(e => e.AnnouncementBatch);
            builder.Property(e => e.ProduceFactory);
            builder.Property(e => e.LicensePlateColor);
            builder.Property(e => e.GpsDeviceMode);
            builder.Property(e => e.NetworkAccessDate);
            builder.Property(e => e.LastOnlineDate);
            builder.Property(e => e.ServeValidStartDate);
            builder.Property(e => e.ServeValidLastDate);
            builder.Property(e => e.OldServeValidLastDate);
            builder.Property(e => e.BelongingBusiness);
            builder.Property(e => e.BelongingBusinessId);
            builder.Property(e => e.ProveRemarks);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.InvalidatedRemarks);
            builder.Property(e => e.InvalidatedAuditRemarks);
            builder.Property(e => e.BatchPlaceAnOrderId);
            builder.Property(e => e.BatchInvalidatedId);
            builder.Property(e => e.BasicInformationId);
            builder.Property(e => e.DataSource);
            builder.Property(e => e.ProveUrlAddress);
            builder.Property(e => e.ImageUrlAddress);
        }
    }
}
