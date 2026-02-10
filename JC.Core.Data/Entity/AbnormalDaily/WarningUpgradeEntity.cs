using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.AbnormalDaily
{
    /// <summary>
    /// 升级预警表
    /// </summary>
    [Description("升级预警表")]
    public class WarningUpgradeEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 异常池ID
        /// </summary>
        [Description("异常池ID")]
        public string AbnormalId { get; set; }

        /// <summary>
        /// 业务单据ID
        /// </summary>
        [Description("业务单据ID")]
        public string BizId { get; set; }

        /// <summary>
        /// 业务类型（Install / Maintain）
        /// </summary>
        [Description("业务类型")]
        public string BizType { get; set; }

        /// <summary>
        /// 旧预警级别
        /// </summary>
        [Description("旧预警级别")]
        public int? OldWarningLevel { get; set; }

        /// <summary>
        /// 新预警级别
        /// </summary>
        [Description("新预警级别")]
        public int NewWarningLevel { get; set; }

        /// <summary>
        /// 预警规则ID（用于渲染详情）
        /// </summary>
        [Description("预警规则ID")]
        public string WarningRuleId { get; set; }

        /// <summary>
        /// 客户信息（安装：客户名称；维护：车牌号）
        /// </summary>
        [Description("客户信息")]
        public string CustomerInfo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Description("创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 是否已推送
        /// </summary>
        [Description("是否已推送")]
        public bool IsPushed { get; set; }

        /// <summary>
        /// 推送时间
        /// </summary>
        [Description("推送时间")]
        public DateTime? PushedTime { get; set; }
    }
}

