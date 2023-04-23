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
    public class RepairBasicInformationConfiguration : IEntityTypeConfiguration<RepairBasicInformationEntity>
    {
		public void Configure(EntityTypeBuilder<RepairBasicInformationEntity> builder)
		{
			builder.HasKey(e => e.Id);
			builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();

			builder.Property(e => e.CarNum);

			builder.Property(e => e.TerminalID);

			builder.ToTable("RepairBasicInformation");
		}
	}
}
