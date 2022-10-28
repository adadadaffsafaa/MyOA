using JC.Core.Data.Entity.Finance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Finance
{
    public class CollectionConfiguration : IEntityTypeConfiguration<CollectionEntity>
    {
        public void Configure(EntityTypeBuilder<CollectionEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.InstallAccountId);
            builder.Property(e => e.BasicInformationId);
            builder.Property(e => e.InstallId);
            builder.Property(e => e.BatchId);
            builder.Property(e => e.CostomerUnit);
            builder.Property(e => e.MotorCade);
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
            builder.Property(e => e.InstallFee);
            builder.Property(e => e.NextTimePayDate);
            builder.Property(e => e.EntryAmount);
            builder.Property(e => e.EntryDate);
            builder.Property(e => e.EntryType);
            builder.Property(e => e.CostType);
            builder.Property(e => e.PreferentialAmount);
            builder.Property(e => e.IsAbnormal);
            builder.Property(e => e.MarketFee);
            builder.Property(e => e.IndustryCustomerAccountId);
            builder.Property(e => e.CheckStatus);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.Creator);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.ToTable("Collection");
        }
    }
}
