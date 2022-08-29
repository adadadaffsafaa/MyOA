using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class IndustryCustomerAccountEditDto
    {

        /// <summary>
        /// 更新人
        /// </summary>
        [Display(Name = "更新人")]
        public String Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public decimal? Money { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        public decimal? AmountReceivable { get; set; }

        /// <summary>
        /// 费用类别
        /// </summary>
        public string FeeType { get; set; }

        /// <summary>
        /// 业务联系人
        /// </summary>
        public string BusinessContacts { get; set; }

        /// <summary>
        /// 入账表ID
        /// </summary>
        public string IndustryCustomerAccountId { get; set; }
    }
}

