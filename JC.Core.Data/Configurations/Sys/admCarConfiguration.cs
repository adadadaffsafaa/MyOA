using JC.Core.Data.Entity.Sys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.Sys
{
    /// <summary>
    /// 
    /// </summary>
    public class admCarConfiguration : IEntityTypeConfiguration<admCarEntity>
    {
        public void Configure(EntityTypeBuilder<admCarEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.Mobile).HasMaxLength(50);
            builder.Property(e => e.UserName).HasMaxLength(50);
            builder.ToTable("admCar");
        }

    }
}
