using SH.Core.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace SH.Core.Models.Filters.BasicData
{
    public class TablesFilters : BaseFilter
    {
        /// <summary>
        /// 餐桌名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 餐桌状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 可供用餐人数
        /// </summary>
        public int UserCount { get; set; }

        /// <summary>
        /// 公司ID
        /// </summary>
        public string DepartmentId { get; set; }

        /// <summary>
        /// 餐桌类型
        /// </summary>
        public string Types { get; set; }
    }
}
