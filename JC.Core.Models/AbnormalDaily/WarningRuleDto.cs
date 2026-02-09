using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AbnormalDaily
{
    /// <summary>
    /// 预警规则DTO
    /// </summary>
    [Display(Name = "预警规则DTO")]
    public class WarningRuleDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public string Id { get; set; }

        /// <summary>
        /// 业务类型（Install / Maintain）
        /// </summary>
        [Display(Name = "业务类型")]
        public string BizType { get; set; }

        /// <summary>
        /// 派单状态（Unassigned / Assigned）
        /// </summary>
        [Display(Name = "派单状态")]
        public string DispatchStatus { get; set; }

        /// <summary>
        /// 超期小时数阈值（精确到分钟，支持小数，如26.5小时表示1天2小时30分钟）
        /// </summary>
        [Display(Name = "超期小时数阈值")]
        public double? OverdueHours { get; set; }

        /// <summary>
        /// 客户级别（为空表示所有客户级别，用于维护单）
        /// </summary>
        [Display(Name = "客户级别")]
        public string CustomerLevel { get; set; }

        /// <summary>
        /// 客户类型（为空表示所有客户类型，用于安装单）
        /// </summary>
        [Display(Name = "客户类型")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 预警级别（1/2/3，1最高）
        /// </summary>
        [Display(Name = "预警级别")]
        public int WarningLevel { get; set; }

        /// <summary>
        /// 规则优先级（数值越大越优先）
        /// </summary>
        [Display(Name = "规则优先级")]
        public int Priority { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsEnabled { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime UpdatedTime { get; set; }
    }
}



