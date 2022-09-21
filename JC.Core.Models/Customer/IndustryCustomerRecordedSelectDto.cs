using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Customer
{
    public class IndustryCustomerRecordedSelectDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        [Display(Name = "服务类型")]
        public String FeeType { get; set; }

        /// <summary>
        /// 业务联系人
        /// </summary>
        [Display(Name = "业务联系人")]
        public String BusinessContacts { get; set; }

        /// <summary>
        /// 当前年份
        /// </summary>
        [Display(Name = "当前年份")]
        public String NowTimeYear { get; set; }

        /// <summary>
        /// 当前时间
        /// </summary>
        [Display(Name = "当前时间")]
        public String NowTime { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        [Display(Name = "总金额")]
        public decimal AllMoney { get; set; }

        /// <summary>
        /// 总金额大写
        /// </summary>
        [Display(Name = "总金额大写")]
        public String AllMoneyChinese { get; set; }

        /// <summary>
        /// 入账id
        /// </summary>
        [Display(Name = "入账id")]
        public String IndustryCustomerAccountId { get; set; }
    }
}
