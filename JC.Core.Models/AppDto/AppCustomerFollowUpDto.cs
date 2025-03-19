using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AppDto
{
    /// <summary>
	/// 客户跟进Dto
	/// </summary>
    public class AppCustomerFollowUpDto
    {
		/// <summary>
		/// ID
		/// </summary>
		[Display(Name = "主键"), Required]
		public string Id { get; set; }

        /// <summary>
        /// 跟进模式（客户跟进、费用跟进）
        /// </summary>
        [Display(Name = "跟进模式（客户跟进、费用跟进）"), Required]
        public string FollowUpMode { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称"), Required]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 是否意向客户
        /// </summary>
        [Display(Name = "是否意向客户"), Required]
        public bool IsIntention { get; set; }

        /// <summary>
        /// 是否意向客户字符串
        /// </summary>
        [Display(Name = "是否意向客户字符串"), Required]
        public string IsIntentionStr { get; set; }

        /// <summary>
        /// 客户档案Id
        /// </summary>
        [Display(Name = "客户档案Id"), Required]
        public string CustomerArchivesId { get; set; }

        /// <summary>
        ///  上次跟进时间
        /// </summary>
        [Display(Name = "上次跟进时间"), Required]
        public DateTime? LastFollowUpDate { get; set; }

        /// <summary>
        ///  上次跟进时间字符串
        /// </summary>
        [Display(Name = "上次跟进时间字符串"), Required]
        public string LastFollowUpDateStr { get; set; }

        /// <summary>
        ///  合同开始时间字符串
        /// </summary>
        [Display(Name = "合同开始时间字符串"), Required]
        public string ContractStartDateStr { get; set; }

        /// <summary>
        ///  合同结束时间字符串
        /// </summary>
        [Display(Name = "合同结束时间字符串"), Required]
        public string ContractExpireDateStr { get; set; }

        /// <summary>
        ///  下次跟进时间
        /// </summary>
        [Display(Name = "下次跟进时间"), Required]
        public DateTime? NextFollowUpDate { get; set; }

        /// <summary>
        ///  下次跟进时间字符串
        /// </summary>
        [Display(Name = "下次跟进时间字符串"), Required]
        public string NextFollowUpDateStr { get; set; }

        /// <summary>
        ///  客户联系表id
        /// </summary>
        [Display(Name = "客户联系表id"), Required]
        public string CustomerContactId { get; set; }

        /// <summary>
        ///  跟进类型
        /// </summary>
        [Display(Name = "跟进类型"), Required]
        public string FollowUpType { get; set; }

        /// <summary>
        ///  跟进描述
        /// </summary>
        [Display(Name = "跟进描述"), Required]
        public string FollowUpDescription { get; set; }

        /// <summary>
        ///  地址
        /// </summary>
        [Display(Name = "地址"), Required]
        public string Address { get; set; }

        /// <summary>
        ///  跟进人
        /// </summary>
        [Display(Name = "跟进人"), Required]
        public string FollowUpPerson { get; set; }

        /// <summary>
        ///  车辆数
        /// </summary>
        [Display(Name = "车辆数"), Required]
        public int CarNumber { get; set; }

        /// <summary>
        ///  下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间"), Required]
        public DateTime? NextTimePayDate { get; set; }

        /// <summary>
        ///  下次缴费时间字符串
        /// </summary>
        [Display(Name = "下次缴费时间字符串"), Required]
        public string NextTimePayDateStr { get; set; }

        /// <summary>
        ///  联系人电话
        /// </summary>
        [Display(Name = "联系人电话"), Required]
        public string ContactNumber { get; set; }

        /// <summary>
        ///  拜访对象
        /// </summary>
        [Display(Name = "拜访对象"), Required]
        public string ProFessionalTitles { get; set; }

        /// <summary>
        ///  联系人
        /// </summary>
        [Display(Name = "联系人"), Required]
        public string ContactPerson { get; set; }

        /// <summary>
        ///  车牌号
        /// </summary>
        [Display(Name = "车牌号"), Required]
        public string CarNum { get; set; }

        /// <summary>
        ///  金额
        /// </summary>
        [Display(Name = "金额"), Required]
        public string Money { get; set; }

        /// <summary>
        ///  业务员id
        /// </summary>
        [Display(Name = "业务员id"), Required]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        ///  业务员名称
        /// </summary>
        [Display(Name = "业务员名称"), Required]
        public string BelongingBusinessName { get; set; }

        /// <summary>
        ///  日期字符串
        /// </summary>
        [Display(Name = "日期字符串"), Required]
        public string DateStr { get; set; }

        /// <summary>
        ///  行业待跟进客户数量
        /// </summary>
        [Display(Name = "行业待跟进客户数量"), Required]
        public string IndustryWaitFollowUpCount { get; set; }

        /// <summary>
        ///  行业已跟进客户数量
        /// </summary>
        [Display(Name = "行业已跟进客户数量"), Required]
        public string IndustryAlReadyFollowUpCount { get; set; }

        /// <summary>
        ///  意向待跟进客户数量
        /// </summary>
        [Display(Name = "意向待跟进客户数量"), Required]
        public string IntentionWaitFollowUpCount { get; set; }

        /// <summary>
        ///  意向已跟进客户数量
        /// </summary>
        [Display(Name = "意向已跟进客户数量"), Required]
        public string IntentionAlReadyFollowUpCount { get; set; }

        /// <summary>
        ///  下次提醒期限
        /// </summary>
        [Display(Name = "下次提醒期限"), Required]
        public int NextFollowRemindTerm { get; set; }

        /// <summary>
        ///  车载号
        /// </summary>
        [Display(Name = "车载号"), Required]
        public string TerminalID { get; set; }

        /// <summary>
        ///  车主联系方式
        /// </summary>
        [Display(Name = "车主联系方式"), Required]
        public string ContactMode { get; set; }

    }
}
