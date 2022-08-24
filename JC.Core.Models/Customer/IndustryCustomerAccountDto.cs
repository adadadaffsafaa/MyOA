using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models
{
    public class IndustryCustomerAccountDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        [Display(Name = "客户单位")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        [Display(Name = "所属集团")]
        public string MemberShipGroup { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "所属集团")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 第一签约人Id
        /// </summary>
        [Display(Name = "所属集团")]
        public string FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Display(Name = "所属集团")]
        public string FirstSigner { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        [Display(Name = "所属集团")]
        public int CarCount { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Display(Name = "所属集团")]
        public string FeeType { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        [Display(Name = "所属集团")]
        public decimal? Money { get; set; }

        /// <summary>
        /// 所属业务员Id
        /// </summary>
        [Display(Name = "所属集团")]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Display(Name = "所属集团")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Display(Name = "所属集团")]
        public DateTime? FirstSigningTime { get; set; }
    }
}
