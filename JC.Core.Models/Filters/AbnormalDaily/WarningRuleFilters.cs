using JC.Core.Models.Filters.Sys;

namespace JC.Core.Models.Filters.AbnormalDaily
{
    /// <summary>
    /// 预警规则查询过滤器
    /// </summary>
    public class WarningRuleFilters : BaseFilter
    {
        /// <summary>
        /// 业务类型
        /// </summary>
        public string BizType { get; set; }

        /// <summary>
        /// 派单状态
        /// </summary>
        public string DispatchStatus { get; set; }

        /// <summary>
        /// 预警级别
        /// </summary>
        public int? WarningLevel { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool? IsEnabled { get; set; }
    }
}

