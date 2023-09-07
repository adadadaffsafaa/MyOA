using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Customer
{
    public class RecordEntryIndustryDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public string Id { get; set; }

        /// <summary>
        /// 客户全称
        /// </summary>
        [Display(Name = "客户全称")]
        public string CostomerUnit { get; set; }


        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 车辆总数
        /// </summary>
        [Display(Name = "车辆总数")]
        public string CarSum { get; set; }

        /// <summary>
        /// 入账车辆数
        /// </summary>
        [Display(Name = "入账车辆数")]
        public string EntryCarNum { get; set; }

        /// <summary>
        /// 入账总金额
        /// </summary>
        [Display(Name = "入账总金额")]
        public decimal? EntryAmounts { get; set; }


        /// <summary>
        /// 优惠金额（默认0）
        /// </summary>
        [Display(Name = "优惠金额")]
        public decimal? PreferentialAmount { get; set; } = 0;

        /// <summary>
        /// 优惠月数（默认0）
        /// </summary>
        [Display(Name = "优惠月数")]
        public int PreferentialMonths { get; set; } = 0;

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员")]
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public string EntryType { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Display(Name = "费用类型")]
        public string CostType { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Display(Name = "所属业务员")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 所属业务员id
        /// </summary>
        [Display(Name = "所属业务员id")]
        public string BelongingBusinessId { get; set; }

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

        /// <summary>
        /// 入账时间字符串
        /// </summary>
        [Display(Name = "入账时间字符串")]
        public string EntryDateStr { get; set; }

        /// <summary>
        /// 下次缴费时间字符串
        /// </summary>
        [Display(Name = "下次缴费时间字符串")]
        public string NextTimePayDateStr { get; set; }

        /// <summary>
        /// 入账审核状态
        /// </summary>
        [Display(Name = "入账审核状态")]
        public string EntryAuditState { get; set; }

        /// <summary>
        /// 基础资料id
        /// </summary>
        [Display(Name = "基础资料id")]
        public string BasicinformationId { get; set; }

        /// <summary>
        /// 保险id
        /// </summary>
        [Display(Name = "保险id")]
        public string OneStopinSuranceId { get; set; }

        /// <summary>
        /// 保险种类
        /// </summary>
        [Display(Name = "保险种类")]
        public string InSuranceType { get; set; }
    }
}
