using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Finance
{
    public class BasicInformationConfiguration : IEntityTypeConfiguration<BasicInformationEntity>
    {
        public void Configure(EntityTypeBuilder<BasicInformationEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.InstallId);
			builder.Property(e => e.CKSIMInfoId);
			builder.Property(e => e.InstallationMode);
			builder.Property(e => e.CarNum);
			builder.Property(e => e.CarNum_query);
			builder.Property(e => e.SecondCarNum);
			builder.Property(e => e.SelfMadeNumber);
			builder.Property(e => e.CostomerUnit);
			builder.Property(e => e.CostomerType);
			builder.Property(e => e.SimID);
			builder.Property(e => e.TerminalID);
			builder.Property(e => e.FrameNumber);
			builder.Property(e => e.MotorCade);
			builder.Property(e => e.EquipmentName);
			builder.Property(e => e.InstallDate);
			builder.Property(e => e.DepartmentId);
			builder.Property(e => e.DepartmentName);
			builder.Property(e => e.BusinessId);
			builder.Property(e => e.Business);
			builder.Property(e => e.EntryBusinessId);
			builder.Property(e => e.EntryBusiness);
			builder.Property(e => e.FirstSignerId);
			builder.Property(e => e.FirstSigner);
			builder.Property(e => e.FirstSigningTime);
			builder.Property(e => e.PlatformType);
			builder.Property(e => e.ServiceFee);
			builder.Property(e => e.ServiceFeeUnit);
			builder.Property(e => e.PaymentMode);
			builder.Property(e => e.InstallFee);
			builder.Property(e => e.ThisTimePayDate);
			builder.Property(e => e.NextTimePayDate);
			builder.Property(e => e.LastPayDate);
			builder.Property(e => e.UseState);
			builder.Property(e => e.UseStateUpdateDate);
			builder.Property(e => e.UseStateDate);
			builder.Property(e => e.ContactMode);
			builder.Property(e => e.MarketFee);
			builder.Property(e => e.IsOnAccount);
			builder.Property(e => e.IsRead);
			builder.Property(e => e.Remarks);
			builder.Property(e => e.CheckStatus);
			builder.Property(e => e.ModifiedContents);
			builder.Property(e => e.OldContent);
			builder.Property(e => e.CarType);
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);
			builder.Property(e => e.EndFollowTime);
			builder.Property(e => e.NextFollowTime);
			builder.Property(e => e.EndCertifyTime);
			builder.Property(e => e.IsManualCancelAccount);
			builder.Property(e => e.DataSource);
			builder.ToTable("BasicInformation");
	}
    }
}