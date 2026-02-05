using System;

namespace JC.Core.Models.Filters.AbnormalDaily
{
    /// <summary>
    /// 异常池查询过滤器
    /// </summary>
    public class AbnormalPoolFilters : BaseFilter
    {
        /// <summary>
        /// 用户id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 业务员id
        /// </summary>
        public string BusinessId { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public string BizType { get; set; }

        /// <summary>
        /// 派单状态
        /// </summary>
        public string DispatchStatus { get; set; }

        /// <summary>
        /// 当前业务状态
        /// </summary>
        public string CurrentStatus { get; set; }

        /// <summary>
        /// 说明状态（PendingExplain / PendingBusinessExplain / Explained）
        /// </summary>
        public string ExplainStatus { get; set; }

        /// <summary>
        /// 预警级别
        /// </summary>
        public int? WarningLevel { get; set; }

        /// <summary>
        /// 是否已关闭
        /// </summary>
        public bool? IsClosed { get; set; }

        /// <summary>
        /// 业务单据ID
        /// </summary>
        public string BizId { get; set; }

        /// <summary>
        /// 业务信息
        /// </summary>
        public string BizInfo { get; set; }

        /// <summary>
        /// 区域代码
        /// </summary>
        public string AreaCode { get; set; }

        /// <summary>
        /// 用户Id数组
        /// </summary>
        public string[] UserIdIdArray { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string CostomerType { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        public string CostomerLevel { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CostomerName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        public string AbnormalType { get; set; }

        /// <summary>
        /// 下单开始时间
        /// </summary>
        public DateTime? RecorderTimeStart { get; set; }

        /// <summary>
        /// 下单结束时间
        /// </summary>
        public DateTime? RecorderTimeEnd { get; set; }
    }
}


