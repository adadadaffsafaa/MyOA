using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Finance
{
    public class CommissionConfiguration : IEntityTypeConfiguration<CommissionEntity>
    {
        public void Configure(EntityTypeBuilder<CommissionEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.ForeignKeysId);
			builder.Property(e => e.CostType);
			builder.Property(e => e.DepartmentId);
			builder.Property(e => e.DepartmentName);
			builder.Property(e => e.CostomerUnit);
			builder.Property(e => e.CarNum);
			builder.Property(e => e.TerminalID);
			builder.Property(e => e.BusinessId);
			builder.Property(e => e.Business);
			builder.Property(e => e.EntryBusinessId);
			builder.Property(e => e.EntryBusiness);
			builder.Property(e => e.FirstSignerId);
			builder.Property(e => e.FirstSigner);
			builder.Property(e => e.InstallDate);
			builder.Property(e => e.FirstSigningTime);
			builder.Property(e => e.ReceivablesTime);
			builder.Property(e => e.CollectionDate);
			builder.Property(e => e.EntryAmount);
			builder.Property(e => e.CommissionAmount);
			builder.Property(e => e.DeductionAmount);
			builder.Property(e => e.SurplusCommissionAmount);
			builder.Property(e => e.IsCommission);
			builder.Property(e => e.CheckStatus); 
			builder.Property(e => e.DeductionReason);
			builder.Property(e => e.Remarks);
			builder.Property(e => e.MarketFee);
			builder.Property(e => e.DepartmentFee);
			builder.Property(e => e.CommissionPoint);
			builder.Property(e => e.CommissionModel);
			builder.Property(e => e.IsAbnormal);
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);
            builder.ToTable("Commission");
        }
    }
}
