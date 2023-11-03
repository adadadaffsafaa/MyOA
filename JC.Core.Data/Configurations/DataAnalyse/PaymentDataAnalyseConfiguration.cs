using JC.Core.Data.Entity.TimingStorageTask.DataAnalyse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.DataAnalyse
{
    public class PaymentDataAnalyseConfiguration : IEntityTypeConfiguration<PaymentDataAnalyseEntity>
    {
        public void Configure(EntityTypeBuilder<PaymentDataAnalyseEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.UserId);
            builder.Property(e => e.UserName);
            builder.Property(e => e.GroupId);
            builder.Property(e => e.GroupName);
            builder.Property(e => e.DepartmentId);
            builder.Property(e => e.DepartmentName);
            builder.Property(e => e.StartTime);
            builder.Property(e => e.EndTime);
            builder.Property(e => e.OneStopPayment);
            builder.Property(e => e.InSurancePayment);
            builder.Property(e => e.GpsInstallPayment);
            builder.Property(e => e.GpsServicePayment);
            builder.ToTable("PaymentDataAnalyse");
        }
    }
}
