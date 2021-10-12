
using JC.Core.Models.Enum;
using System;

namespace JC.Core.Models.Filters
{
    /// <summary>
    /// 菜单搜索过滤器
    /// </summary>
    public class XJDataSelectFilters : BaseFilter
    {
       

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
        /// 异常类型
        /// </summary>
        public string abnormalType { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        public string areaName { get; set; }

        /// <summary>
        /// 巡检区域
        /// </summary>
        public string xJAreaName { get; set; }

        /// <summary>
        /// 巡检时间开始
        /// </summary>
        public DateTime? xJDate { get; set; }

        /// <summary>
        /// 巡检时间开始
        /// </summary>
        public DateTime? xJDate_end { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public String carNum { get; set; }

    }
}

