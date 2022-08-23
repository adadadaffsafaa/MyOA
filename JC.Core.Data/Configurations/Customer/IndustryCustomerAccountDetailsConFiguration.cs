using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.Customer
{
    public class IndustryCustomerAccountDetailsConfiguration : IEntityTypeConfiguration<IndustryCustomerAccountDetailsEntity>
    {
        public void Configure(EntityTypeBuilder<IndustryCustomerAccountDetailsEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Creator);
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.CarNum);
            builder.Property(e => e.TerminalID);
            builder.Property(e => e.MotorCade);
            builder.Property(e => e.ServiceBeginTime);
            builder.Property(e => e.ServiceEndTime);
            builder.Property(e => e.Month);
            builder.Property(e => e.ServiceFee);
            builder.Property(e => e.InstallFee);
            builder.Property(e => e.Money);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.IndustryCustomerAccountId);

        }
    }
}