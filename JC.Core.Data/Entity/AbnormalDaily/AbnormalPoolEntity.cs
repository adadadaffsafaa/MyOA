using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.AbnormalDaily
{
    /// <summary>
    /// 异常池主表
    /// </summary>
    [Description("异常池主表")]
    public class AbnormalPoolEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 业务单据ID（唯一索引）
        /// </summary>
        [Description("业务单据ID")]
        public string BizId { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        [Description("业务类型")]
        public string BizType { get; set; }

        /// <summary>
        /// 当前业务状态
        /// </summary>
        [Description("当前业务状态")]
        public string CurrentStatus { get; set; }

        /// <summary>
        /// 派单状态
        /// </summary>
        [Description("派单状态")]
        public string DispatchStatus { get; set; }

        /// <summary>
        /// 说明状态（PendingExplain / PendingBusinessExplain / Explained）
        /// </summary>
        [Description("说明状态")]
        public string ExplainStatus { get; set; }

        /// <summary>
        /// 当前预警级别
        /// </summary>
        [Description("当前预警级别")]
        public int? WarningLevel { get; set; }

        /// <summary>
        /// 当前超期小时数（精确到分钟，支持小数，如26.5小时表示1天2小时30分钟）
        /// </summary>
        [Description("当前超期小时数")]
        public double OverdueHours { get; set; }

        /// <summary>
        /// 首次入池时间（只写一次）
        /// </summary>
        [Description("首次入池时间")]
        public DateTime FirstAbnormalTime { get; set; }

        /// <summary>
        /// 最近一次扫描/事件时间
        /// </summary>
        [Description("最近一次扫描/事件时间")]
        public DateTime LastScanTime { get; set; }

        /// <summary>
        /// 是否已关闭
        /// </summary>
        [Description("是否已关闭")]
        public bool IsClosed { get; set; }

        /// <summary>
        /// 关闭原因（AutoComplete / Manual）
        /// </summary>
        [Description("关闭原因")]
        public string CloseReason { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [Description("区域")]
        public string Area { get; set; }

        /// <summary>
        /// 用户ID（业务负责人/下单人ID）
        /// </summary>
        [Description("用户ID")]
        public string UserId { get; set; }

        /// <summary>
        /// 用户姓名（业务负责人/下单人姓名）
        /// </summary>
        [Description("用户姓名")]
        public string UserName { get; set; }

        /// <summary>
        /// 业务信息（安装：客户名称；维护：车牌号）
        /// </summary>
        [Description("业务信息（安装：客户名称；维护：车牌号）")]
        public string BizInfo { get; set; }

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

