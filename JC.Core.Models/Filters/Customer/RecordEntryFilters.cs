using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Filters.Customer
{
    public class RecordEntryFilters : BaseFilter
    {
        /// <summary>
        /// 单位名称
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string CustomerType { get; set; }

        /// <summary>
        /// 入账日期
        /// </summary>
        public DateTime? StartEntryDate { get; set; }

        /// <summary>
        /// 入账日期
        /// </summary>
        public DateTime? EndEntryDate { get; set; }

        /// <summary>
        /// 所属业务员Id数组
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

    }
}
