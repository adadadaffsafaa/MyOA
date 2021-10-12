using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.BasicData
{
    public class XJUserConfiguration : IEntityTypeConfiguration<XJUserEntity>
    {
        public void Configure(EntityTypeBuilder<XJUserEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasOne(e => e.CostomerType).WithMany(e => e.XJUsers).HasForeignKey(e => e.CostomerTypeId);
            builder.ToTable("xjuser");
        }
    }
}
