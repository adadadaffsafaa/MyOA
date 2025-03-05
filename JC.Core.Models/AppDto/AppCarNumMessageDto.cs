using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AppDto
{
    public class AppCarNumMessageDto
    {
        /// <summary>
		/// ID
		/// </summary>
		[Display(Name = "主键")]
        public string Id { get; set; }

        /// <summary>
		/// text
		/// </summary>
		[Display(Name = "text")]
        public string Text { get; set; }

        /// <summary>
		/// value
		/// </summary>
		[Display(Name = "value")]
        public string Value { get; set; }

        /// <summary>
        /// 客户单位名称
        /// </summary>
        [Display(Name = "客户单位名称")]
        public string CostomerUnit { get; set; }


        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        [Display(Name = "安装日期")]
        public string InstallDateStr { get; set; }

        /// <summary>
        /// 安装业务员
        /// </summary>
        [Display(Name = "安装业务员")]
        public string Business { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Display(Name = "第一签约人")]
        public string FirstSigner { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Display(Name = "第一签约时间")]
        public string FirstSigningTimeStr { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Display(Name = "所属业务员")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Display(Name = "服务费")]
        public string ServiceFee { get; set; }

        // <summary>
        /// 缴费方式
        /// </summary>
        [Display(Name = "缴费方式")]
        public string PaymentMode { get; set; }


        /// <summary>
        /// 安装费
        /// </summary>
        [Display(Name = "安装费")]
        public string InstallFee { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间")]
        public string NextTimePayDateStr { get; set; }


        /// <summary>
        /// 使用状态
        /// </summary>
        [Display(Name = "使用状态")]
        public string UseState { get; set; }

        /// <summary>
        /// 车主联系方式
        /// </summary>
        [Display(Name = "车主联系方式")]
        public string ContactMode { get; set; }

        /// <summary>
        /// 跟进人
        /// </summary>
        [Display(Name = "跟进人")]
        public string Creator { get; set; }

        /// <summary>
        /// 跟进时间
        /// </summary>
        [Display(Name = "跟进时间")]
        public string CreateDateTimeStr { get; set; }

        /// <summary>
        /// 跟进内容
        /// </summary>
        [Display(Name = "跟进内容")]
        public string ModifiedContent { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员")]
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name = "入账时间")]
        public string EntryDateStr { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public string EntryAmounts { get; set; }

        /// <summary>
        /// 回款类型
        /// </summary>
        [Display(Name = "回款类型")]
        public string PaymentType { get; set; }

        /// <summary>
        /// 服务费欠款金额
        /// </summary>
        [Display(Name = "服务费欠款金额")]
        public string ServiceExpirationAmount { get; set; }

        /// <summary>
        /// 安装费未收金额
        /// </summary>
        [Display(Name = "安装费未收金额")]
        public string InstallNotReceivedAmount { get; set; }

    }
}
