using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.AbnormalDaily
{
    /// <summary>
    /// 预警规则表
    /// </summary>
    [Description("预警规则表")]
    public class WarningRuleEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 业务类型（Install / Maintain）
        /// </summary>
        [Description("业务类型")]
        public string BizType { get; set; }

        /// <summary>
        /// 派单状态（Unassigned / Assigned）
        /// </summary>
        [Description("派单状态")]
        public string DispatchStatus { get; set; }

        /// <summary>
        /// 超期小时数阈值（精确到分钟，支持小数，如26.5小时表示1天2小时30分钟）
        /// </summary>
        [Description("超期小时数阈值")]
        public double? OverdueHours { get; set; }

        /// <summary>
        /// 客户级别（为空表示所有客户级别，用于维护单）
        /// </summary>
        [Description("客户级别")]
        public string CustomerLevel { get; set; }

        /// <summary>
        /// 客户类型（为空表示所有客户类型，用于安装单）
        /// </summary>
        [Description("客户类型")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 预警级别（1/2/3，1最高）
        /// </summary>
        [Description("预警级别")]
        public int WarningLevel { get; set; }

        /// <summary>
        /// 规则优先级（数值越大越优先）
        /// </summary>
        [Description("规则优先级")]
        public int Priority { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Description("是否启用")]
        public bool IsEnabled { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Description("创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Description("更新时间")]
        public DateTime UpdatedTime { get; set; }
    }
}



