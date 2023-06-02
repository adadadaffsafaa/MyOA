using JC.Core.Data.Entity.TechnicalServiceCommission;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.OneStop
{
    /// <summary>
    /// 设备单价提成表配置
    /// </summary>
    public class EquipmentMonovalentCommissionConfiguration : IEntityTypeConfiguration<EquipmentMonovalentCommissionEntity>
    {
        public void Configure(EntityTypeBuilder<EquipmentMonovalentCommissionEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.Creator);
            builder.Property(e => e.Updater);
            builder.Property(e => e.UpdateTime);
            builder.Property(e => e.EquipmentName);
            builder.Property(e => e.EquipmentType);
            builder.Property(e => e.EquipmentMoney);

            builder.ToTable("EquipmentMonovalentCommission");
        }
    }
}
