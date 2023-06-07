using JC.Core.Data.Entity.Customer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Configurations.Customer
{
    public class IndustryCustomerMessageConfiguration : IEntityTypeConfiguration<IndustryCustomerMessageEntity>
    {
        public void Configure(EntityTypeBuilder<IndustryCustomerMessageEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.CostomerUnit);
            builder.Property(e => e.Creator);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.State);
            builder.Property(e => e.CostomerType);
            builder.Property(e => e.MemberShipGroup);
            builder.Property(e => e.FirstSigningTime);
            builder.Property(e => e.FirstSigner);
            builder.Property(e => e.BelongingBusiness);
            builder.Property(e => e.CarNum);
            builder.Property(e => e.SelfMadeNumber);
            builder.Property(e => e.TerminalID);
            builder.Property(e => e.UseState);
            builder.Property(e => e.MotorCade);
            builder.Property(e => e.ServiceBeginTime);
            builder.Property(e => e.ServiceEndTime);
            builder.Property(e => e.Month);
            builder.Property(e => e.InstallFee);
            builder.Property(e => e.ServiceFee);
            builder.Property(e => e.Money);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.FeeType);
            builder.Property(e => e.ReceivablesMoney);
            builder.Property(e => e.PreferentialAmount);
            builder.Property(e => e.PreferentialMonths);
            builder.Property(e => e.BusinessContacts);
            builder.Property(e => e.BelongingBusinessId);
            builder.Property(e => e.EntryAuditState);
            builder.Property(e => e.DetailAuditState);
            builder.Property(e => e.EntryAuditStateRemarks);
            builder.Property(e => e.EntryBusiness);
            builder.Property(e => e.EntryMoney);
            builder.Property(e => e.EntryTime);
            builder.Property(e => e.EntryType);
            builder.Property(e => e.BasicinformationId);
            builder.Property(e => e.IndustryCustomerAccountId);
            builder.Property(e => e.InstallAccountId);
            builder.Property(e => e.EntryBusinessId);
            builder.Property(e => e.FirstSignerId);
            builder.Property(e => e.DataSource);
            builder.Property(e => e.IsNotInvoice);
            builder.Property(e => e.CarType);
            builder.Property(e => e.EntryRemarks);
            builder.Property(e => e.RealityCollectionPeople);
            builder.Property(e => e.RealityCollectionPeopleId);
            builder.ToTable("IndustryCustomerMessage");
        }
    }
}
