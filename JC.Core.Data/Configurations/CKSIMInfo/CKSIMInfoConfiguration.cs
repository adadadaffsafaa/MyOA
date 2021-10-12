
using JC.Core.Data.Entity.XJData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.CKSIMInfo
{
    public class CKSIMInfoConfiguration : IEntityTypeConfiguration<CKSIMInfoEntity>
    {
        public void Configure(EntityTypeBuilder<CKSIMInfoEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            			builder.Property(e => e.InstallID);
			builder.Property(e => e.CarNum);
			builder.Property(e => e.EquipmentID);
			builder.Property(e => e.SimNumber);
			builder.Property(e => e.ContractNo);
			builder.Property(e => e.CertificateNo);
			builder.Property(e => e.SecondCarNum);
			builder.Property(e => e.SelfNumbering);
			builder.Property(e => e.OilNeedle);
			builder.Property(e => e.JFRemarks);
			builder.Property(e => e.XTYNDistributeLeaflets);
			builder.Property(e => e.JSYNComplete);
			builder.Property(e => e.XTYNExamine);
			builder.Property(e => e.XMPerson);
			builder.Property(e => e.TechnicalService);
			builder.Property(e => e.XTDistributeLeafletsTime);
			builder.Property(e => e.JFCompleteTime);
			builder.Property(e => e.YNPlatform);
			builder.Property(e => e.FrameNumber);
			builder.Property(e => e.XTReviewTime);
			builder.Property(e => e.UpperPlatform);
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);


            builder.ToTable("CKSIMInfo");
        }
    }
}
