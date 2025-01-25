using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AppDto
{
    /// <summary>
	/// 钉钉添加入账Dto
	/// </summary>
    public class AddRecordedDto
    {
        /// <summary>
		/// ID
		/// </summary>
		[Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称"), Required]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号"), Required]
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号"), Required]
        public string TerminalID { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员"), Required]
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员Id
        /// </summary>
        [Display(Name = "入账业务员Id"), Required]
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 实际收款人
        /// </summary>
        [Display(Name = "实际收款人"), Required]
        public string RealityCollectionPeople { get; set; }

        /// <summary>
        /// 实际收款人Id
        /// </summary>
        [Display(Name = "实际收款人Id"), Required]
        public string RealityCollectionPeopleId { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Display(Name = "费用类型"), Required]
        public string FeeType { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额"), Required]
        public string EntryMoney { get; set; }

        /// <summary>
        /// 服务起始时间
        /// </summary>
        [Display(Name = "服务起始时间"), Required]
        public string ServiceBeginTime { get; set; }

        /// <summary>
        /// 服务截止时间
        /// </summary>
        [Display(Name = "服务截止时间"), Required]
        public string ServiceEndTime { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式"), Required]
        public string EntryType { get; set; }

        /// <summary>
        /// 入账时间字符串
        /// </summary>
        [Display(Name = "入账时间字符串"), Required]
        public string EntryDateStr { get; set; }

        /// <summary>
        /// 是否开票
        /// </summary>
        [Display(Name = "是否开票"), Required]
        public string IsNotInvoice { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        [Display(Name = "优惠金额"), Required]
        public decimal? PreferentialAmount { get; set; }

        /// <summary>
        /// 优惠月数
        /// </summary>
        [Display(Name = "优惠月数"), Required]
        public int PreferentialMonths { get; set; }

        /// <summary>
        /// 入账备注
        /// </summary>
        [Display(Name = "入账备注"), Required]
        public string EntryRemarks { get; set; }

        /// <summary>
        /// 车辆信息字符串
        /// </summary>
        [Display(Name = "车辆信息字符串"), Required]
        public string CarMessageShowStr { get; set; }

        /// <summary>
        /// 车牌号数组字符串
        /// </summary>
        [Display(Name = "车牌号数组字符串"), Required]
        public string CarNumArrayStr { get; set; }

        /// <summary>
        /// 车载号数组字符串
        /// </summary>
        [Display(Name = "车载号数组字符串"), Required]
        public string TerminalIDArrayStr { get; set; }

        /// <summary>
        /// 服务起始时间数组字符串
        /// </summary>
        [Display(Name = "服务起始时间数组字符串"), Required]
        public string ServiceBeginTimeArrayStr { get; set; }

        /// <summary>
        /// 服务截止数组字符串
        /// </summary>
        [Display(Name = "服务截止数组字符串"), Required]
        public string ServiceEndTimeArrayStr { get; set; }

        /// <summary>
        /// 车辆数字符串
        /// </summary>
        [Display(Name = "车辆数字符串"), Required]
        public string CarSum { get; set; }

        /// <summary>
        /// 使用状态（在网、退网、暂停、已报废）
        /// </summary>
        [Display(Name = " 使用状态（在网、退网、暂停、已报废）"), Required]
        public string UseState { get; set; }
    }
}
