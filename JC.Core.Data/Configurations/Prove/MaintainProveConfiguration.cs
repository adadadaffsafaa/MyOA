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
    public class MaintainProveConfiguration : IEntityTypeConfiguration<MaintainProveEntity>
    {
        public void Configure(EntityTypeBuilder<MaintainProveEntity> builder)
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
            builder.Property(e => e.CarNum);
            builder.Property(e => e.LicensePlateColor);

            builder.Property(e => e.RepairDate);
            builder.Property(e => e.MaintainDate);

            builder.Property(e => e.IsMaintainVehicleTerminal);
            builder.Property(e => e.IsReplaceSim);
            builder.Property(e => e.OldSImCardNumber);
            builder.Property(e => e.NewSImCardNumber);
            builder.Property(e => e.IsReplaceVehicleTerminal);
            builder.Property(e => e.OldVehicleTerminalType);
            builder.Property(e => e.NewVehicleTerminalType);
            builder.Property(e => e.GpsDeviceType);
            builder.Property(e => e.ProduceFactory);
            builder.Property(e => e.GpsDeviceModel);

            builder.Property(e => e.HandleName);
            builder.Property(e => e.HandleDriverTel);
            builder.Property(e => e.HandleDate);

            builder.Property(e => e.WorkMan);
            builder.Property(e => e.WorkManDriverTel);
            builder.Property(e => e.WorkDate);

            builder.Property(e => e.ProveRemarks);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.InvalidatedRemarks);
            builder.Property(e => e.AuditRemarks);

            builder.Property(e => e.CarOwnerAllyProveUrlAddress);
            builder.Property(e => e.CarOwnerAllyImageUrlAddress);
            builder.Property(e => e.CarrierAllyProveUrlAddress);
            builder.Property(e => e.CarrierAllyImageUrlAddress);
        }
    }
}
