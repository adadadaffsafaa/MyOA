using JC.Core.Data.Entity.Prove;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Configurations.Prove
{
    public class ReplaceGpsDeviceModeProveConfiguration : IEntityTypeConfiguration<ReplaceGpsDeviceModeProveEntity>
    {
        public void Configure(EntityTypeBuilder<ReplaceGpsDeviceModeProveEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Updater);

            builder.Property(e => e.ElectronicSealUse);
            builder.Property(e => e.IsInvalidated);
            builder.Property(e => e.InvalidatedTime);
            builder.Property(e => e.InvalidatedName);

            builder.Property(e => e.PrintedTime);
            builder.Property(e => e.Printed);
            builder.Property(e => e.PrintedHandleState);

            builder.Property(e => e.AuditTime);
            builder.Property(e => e.AuditName);
            builder.Property(e => e.AuditState);

            builder.Property(e => e.ProveNumber);
            builder.Property(e => e.CarOwner);
            builder.Property(e => e.ContactName);
            builder.Property(e => e.ContactTel);
            builder.Property(e => e.CarNum);
            builder.Property(e => e.LicensePlateColor);

            builder.Property(e => e.ReplaceDate);
            builder.Property(e => e.OldVehicleTerminalType);
            builder.Property(e => e.NewVehicleTerminalType);
            builder.Property(e => e.GpsDeviceType);
            builder.Property(e => e.ProduceFactory);
            builder.Property(e => e.GpsDeviceModel);
            builder.Property(e => e.FillingName);

            builder.Property(e => e.ProveRemarks);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.InvalidatedRemarks);
            builder.Property(e => e.AuditRemarks);

            builder.Property(e => e.CarOwnerAllyProveUrlAddress);
            builder.Property(e => e.CarOwnerAllyImageUrlAddress);
            builder.Property(e => e.CarrierAllyProveUrlAddress);
            builder.Property(e => e.CarrierAllyImageUrlAddress);
            builder.Property(e => e.RegulatoryAuthorityAllyProveUrlAddress);
            builder.Property(e => e.RegulatoryAuthorityAllyImageUrlAddress);
        }
    }
}
