using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AppDto
{
    /// <summary>
    /// 钉钉数据分析dto
    /// </summary>
    public class AppDataAnalyseDto
    {
        /// <summary>
		/// ID
		/// </summary>
		[Display(Name = "主键")]
        public string Id { get; set; }

        /// <summary>
		/// 业务员Id
		/// </summary>
		[Display(Name = "业务员Id")]
        public string BussinessId { get; set; }

        /// <summary>
		/// 业务员
		/// </summary>
		[Display(Name = "业务员")]
        public string Bussiness { get; set; }

        /// <summary>
		/// 安装费欠款
		/// </summary>
		[Display(Name = "安装费欠款")]
        public string InstallFeeDefaulters { get; set; }

		/// <summary>
		/// 服务费欠款
		/// </summary>
		[Display(Name = "服务费欠款")]
        public string SrviceFeeDefaulters { get; set; }

		/// <summary>
		/// 总欠款
		/// </summary>
		[Display(Name = "总欠款")]
        public string AllFeeDefaulters { get; set; }

		/// <summary>
		/// 安装费回款金额
		/// </summary>
		[Display(Name = "安装费回款金额")]
		public string InstallPaymentAmount { get; set; }

		/// <summary>
		/// 服务费回款金额
		/// </summary>
		[Display(Name = "服务费回款金额")]
		public string SrvicePaymentAmount { get; set; }

		/// <summary>
		/// 一站式回款金额
		/// </summary>
		[Display(Name = "一站式回款金额")]
		public string OneStopPaymentAmount { get; set; }

		/// <summary>
		/// 保险回款金额
		/// </summary>
		[Display(Name = "保险回款金额")]
		public string InSurancePaymentAmount { get; set; }

		/// <summary>
		/// 新装车辆数
		/// </summary>
		[Display(Name = "新装车辆数")]
		public string InstallCarSum { get; set; }

		/// <summary>
		/// 退网车辆数
		/// </summary>
		[Display(Name = "退网车辆数")]
		public string ExitWebCarSum { get; set; }

		/// <summary>
		/// 已合作客户数
		/// </summary>
		[Display(Name = "已合作客户数")]
		public string IndustryCustomerSum { get; set; }

		/// <summary>
		/// 意向客户数
		/// </summary>
		[Display(Name = "意向客户数")]
		public string IntentionCustomerSum { get; set; }

		/// <summary>
		/// 渠道客户数
		/// </summary>
		[Display(Name = "渠道客户数")]
		public string ChannelCustomerSum { get; set; }

		/// <summary>
		/// 代办客户数
		/// </summary>
		[Display(Name = "代办客户数")]
		public string AgentCustomerSum { get; set; }

		/// <summary>
		/// 新增已合作客户数
		/// </summary>
		[Display(Name = "新增已合作客户数")]
		public string AddIndustryCustomerSum { get; set; }

		/// <summary>
		/// 新增意向客户数
		/// </summary>
		[Display(Name = "新增意向客户数")]
		public string AddIntentionCustomerSum { get; set; }

		/// <summary>
		/// 新增渠道客户数
		/// </summary>
		[Display(Name = "新增渠道客户数")]
		public string AddChannelCustomerSum { get; set; }

		/// <summary>
		/// 新增代办客户数
		/// </summary>
		[Display(Name = "新增代办客户数")]
		public string AddAgentCustomerSum { get; set; }

		/// <summary>
		/// 意向转已合作客户数
		/// </summary>
		[Display(Name = "意向转已合作客户数")]
		public string ShiftIndustryCustomerSum { get; set; }

		/// <summary>
		/// 已合作转意向客户数
		/// </summary>
		[Display(Name = "已合作转意向客户数")]
		public string ShiftIntentionCustomerSum { get; set; }

		/// <summary>
		/// 已合作客户跟进数
		/// </summary>
		[Display(Name = "已合作客户跟进数")]
		public string IndustryCustomerFollowUpSum { get; set; }

		/// <summary>
		/// 意向客户跟进数
		/// </summary>
		[Display(Name = "意向客户跟进数")]
		public string IntentionCustomerFollowUpSum { get; set; }
	}
}
