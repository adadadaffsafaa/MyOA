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
        /// 客户名称
        /// </summary>
        [Description("客户名称")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Description("车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Description("联系电话")]
        public string ContactNumber { get; set; }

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
        /// 提交状态：（未提交，已提交）
        /// </summary>
        [Description("提交状态：（未提交，已提交）")]
        public string SubmitStatus { get; set; }

        /// <summary>
        /// 资料完整性（完整，不完整）
        /// </summary>
        [Description("资料完整性（完整，不完整）")]
        public string DataIntegrity { get; set; }

        /// <summary>
        /// 结果状态：(待处理,待补充,已补充、待处理,退回,完成)
        /// </summary>
        [Description("结果状态：(待处理,待补充,已补充、待处理,退回,完成)")]
        public string ResultStatus { get; set; }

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


        /// <summary>
        /// 批量下单id
        /// </summary>
        [Description("批量下单id")]
        public string BatchPlaceOrderId { get; set; }
    }
}
