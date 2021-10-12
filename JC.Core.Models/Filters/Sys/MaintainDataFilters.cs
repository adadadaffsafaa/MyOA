
using JC.Core.Models.Enum;
using System;

namespace JC.Core.Models.Filters
{
    /// <summary>
    /// 菜单搜索过滤器
    /// </summary>
    public class MaintainDataFilters : BaseFilter
    {
        

        /// <summary>
        /// 车队名称
        /// </summary>
        public string motorCadeName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string carNum { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string costomerName { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        public string costomerLevel { get; set; }

      

        /// <summary>
        /// 区域
        /// </summary>
        public string area { get; set; }

        /// <summary>
        /// 巡检区域
        /// </summary>
        public string xJAreaName { get; set; }

        /// <summary>
        /// 是否安排维护
        /// </summary>
        public string isMaintain { get; set; }

        /// <summary>
        /// 技术是否完成
        /// </summary>
        public string isOver { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        public string AbnormalType { get; set; }

        /// <summary>
        /// 维护日期
        /// </summary>
        public DateTime? MaintainDate { get; set; }

        /// <summary>
        /// 截止维护日期
        /// </summary>
        public DateTime? MaintainDate_end { get; set; }

    }
}

