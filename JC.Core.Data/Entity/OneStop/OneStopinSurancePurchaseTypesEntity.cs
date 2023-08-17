using JC.Core.Infrastructure.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.OneStop
{
    /// <summary>
    /// 一站式保险购买种类表
    /// </summary>
    [Description("一站式保险购买种类表实体")]
    public class OneStopinSurancePurchaseTypesEntity : BaseEntity
    {
        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Description("车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 保险类型
        /// </summary>
        [Description("保险类型")]
        public string InSuranceTypes { get; set; }

        /// <summary>
        /// 保险费用
        /// </summary>
        [Description("保险费用")]
        public decimal InSuranceFees { get; set; }

        /// <summary>
        /// 保险一金额
        /// </summary>
        [Description("保险一金额")]
        public decimal CommissionOneMoney { get; set; }

        /// <summary>
        /// 保险一比例
        /// </summary>
        [Description("保险一比例")]
        public decimal CommissionOneRatio { get; set; }

        /// <summary>
        /// 保险二金额
        /// </summary>
        [Description("保险二金额")]
        public decimal CommissionTwoMoney { get; set; }

        /// <summary>
        /// 保险二比例
        /// </summary>
        [Description("保险二比例")]
        public decimal CommissionTwoRatio { get; set; }

        /// <summary>
        /// 一站式保险表id
        /// </summary>
        [Description("一站式保险表id")]
        public string OneStopinSuranceId { get; set; }
    }
}
