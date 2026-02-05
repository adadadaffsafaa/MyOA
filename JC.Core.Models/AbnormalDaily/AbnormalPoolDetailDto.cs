using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AbnormalDaily
{
    /// <summary>
    /// 异常池详情DTO
    /// </summary>
    [Display(Name = "异常池详情DTO")]
    public class AbnormalPoolDetailDto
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
        /// 业务信息
        /// </summary>
        [Display(Name = "业务信息")]
        public string BizInfo { get; set; }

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

        /// <summary>
        /// 说明状态（PendingExplain / PendingBusinessExplain / Explained）
        /// </summary>
        [Display(Name = "说明状态")]
        public string ExplainStatus { get; set; }

        /// <summary>
        /// 当前预警级别
        /// </summary>
        [Display(Name = "当前预警级别")]
        public int? WarningLevel { get; set; }

        /// <summary>
        /// 当前超期小时数（精确到分钟，支持小数，如26.5小时表示1天2小时30分钟）
        /// </summary>
        [Display(Name = "当前超期小时数")]
        public double OverdueHours { get; set; }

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
        /// 异常说明列表
        /// </summary>
        [Display(Name = "异常说明列表")]
        public List<AbnormalRemarkDto> Remarks { get; set; }
    }
}

