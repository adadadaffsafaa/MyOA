
using JC.Core.Models.Enum;

namespace JC.Core.Models.Filters
{
    /// <summary>
    /// 菜单搜索过滤器
    /// </summary>
    public class XJDataFilters : BaseFilter
    {
        /// <summary>
        /// 账号名称
        /// </summary>
        public string loginName { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        public string motorCadeName { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string costomerName { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        public string costomerLevel { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string costomerType { get; set; }

        /// <summary>
        /// 是否超期
        /// </summary>
        public string overdueState { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        public string areaName { get; set; }

        /// <summary>
        /// 巡检区域
        /// </summary>
        public string xJAreaName { get; set; }

      

    }
}

