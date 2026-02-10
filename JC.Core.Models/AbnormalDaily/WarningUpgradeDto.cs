using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AbnormalDaily
{
    /// <summary>
    /// 升级预警DTO
    /// </summary>
    [Display(Name = "升级预警DTO")]
    public class WarningUpgradeDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public string Id { get; set; }

        /// <summary>
        /// 异常池ID
        /// </summary>
        [Display(Name = "异常池ID")]
        public string AbnormalId { get; set; }

        /// <summary>
        /// 业务单据ID
        /// </summary>
        [Display(Name = "业务单据ID")]
        public string BizId { get; set; }

        /// <summary>
        /// 业务类型（Install / Maintain）
        /// </summary>
        [Display(Name = "业务类型")]
        public string BizType { get; set; }

        /// <summary>
        /// 业务类型文本
        /// </summary>
        [Display(Name = "业务类型文本")]
        public string BizTypeText { get; set; }

        /// <summary>
        /// 旧预警级别
        /// </summary>
        [Display(Name = "旧预警级别")]
        public int? OldWarningLevel { get; set; }

        /// <summary>
        /// 旧预警级别文本
        /// </summary>
        [Display(Name = "旧预警级别文本")]
        public string OldWarningLevelText { get; set; }

        /// <summary>
        /// 新预警级别
        /// </summary>
        [Display(Name = "新预警级别")]
        public int NewWarningLevel { get; set; }

        /// <summary>
        /// 新预警级别文本
        /// </summary>
        [Display(Name = "新预警级别文本")]
        public string NewWarningLevelText { get; set; }

        /// <summary>
        /// 预警规则ID（用于渲染详情）
        /// </summary>
        [Display(Name = "预警规则ID")]
        public string WarningRuleId { get; set; }

        /// <summary>
        /// 客户信息（安装：客户名称；维护：车牌号）
        /// </summary>
        [Display(Name = "客户信息")]
        public string CustomerInfo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 是否已推送
        /// </summary>
        [Display(Name = "是否已推送")]
        public bool IsPushed { get; set; }

        /// <summary>
        /// 推送时间
        /// </summary>
        [Display(Name = "推送时间")]
        public DateTime? PushedTime { get; set; }
    }
}

