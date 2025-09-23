using System;

namespace JC.Core.Models.Filters.Customer
{
    /// <summary>
    /// 客户合同查询过滤器
    /// </summary>
    public class CustomerArcovenantFilters
    {
        /// <summary>
        /// 客户档案ID
        /// </summary>
        public string CustomerArchivesId { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 合同名称
        /// </summary>
        public string CovenantName { get; set; }

        /// <summary>
        /// 合同开始时间（开始）
        /// </summary>
        public DateTime? StartCovenantStartDate { get; set; }

        /// <summary>
        /// 合同开始时间（结束）
        /// </summary>
        public DateTime? EndCovenantStartDate { get; set; }

        /// <summary>
        /// 合同截至时间（开始）
        /// </summary>
        public DateTime? StartCovenantExpireDate { get; set; }

        /// <summary>
        /// 合同截至时间（结束）
        /// </summary>
        public DateTime? EndCovenantExpireDate { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页显示的数据量
        /// </summary>
        public int PageSize { get; set; } = 20;
    }
}
