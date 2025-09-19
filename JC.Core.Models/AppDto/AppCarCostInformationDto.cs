using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
	/// <summary>
	/// 费用接口Dto
	/// </summary>
	public class AppCarCostInformationDto
	{
		/// <summary>
		/// ID
		/// </summary>z
		[Display(Name = "主键")]
		public string Id { get; set; }

		/// <summary>
		/// 基础资料id
		/// </summary>z
		[Display(Name = "基础资料id")]
		public string BasicInformationId { get; set; }

		/// <summary>
		/// 使用状态（在网、退网、暂停、已报废）
		/// </summary>
		[Display(Name = "使用状态")]
		public string UseState { get; set; }

		/// <summary>
		/// 车牌号
		/// </summary>
		[Display(Name = "车辆名称")]
		public string CarNum { get; set; }

		/// <summary>
		/// 单位名称
		/// </summary>
		[Display(Name = "单位名称")]
		public string CostomerUnit { get; set; }

		/// <summary>
		/// 车辆类型
		/// </summary>
		[Display(Name = "车辆类型")]
		public string CarType { get; set; }

		/// <summary>
		/// 安装模式
		/// </summary>
		[Display(Name = "安装模式")]
		public string InstallationMode { get; set; }

		/// <summary>
		/// 客户类型
		/// </summary>
		[Display(Name = "客户类型")]
		public string CostomerType { get; set; }

		/// <summary>
		/// SIM卡号
		/// </summary>
		[Display(Name = "安装地址")]
		public string SimId { get; set; }

		/// <summary>
		/// 车载号
		/// </summary>
		[Display(Name = "车载号")]
		public string TerminalID { get; set; }

		/// <summary>
		/// 隶属车队
		/// </summary>
		[Display(Name = "隶属车队")]
		public string MotorCade { get; set; }

		/// <summary>
		/// 安装日期
		/// </summary>
		[Display(Name = "安装日期")]
		public string InstallDate { get; set; }

		/// <summary>
		/// 安装业务员
		/// </summary>
		[Display(Name = "安装业务员")]
		public string Business { get; set; }

		/// <summary>
		/// 入账业务员
		/// </summary>
		[Display(Name = "入账业务员")]
		public string EntryBusiness { get; set; }

		/// <summary>
		/// 所属业务员
		/// </summary>
		[Display(Name = "所属业务员")]
		public string BelongingBusiness { get; set; }

		/// <summary>
		/// 所属业务员Id
		/// </summary>
		[Display(Name = "所属业务员Id")]
		public string BelongingBusinessId { get; set; }

		/// <summary>
		/// 第一签约人
		/// </summary>
		[Display(Name = "第一签约人")]
		public string FirstSigner { get; set; }

		/// <summary>
		/// 第一签约时间
		/// </summary>
		[Display(Name = "第一签约时间")]
		public string FirstSigningTime { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Display(Name = "费用类型")]
        public string CostType { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Display(Name = "服务费")]
		public string ServiceFee { get; set; }

		/// <summary>
		/// 服务费
		/// </summary>
		[Display(Name = "服务费")]
		public decimal? ServiceFeeDecimal { get; set; }

		/// <summary>
		/// 服务费累计欠款
		/// </summary>
		[Display(Name = "服务费累计欠款")]
		public string AccumulatedServiceFee { get; set; }

		/// <summary>
		/// 服务费单位
		/// </summary>
		[Display(Name = "服务费单位")]
		public string ServiceFeeUnit { get; set; }

		/// <summary>
		/// 安装费
		/// </summary>
		[Display(Name = "安装费")]
		public string InstallFee { get; set; }

		/// <summary>
		/// 已收金额
		/// </summary>
		[Display(Name = "已收金额")]
		public string ReceivedAmount { get; set; }

		/// <summary>
		/// 未收金额
		/// </summary>
		[Display(Name = "未收金额")]
		public string NotReceivedAmount { get; set; }

		/// <summary>
		/// 未收金额
		/// </summary>
		[Display(Name = "未收金额")]
		public decimal? NotReceivedAmountDecimal { get; set; }

		/// <summary>
		/// 下次缴费时间
		/// </summary>
		[Display(Name = "下次缴费时间")]
		public string NextTimePayDate { get; set; }

		/// <summary>
		/// 下次缴费时间
		/// </summary>
		[Display(Name = "下次缴费时间")]
		public DateTime? NextTimePayDateTime { get; set; }

		/// <summary>
		/// 车主联系方式
		/// </summary>
		[Display(Name = "车主联系方式")]
		public string ContactMode { get; set; }

		/// <summary>
		/// 车辆数
		/// </summary>
		[Display(Name = "车辆数")]
		public string CarCount { get; set; }

		/// <summary>
		/// 服务费欠款
		/// </summary>
		[Display(Name = "服务费欠款")]
		public string ServiceExpirationFee { get; set; }

		/// <summary>
		/// 安装费欠款
		/// </summary>
		[Display(Name = "安装费欠款")]
		public string InstallExpirationFee { get; set; }

		/// <summary>
		/// 安装到期数量
		/// </summary>
		[Display(Name = "安装到期数量")]
		public string InstallFeeCarCount { get; set; }

		/// <summary>
		/// 服务到期数量
		/// </summary>
		[Display(Name = "服务到期数量")]
		public string ServiceFeeCarCount { get; set; }

		/// <summary>
		/// 服务费超期客户数
		/// </summary>
		[Display(Name = "服务费超期客户数")]
		public string ServiceFeeExpireCostomerUnitCount { get; set; }

		/// <summary>
		/// 新装未回款车辆数
		/// </summary>
		[Display(Name = "新装未回款车辆数")]
		public string InstallFeeExpireCarCount { get; set; }

		/// <summary>
		/// 跟进客户数量
		/// </summary>
		[Display(Name = "跟进客户数量")]
		public string FollowCount { get; set; }

		/// <summary>
		/// 个人车跟进数量
		/// </summary>
		[Display(Name = "个人车跟进数量")]
		public string PrivateCarFollowCount { get; set; }

		/// <summary>
		/// 服务费超期金额
		/// </summary>
		[Display(Name = "服务费超期金额")]
        public string ServiceFeeExpireAmount { get; set; }

        /// <summary>
        /// 新装未回款金额
        /// </summary>
        [Display(Name = "新装未回款金额")]
        public string InstallFeeExpireAmount { get; set; }

		/// <summary>
		/// 最后跟进时间
		/// </summary>
		[Display(Name = "最后跟进时间")]
		public DateTime? LastFollowUpDate { get; set; }

		/// <summary>
		/// 最后跟进时间
		/// </summary>
		[Display(Name = "最后跟进时间")]
		public string LastFollowUpDateStr { get; set; }

		/// <summary>
		/// 客户档案id
		/// </summary>
		[Display(Name = "客户档案id")]
		public string CustomerArchivesId { get; set; }

		/// <summary>
		/// 行业车安装费欠款
		/// </summary>
		[Display(Name = "行业车安装费欠款")]
		public string IndustryInstallExpirationFee { get; set; }

		/// <summary>
		/// 个人车安装费欠款
		/// </summary>
		[Display(Name = "个人车安装费欠款")]
		public string PrivateInstallExpirationFee { get; set; }

		/// <summary>
		/// 行业车安装费到期数量
		/// </summary>
		[Display(Name = "行业车安装费到期数量")]
		public string IndustryInstallExpirationCarNumBer { get; set; }

		/// <summary>
		/// 个人车安装费到期数量
		/// </summary>
		[Display(Name = "个人车安装费到期数量")]
		public string PrivateInstallExpirationCarNumBer { get; set; }

		/// <summary>
		/// 行业车服务费欠款
		/// </summary>
		[Display(Name = "行业车服务费欠款")]
		public string IndustryServiceExpirationFee { get; set; }

		/// <summary>
		/// 个人车服务费欠款
		/// </summary>
		[Display(Name = "个人车服务费欠款")]
		public string PrivateServiceExpirationFee { get; set; }

		/// <summary>
		/// 行业车服务费到期数量
		/// </summary>
		[Display(Name = "行业车服务费到期数量")]
		public string IndustryServiceExpirationCarNumBer { get; set; }

		/// <summary>
		/// 个人车服务费到期数量
		/// </summary>
		[Display(Name = "个人车服务费到期数量")]
		public string PrivateServiceExpirationCarNumBer { get; set; }
	}
}
