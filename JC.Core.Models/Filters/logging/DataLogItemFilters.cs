using JC.Core.Models.Enum;

namespace JC.Core.Models.Filters
{
    /// <summary>
    /// 用户搜索过滤器
    /// </summary>
    public class DataLogFilters : BaseFilter
    {
        /// <summary>
        /// ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 操作日志ID
        /// </summary>
        public string OperateId { get; set; }

        /// <summary>
        /// 数据源ID
        /// </summary>
        public string EntityKey { get; set; }

        /// <summary>
        /// 模块名称
        /// </summary>
        public string modelName { get; set; }
    }
}
