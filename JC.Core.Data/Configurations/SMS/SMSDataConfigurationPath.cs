using JC.Core.Data.Entity.SMS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.SMS
{
    public class SMSDataConfiguration : IEntityTypeConfiguration<SMSDataEntity>
    {
        public void Configure(EntityTypeBuilder<SMSDataEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            			builder.Property(e => e.Content);
			builder.Property(e => e.Phone);
			builder.Property(e => e.Creator);
			builder.Property(e => e.Updater);
			builder.Property(e => e.UpdateTime);


            builder.ToTable("SMSData");
        }
    }
}
