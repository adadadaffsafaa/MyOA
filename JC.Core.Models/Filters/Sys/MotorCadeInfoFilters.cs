
using JC.Core.Models.Enum;

namespace JC.Core.Models.Filters
{
    /// <summary>
    /// 菜单搜索过滤器
    /// </summary>
    public class MotorCadeInfoFilters : BaseFilter
    {
        /// <summary>
        /// 巡检用户Id
        /// </summary>
        public string XJUserId { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CostomerName { get; set; }
    }
}

