using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AbnormalDaily
{
    /// <summary>
    /// 异常池DTO
    /// </summary>
    [Display(Name = "异常池DTO")]
    public class AbnormalPoolDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public string Id { get; set; }

        /// <summary>
        /// 业务单据ID
        /// </summary>
        [Display(Name = "业务单据ID")]
        public string BizId { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        [Display(Name = "业务类型")]
        public string BizType { get; set; }

        /// <summary>
        /// 当前业务状态
        /// </summary>
        [Display(Name = "当前业务状态")]
        public string CurrentStatus { get; set; }

        /// <summary>
        /// 派单状态
        /// </summary>
        [Display(Name = "派单状态")]
        public string DispatchStatus { get; set; }
        public string DispatchStatusText { get; set; }

        /// <summary>
        /// 说明状态（PendingExplain / PendingBusinessExplain / Explained）
        /// </summary>
        [Display(Name = "说明状态")]
        public string ExplainStatus { get; set; }
        public string ExplainStatusText { get; set; }

        /// <summary>
        /// 当前预警级别
        /// </summary>
        [Display(Name = "当前预警级别")]
        public int? WarningLevel { get; set; }
        public string WarningLevelText { get; set; }

        /// <summary>
        /// 当前超期小时数（精确到分钟，支持小数，如26.5小时表示1天2小时30分钟）
        /// </summary>
        [Display(Name = "当前超期小时数")]
        public double OverdueHours { get; set; }
        public string OverdueTimeText { get; set; }

        /// <summary>
        /// 首次入池时间
        /// </summary>
        [Display(Name = "首次入池时间")]
        public DateTime FirstAbnormalTime { get; set; }

        /// <summary>
        /// 最近一次扫描/事件时间
        /// </summary>
        [Display(Name = "最近一次扫描/事件时间")]
        public DateTime LastScanTime { get; set; }

        /// <summary>
        /// 是否已关闭
        /// </summary>
        [Display(Name = "是否已关闭")]
        public bool IsClosed { get; set; }

        /// <summary>
        /// 关闭原因
        /// </summary>
        [Display(Name = "关闭原因")]
        public string CloseReason { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [Display(Name = "区域")]
        public string Area { get; set; }

        /// <summary>
        /// 用户ID（业务负责人/下单人ID）
        /// </summary>
        [Display(Name = "用户ID")]
        public string UserId { get; set; }

        /// <summary>
        /// 用户姓名（业务负责人/下单人姓名）
        /// </summary>
        [Display(Name = "用户姓名")]
        public string UserName { get; set; }

        /// <summary>
        /// 业务信息（安装：客户名称；维护：车牌号）
        /// </summary>
        [Display(Name = "业务信息")]
        public string BizInfo { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Display(Name = "异常类型")]
        public string AbnormalType { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [Display(Name = "下单时间")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 异常时间
        /// </summary>
        [Display(Name = "异常时间")]
        public DateTime? AbnormalTime { get; set; }
        public string AbnormalTimeString { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Display(Name = "客户级别")]
        public string CostomerLevel { get; set; }

        /// <summary>
        /// 客户类型 
        /// </summary>
        [Display(Name = "客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        [Display(Name = "故障描述")]
        public string TroubleMess { get; set; }

        /// <summary>
        /// 维护跟进情况
        /// </summary>
        [Display(Name = "维护跟进情况")]
        public string MaintainMess { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        [Display(Name = "技服")]
        public string DutyMan { get; set; }

        /// <summary>
        /// 协调
        /// </summary>
        [Display(Name = "协调")]
        public string Coordinate { get; set; }

        /// <summary>
        /// 备货情况
        /// </summary>
        [Display(Name = "备货情况")]
        public string IsStock { get; set; }

        /// <summary>
        /// 历史跟进情况
        /// </summary>
        [Display(Name = "历史跟进情况")]
        public string Historicalfollowup { get; set; }

        /// <summary>
        /// 未安装数量
        /// </summary>
        [Display(Name = "未安装数量")]
        public int NotYetInstalledQuantity { get; set; }

        /// <summary>
        /// 已安装数量
        /// </summary>
        [Display(Name = "已安装数量")]
        public int AlreadyInstalledQuantity { get; set; }

        /// <summary>
        /// 预计安装数量
        /// </summary>
        [Display(Name = "预计安装数量")]
        public int PlanInstalledQuantity { get; set; }

    }
}

