using JC.Core.Data.Entity.OtherTasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Configurations.OtherTasks
{
    public class TransferNetworkTaskProcessConfiguration : IEntityTypeConfiguration<TransferNetworkTaskProcessEntity>
    {
        public void Configure(EntityTypeBuilder<TransferNetworkTaskProcessEntity> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedNever();

            builder.Property(e => e.TaskId);
            builder.Property(e => e.ActionType);
            builder.Property(e => e.Processor);
            builder.Property(e => e.ProcessTime);

            builder.Property(e => e.Remarks);
        }
    }
}
