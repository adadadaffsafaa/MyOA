using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Customer
{
   public  class IndustryCustomerMessageAllCarFiledDto
    {
        //--------------行业客户信息选择车辆Dto--------------
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public string Id { get; set; }

        /// <summary>
        /// 所选车辆主键数组
        /// </summary>
        [Display(Name = "主键数组")]
        public string[] SelectedIdArray { get; set; }


        /// <summary>
        /// 客户单位
        /// </summary>
        [Display(Name = "客户单位")]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        [Display(Name = "所属集团")]
        public string MemberShipGroup { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Display(Name = "车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        [Display(Name = "车辆数")]
        public int CarCount { get; set; }

        /// <summary>
        /// 费用类别
        /// </summary>
        [Display(Name = "费用类别")]
        public string FeeType { get; set; }

        /// <summary>
        /// 业务联系人
        /// </summary>
        [Display(Name = "业务联系人")]
        public string BusinessContacts { get; set; }

        /// <summary>
        /// 所选车辆信息
        /// </summary>
        [Display(Name = "所选车辆信息")]
        public string SelectedCarMessage { get; set; }

        /// <summary>
        /// 入账id
        /// </summary>
        [Display(Name = "入账id")]
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Display(Name = "金额")]
        public decimal Money { get; set; }

        /// <summary>
        /// 应收金额合计
        /// </summary>
        [Display(Name = "应收金额合计")]
        public decimal ReceivableAmoneySum { get; set; }

    }
}
