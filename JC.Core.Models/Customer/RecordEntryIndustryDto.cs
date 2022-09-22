using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Customer
{
    public class RecordEntryIndustryDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 客户全称
        /// </summary>
        [Display(Name = "客户全称")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 车辆总数
        /// </summary>
        [Display(Name = "车辆总数")]
        public String CarSum { get; set; }

        /// <summary>
        /// 入账车辆数
        /// </summary>
        [Display(Name = "入账车辆数")]
        public String EntryCarNum { get; set; }

        /// <summary>
        /// 入账总金额
        /// </summary>
        [Display(Name = "入账总金额")]
        public decimal? EntryAmounts { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public String CustomerType { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员")]
        public String EntryBusiness { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Display(Name = "费用类型")]
        public String CostType { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 所属业务员id
        /// </summary>
        [Display(Name = "所属业务员id")]
        public String BelongingBusinessId { get; set; }

        /// <summary>c
        /// 行业入账ID
        /// </summary>
        [Display(Name = "行业入账id")]
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name = "入账时间")]
        public DateTime? EntryDate { get; set; }
    }
}
