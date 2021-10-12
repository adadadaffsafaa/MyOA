using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.BasicData
{
    public class YjCarConfiguration : IEntityTypeConfiguration<YjCarEntity>
    {
        public void Configure(EntityTypeBuilder<YjCarEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.ToTable("yjcar");
        }
    }
}
