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
		[Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
		/// 业务员Id
		/// </summary>
		[Display(Name = "业务员Id"), Required]
        public string BussinessId { get; set; }

        /// <summary>
		/// 业务员
		/// </summary>
		[Display(Name = "业务员"), Required]
        public string Bussiness { get; set; }

        /// <summary>
		/// 安装费欠款
		/// </summary>
		[Display(Name = "安装费欠款"), Required]
        public string InstallFeeDefaulters { get; set; }

		/// <summary>
		/// 服务费欠款
		/// </summary>
		[Display(Name = "服务费欠款"), Required]
        public string SrviceFeeDefaulters { get; set; }

		/// <summary>
		/// 总欠款
		/// </summary>
		[Display(Name = "总欠款"), Required]
        public string AllFeeDefaulters { get; set; }

		/// <summary>
		/// 安装费回款金额
		/// </summary>
		[Display(Name = "安装费回款金额"), Required]
		public string InstallPaymentAmount { get; set; }

		/// <summary>
		/// 服务费回款金额
		/// </summary>
		[Display(Name = "服务费回款金额"), Required]
		public string SrvicePaymentAmount { get; set; }

		/// <summary>
		/// 一站式回款金额
		/// </summary>
		[Display(Name = "一站式回款金额"), Required]
		public string OneStopPaymentAmount { get; set; }

		/// <summary>
		/// 保险回款金额
		/// </summary>
		[Display(Name = "保险回款金额"), Required]
		public string InSurancePaymentAmount { get; set; }
	}
}
