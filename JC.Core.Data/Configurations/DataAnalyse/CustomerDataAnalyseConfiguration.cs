using JC.Core.Data.Entity.TimingStorageTask.DataAnalyse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JC.Core.Data.Configurations.DataAnalyse
{
    /// <summary>
    /// CustomerDataAnalyse表信息配置
    /// </summary>
    public class CustomerDataAnalyseConfiguration : IEntityTypeConfiguration<CustomerDataAnalyseEntity>
    {
        public void Configure(EntityTypeBuilder<CustomerDataAnalyseEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasMaxLength(36).ValueGeneratedNever();
            builder.Property(e => e.CreateDateTime).IsRequired();
            builder.Property(e => e.IsDeleted).IsRequired();
            builder.Property(e => e.UserId);
            builder.Property(e => e.UserName);
            builder.Property(e => e.GroupId);
            builder.Property(e => e.GroupName);
            builder.Property(e => e.DepartmentId);
            builder.Property(e => e.DepartmentName);
            builder.Property(e => e.StartTime);
            builder.Property(e => e.EndTime);
            builder.Property(e => e.IndustryCustomerSum);
            builder.Property(e => e.IntentionCustomerSum);
            builder.Property(e => e.ChannelCustomerSum);
            builder.Property(e => e.AgentCustomerSum);
            builder.Property(e => e.ShiftIndustryCustomerSum);
            builder.Property(e => e.ShiftIntentionCustomerSum);
            builder.ToTable("CustomerDataAnalyse");
        }
    }
}
