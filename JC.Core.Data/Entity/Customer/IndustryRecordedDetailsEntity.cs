using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Customer
{
    /// <summary>
    /// 行业入账明细表
    /// </summary>
    [Description("行业入账明细表")]
    public class IndustryRecordedDetailsEntity : BaseEntity
    {
        /// <summary>
        /// 入账金额
        /// </summary>
        [Description("入账金额")]
        public decimal EntryMoney { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Description("入账时间")]
        public DateTime EntryTime { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Description("入账方式")]
        public string EntryType { get; set; }

        /// <summary>
        /// 入账业务员id
        /// </summary>
        [Description("入账业务员id")]
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Description("入账业务员")]
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 入账id
        /// </summary>
        [Description("入账id")]
        public string IndustryCustomerAccountId { get; set; }

    }
}
