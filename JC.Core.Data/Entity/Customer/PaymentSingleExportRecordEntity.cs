using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Customer
{
    /// <summary>
    /// 付款单导出记录表
    /// </summary>
    [Description("付款单导出记录表")]
    public class PaymentSingleExportRecordEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Description("创建日期")]
        public DateTime CreateDateTime { get; set; }

        [Description("创建者")]
        public string Creator { get; set; }

        [Description("客户名称")]
        public string CostomerUnit { get; set; }
    }
}
