using JC.Core.Data.Entity.OtherTasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace JC.Core.Data.Configurations.OtherTasks
{
    /// <summary>
    /// 转网任务配置
    /// </summary>
    public class TransferNetworkTaskConfiguration : IEntityTypeConfiguration<TransferNetworkTaskEntity>
    {
        public void Configure(EntityTypeBuilder<TransferNetworkTaskEntity> builder)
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
            builder.Property(e => e.CarType);
            builder.Property(e => e.ContactNumber);
            builder.Property(e => e.Remarks);
            builder.Property(e => e.ProcessTime);
            builder.Property(e => e.ProcessName).HasMaxLength(100);
            builder.Property(e => e.ProcessState);
            builder.Property(e => e.BackType);
            builder.Property(e => e.SubmitStatus);
            builder.Property(e => e.DataIntegrity);
            builder.Property(e => e.ResultStatus);
            builder.Property(e => e.BackRemarks);
            builder.Property(e => e.BatchPlaceOrderId);
        }
    }
}
