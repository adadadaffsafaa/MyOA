using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Data.Configurations.BasicData
{
    public class CostomerTypeConfiguration : IEntityTypeConfiguration<CostomerTypeEntity>
    {
        public void Configure(EntityTypeBuilder<CostomerTypeEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.ToTable("costomertype");
        }
    }
}
