using JC.Core.Data.Entity.OneStop;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.OneStop
{
    /// <summary>
    /// 一站式年审表配置
    /// </summary>
    public class OneStopAnnualAuditConfiguration : IEntityTypeConfiguration<OneStopAnnualAuditEntity>
    {
        public void Configure(EntityTypeBuilder<OneStopAnnualAuditEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.DataSource);
            builder.Property(e => e.BelongsPerson);
            builder.Property(e => e.BelongsPersonId);
            builder.Property(e => e.CarNum);
            builder.Property(e => e.TerminalID);
            builder.Property(e => e.OneStopCarType);
            builder.Property(e => e.PurchaseDate);
            builder.Property(e => e.AnnualAuditDate);
            builder.Property(e => e.BusinessTypes);
            builder.Property(e => e.ContactPerson);
            builder.Property(e => e.ContactNumber);
            builder.Property(e => e.AnnualAuditFees);
            builder.Property(e => e.EntryType);
            builder.Property(e => e.IsNeedRemind);
            builder.Property(e => e.RemindDeadline);
            builder.Property(e => e.RecordedState);
            builder.Property(e => e.EntryAuditStateRemarks);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.RealityCollectionPeople);
            builder.Property(e => e.RealityCollectionPeopleId);
            builder.Property(e => e.AuditName);
            builder.Property(e => e.AuditTime);
            builder.Property(e => e.InsurancePlatformId);
            builder.Property(e => e.BatchRecordedId);

            builder.ToTable("OneStopAnnualAudit");
        }
    }
}
