using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class IndustryCustomerCarPayDto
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
        [Display(Name = "客户类型")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        public int CarCount { get; set; }

        /// <summary>
        /// 费用类别
        /// </summary>
        public string FeeType { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        public string AmountReceivable { get; set; }

        /// <summary>
        /// 业务联系人
        /// </summary>
        public string BusinessContacts { get; set; }

        /// <summary>
        /// 批量所选车辆ID
        /// </summary>
        public string Ids { get; set; }

        /// <summary>
        /// 所选车辆信息
        /// </summary>
        public string SelectCar { get; set; }
    }
}