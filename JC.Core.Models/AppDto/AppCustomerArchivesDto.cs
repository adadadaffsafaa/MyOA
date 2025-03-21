using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AppDto
{
    public class AppCustomerArchivesDto
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [Display(Name = "主键Id")]
        public string Id { get; set; }

        /// <summary>
        /// 基础资料Id
        /// </summary>
        [Display(Name = "基础资料Id")]
        public string BasicInformationId { get; set; }

        /// <summary>
        /// 总车辆数
        /// </summary>
        [Display(Name = "总车辆数")]
        public string AllCarNumBer { get; set; }

        /// <summary>
        /// 行业车辆数
        /// </summary>
        [Display(Name = "行业车辆数")]
        public string IndustryCarNumBer { get; set; }

        /// <summary>
        /// 个人车辆数
        /// </summary>
        [Display(Name = "个人车辆数")]
        public string PrivateCarNumBer { get; set; }

        /// <summary>
        /// 总欠款
        /// </summary>
        [Display(Name = "总欠款")]
        public string AllExpiratFee { get; set; }

        /// <summary>
        /// 行业服务到期车辆数
        /// </summary>
        [Display(Name = "行业服务到期车辆数")]
        public string ServiceExpirationCarNumBer { get; set; }

        /// <summary>
        /// 行业服务欠款
        /// </summary>
        [Display(Name = "行业服务欠款")]
        public string ServiceExpirationFee { get; set; }

        /// <summary>
        /// 行业安装到期车辆数
        /// </summary>
        [Display(Name = "行业安装到期车辆数")]
        public string InstallExpirationCarNumBer { get; set; }

        /// <summary>
        /// 行业安装欠款
        /// </summary>
        [Display(Name = "行业安装欠款")]
        public string InstallExpirationFee { get; set; }

        /// <summary>
        /// 个人服务到期车辆数
        /// </summary>
        [Display(Name = "个人服务到期车辆数")]
        public string PrivateServiceExpirationCarNumBer { get; set; }

        /// <summary>
        /// 个人服务欠款
        /// </summary>
        [Display(Name = "个人服务欠款")]
        public string PrivateServiceExpirationFee { get; set; }

        /// <summary>
        /// 个人安装到期车辆数
        /// </summary>
        [Display(Name = "个人安装到期车辆数")]
        public string PrivateInstallExpirationCarNumBer { get; set; }

        /// <summary>
        /// 个人安装欠款
        /// </summary>
        [Display(Name = "个人安装欠款")]
        public string PrivateInstallExpirationFee { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Display(Name = "所属业务员")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 总回款
        /// </summary>
        [Display(Name = "总回款")]
        public string AllPaymentFee { get; set; }

        /// <summary>
        /// 最后客户跟进时间
        /// </summary>
        [Display(Name = "最后客户跟进时间")]
        public string LastFollowUpDateStr { get; set; }

        /// <summary>
        /// 最后费用跟进时间
        /// </summary>
        [Display(Name = "最后费用跟进时间")]
        public string LastFeeFollowUpDateStr { get; set; }

        /// <summary>
        /// 合同时间
        /// </summary>
        [Display(Name = "合同时间")]
        public string ContractDateStr { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称"), Required]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 是否意向客户字符串
        /// </summary>
        [Display(Name = "是否意向客户字符串"), Required]
        public string IsIntentionStr { get; set; }

        /// <summary>
        /// 客户级别字符串
        /// </summary>
        [Display(Name = "客户级别字符串")]
        public string CustomerLevelStr { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        [Display(Name = "负责人姓名")]
        public string Principal { get; set; }

        /// <summary>
        /// 负责人电话
        /// </summary>
        [Display(Name = "负责人电话")]
        public string PrincipalPhone { get; set; }

        /// <summary>
        /// 负责人职务
        /// </summary>
        [Display(Name = "负责人职务")]
        public string PrincipalDuty { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Display(Name = "第一签约人")]
        public string FirstSigner { get; set; }

        /// <summary>
        /// 第一签约时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "第一签约时间字符串")]
        public string FirstSigningTimeStr { get; set; }

        /// <summary>
        /// 合同开始时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "合同开始时间字符串")]
        public string ContractStartDateStr { get; set; }

        /// <summary>
        /// 合同结束时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "合同结束时间字符串")]
        public string ContractExpireDateStr { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [Display(Name = "地址")]
        public string Address { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public string Creator { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 下次缴费时间字符串
        /// </summary>
        [Display(Name = "下次缴费时间字符串")]
        public string NextTimePayDateStr { get; set; }

        /// <summary>
        /// 安装时间字符串
        /// </summary>
        [Display(Name = "安装时间字符串")]
        public string InstallDateStr { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Display(Name = "金额")]
        public string Money { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Display(Name = "服务费")]
        public string ServiceFee { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        [Display(Name = "安装费")]
        public string InstallFee { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        [Display(Name = "使用状态")]
        public string UseState { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Display(Name = "车类型")]
        public string CarType { get; set; }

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
    }
}
