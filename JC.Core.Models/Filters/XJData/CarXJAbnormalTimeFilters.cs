using JC.Core.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Models.Filters.XJData
{
    /// <summary>
    /// 车辆巡检设置异常时间-过滤条件
    /// </summary>
    public class CarXJAbnormalTimeFilters : BaseFilter
    {
        /// <summary>
        /// 单位
        /// </summary>
        public string Company { get; set; }
    }
}
