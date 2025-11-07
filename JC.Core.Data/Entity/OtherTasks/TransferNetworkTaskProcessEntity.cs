using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.OtherTasks
{
    [Description("任务单操作记录表")]
    public class TransferNetworkTaskProcessEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 任务单Id
        /// </summary>
        [Description("任务单Id")]
        public string TaskId { get; set; }

        /// <summary>
        /// 操作类型（已补充、待处理/待补充/退回/完成）
        /// </summary>
        [Description("操作类型：已补充、待处理/待补充/退回/完成")]
        public string ActionType { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        [Description("操作人")]
        public string Processor { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [Description("操作时间")]
        public DateTime ProcessTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }
    }
}
