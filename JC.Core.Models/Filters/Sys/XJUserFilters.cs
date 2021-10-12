
using JC.Core.Models.Enum;

namespace JC.Core.Models.Filters
{
    /// <summary>
    /// 菜单搜索过滤器
    /// </summary>
    public class XJUserFilters : BaseFilter
    {
        /// <summary>
        /// 巡检区域
        /// </summary>
        public string xjAre { get; set; }

        /// <summary>
        /// 车百路账号
        /// </summary>
        public string CBLAccount { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        public string CostomerTypeName { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string UserType { get; set; }

        /// <summary>
        /// 巡检区域
        /// </summary>
        public string XJAreaName { get; set; }
    }
}

