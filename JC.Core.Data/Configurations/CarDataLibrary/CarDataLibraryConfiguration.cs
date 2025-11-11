using JC.Core.Data.Entity.CarDataLibrary;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace JC.Core.Data.Configurations.CarDataLibrary
{
    /// <summary>
    /// 车辆资料库配置
    /// </summary>
    public class CarDataLibraryConfiguration : IEntityTypeConfiguration<CarDataLibraryEntity>
    {
        public void Configure(EntityTypeBuilder<CarDataLibraryEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.Creator);
            builder.Property(e => e.CreateDateTime);
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.CarNum);
            builder.Property(e => e.CustomerUnit);
            builder.Property(e => e.ContactNumber);
            builder.Property(e => e.CarType);
            builder.Property(e => e.Enclosure);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.DataSource);
        }
    }
}
