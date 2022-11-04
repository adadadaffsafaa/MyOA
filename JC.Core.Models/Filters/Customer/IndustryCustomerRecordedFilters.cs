using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Filters.Customer
{
    public class IndustryCustomerRecordedFilters : BaseFilter
    {
        /// <summary>
        /// 客户单位
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 入账Id
        /// </summary>
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string CostomerType { get; set; }

        /// <summary>
        /// 明细审核状态
        /// </summary>
        public string DetailAuditState { get; set; }

        /// <summary>
        /// 入账审核状态
        /// </summary>
        public string EntryAuditState { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员id
        /// </summary>
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        public string EntryType { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        public DateTime EntryTime { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        public decimal? EntryMoney { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updater { get; set; }

        /// <summary>
        /// 所属业务员Id数组
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }
    }
}
