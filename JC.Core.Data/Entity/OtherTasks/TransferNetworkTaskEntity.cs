using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.OtherTasks
{
    public class TransferNetworkTaskEntity : BaseEntity
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 处理时间
        /// </summary>
        [Description("处理时间")]
        public DateTime? ProcessTime { get; set; }

        /// <summary>
        /// 处理人
        /// </summary>
        [Description("处理人")]
        public string ProcessName { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        [Description("处理状态")]
        public string ProcessState { get; set; }

        /// <summary>
        /// 退回类型
        /// </summary>
        [Description("退回类型")]
        public string BackType { get; set; }

        /// <summary>
        /// 退回备注
        /// </summary>
        [Description("退回备注")]
        public string BackRemarks { get; set; }
    }
}
