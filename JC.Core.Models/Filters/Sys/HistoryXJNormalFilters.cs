
using JC.Core.Models.Enum;
using System;

namespace JC.Core.Models.Filters
{
    /// <summary>
    /// 菜单搜索过滤器
    /// </summary>
    public class HistoryXJNormalFilters : BaseFilter
    {

        /// <summary>
        /// 车队名称
        /// </summary>
        public string motorCadeInfoName { get; set; }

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
        /// 账号名称
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 巡检时间开始
        /// </summary>
        public DateTime? xjDateTime_start { get; set; }

        /// <summary>
        /// 巡检时间开始
        /// </summary>
        public DateTime? xjDateTime_end { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string xjPerson { get; set; }

    }
}

