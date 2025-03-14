using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Finance
{
    public class InstallAccountConfiguration : IEntityTypeConfiguration<InstallAccountEntity>
    {
        public void Configure(EntityTypeBuilder<InstallAccountEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.BasicInformationId);
			builder.Property(e => e.InstallId);
			builder.Property(e => e.BatchId);
			builder.Property(e => e.CostomerUnit);
			builder.Property(e => e.MotorCade);
			builder.Property(e => e.CarType);
			builder.Property(e => e.UseState);
			builder.Property(e => e.CarNum);
			builder.Property(e => e.SelfMadeNumber);
			builder.Property(e => e.TerminalID);
			builder.Property(e => e.EquipmentName);
			builder.Property(e => e.DepartmentId);
			builder.Property(e => e.DepartmentName);
			builder.Property(e => e.BusinessId);
			builder.Property(e => e.Business);
			builder.Property(e => e.EntryBusinessId);
			builder.Property(e => e.EntryBusiness);
			builder.Property(e => e.FirstSignerId);
			builder.Property(e => e.FirstSigner);
			builder.Property(e => e.FirstSigningTime);
			builder.Property(e => e.InstallDate);
			builder.Property(e => e.PaymentMode);
			builder.Property(e => e.InstallFee);
			builder.Property(e => e.ServiceFee);
			builder.Property(e => e.ReceivableAmount);
			builder.Property(e => e.ReceivedAmount);
			builder.Property(e => e.NotReceivedAmount);
			builder.Property(e => e.PaymentState);
			builder.Property(e => e.Remarks);
			builder.Property(e => e.MarketFee);
			builder.Property(e => e.DataSource);
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);
            builder.ToTable("InstallAccount");
        }
    }
}
