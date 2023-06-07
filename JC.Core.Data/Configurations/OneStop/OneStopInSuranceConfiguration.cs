using JC.Core.Data.Entity.OneStop;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.OneStop
{
    /// <summary>
    /// 一站式保险表实体
    /// </summary>
    public class OneStopInSuranceConfiguration : IEntityTypeConfiguration<OneStopInSuranceEntity>
    {
        public void Configure(EntityTypeBuilder<OneStopInSuranceEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.DataSource);
            builder.Property(e => e.CarType);
            builder.Property(e => e.CustomerUnit);
            builder.Property(e => e.CarNum);
            builder.Property(e => e.TerminalID);
            builder.Property(e => e.BelongsPerson);
            builder.Property(e => e.BelongsPersonId);
            builder.Property(e => e.PurchaseDate);
            builder.Property(e => e.InSuranceExpireDate);
            builder.Property(e => e.InSuranceTypes);
            builder.Property(e => e.InSuranceFees);
            builder.Property(e => e.CommissionOneState);
            builder.Property(e => e.CommissionOne);
            builder.Property(e => e.CommissionOneRatio);
            builder.Property(e => e.CommissionTwoState);
            builder.Property(e => e.CommissionTwo);
            builder.Property(e => e.CommissionTwoRatio);
            builder.Property(e => e.ContactPerson);
            builder.Property(e => e.ContactNumber);
            builder.Property(e => e.InSuranceCompanyName);
            builder.Property(e => e.EntryType);
            builder.Property(e => e.IsNeedRemind);
            builder.Property(e => e.RemindDeadline);
            builder.Property(e => e.RecordedState);
            builder.Property(e => e.EntryAuditStateRemarks);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.RealityCollectionPeople);
            builder.Property(e => e.RealityCollectionPeopleId);
            builder.Property(e => e.BatchRecordedId);

            builder.ToTable("OneStopInSurance");
        }
    }
}
