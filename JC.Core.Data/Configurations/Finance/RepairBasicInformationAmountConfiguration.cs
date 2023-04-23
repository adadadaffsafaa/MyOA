using JC.Core.Data.Entity.Finance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Configurations.Finance
{
    public class RepairBasicInformationAmountConfiguration : IEntityTypeConfiguration<RepairBasicInformationAmountEntity>
    {
		public void Configure(EntityTypeBuilder<RepairBasicInformationAmountEntity> builder)
		{
			builder.HasKey(e => e.Id);
			builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
			
			builder.Property(e => e.EquipmentName);
			
			builder.Property(e => e.Amount);
			
			builder.ToTable("RepairBasicInformationAmount");
		}
	}
}
