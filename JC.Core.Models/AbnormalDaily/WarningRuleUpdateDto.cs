using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AbnormalDaily
{
    /// <summary>
    /// 预警规则更新DTO
    /// </summary>
    [Display(Name = "预警规则更新DTO")]
    public class WarningRuleUpdateDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        [Required(ErrorMessage = "ID不能为空")]
        public string Id { get; set; }

        /// <summary>
        /// 业务类型（Install / Maintain）
        /// </summary>
        [Display(Name = "业务类型")]
        [Required(ErrorMessage = "业务类型不能为空")]
        public string BizType { get; set; }

        /// <summary>
        /// 派单状态（Unassigned / Assigned）
        /// </summary>
        [Display(Name = "派单状态")]
        [Required(ErrorMessage = "派单状态不能为空")]
        public string DispatchStatus { get; set; }

        /// <summary>
        /// 超期小时数阈值（精确到分钟，支持小数，如26.5小时表示1天2小时30分钟）
        /// </summary>
        [Display(Name = "超期小时数阈值")]
        [Range(0, double.MaxValue, ErrorMessage = "超期小时数必须大于等于0")]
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
        [Required(ErrorMessage = "预警级别不能为空")]
        [Range(1, 3, ErrorMessage = "预警级别必须在1-3之间")]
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
    }
}



