using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Prove
{
    /// <summary>
    /// 退网证明Dto
    /// </summary>
    [Display(Name = "退网证明Dto")]
    public class ExitWebProveDto
    {
        /// <summary>
        /// 主键id
        /// </summary>
        [Display(Name = "主键id")]
        public String Id { get; set; }

        /// <summary>
        /// 主键id数组
        /// </summary>
        [Display(Name = "主键id数组")]
        public String[] IdArray { get; set; }

        /// <summary>
        /// 主键id数组字符串
        /// </summary>
        [Display(Name = "主键id数组字符串")]
        public String IdArrayStr { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        [Display(Name = "操作人")]
        public String UserName { get; set; }

        /// <summary>
        /// 操作人Id
        /// </summary>
        [Display(Name = "操作人Id")]
        public String UserId { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public String Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        [Display(Name = "更新人")]
        public String Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 电子章使用
        /// </summary>
        [Display(Name = "电子章使用")]
        public String ElectronicSealUse { get; set; }

        /// <summary>
        /// 是否作废
        /// </summary>
        [Display(Name = "是否作废")]
        public bool IsInvalidated { get; set; }

        /// <summary>
        /// 是否作废
        /// </summary>
        [Display(Name = "是否作废")]
        public String IsInvalidatedStr { get; set; }

        /// <summary>
        /// 作废时间
        /// </summary>
        [Display(Name = "作废时间")]
        public DateTime? InvalidatedTime { get; set; }

        /// <summary>
        /// 作废人
        /// </summary>
        [Display(Name = "作废人")]
        public string InvalidatedName { get; set; }

        /// <summary>
        /// 打印时间
        /// </summary>
        [Display(Name = "打印时间")]
        public DateTime? PrintedTime { get; set; }

        /// <summary>
        /// 打印人
        /// </summary>
        [Display(Name = "打印人")]
        public string Printed { get; set; }

        /// <summary>
        /// 打印处理状态
        /// </summary>
        [Display(Name = "打印处理状态")]
        public string PrintedHandleState { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        [Display(Name = "审核时间")]
        public DateTime? AuditTime { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        [Display(Name = "审核人")]
        public string AuditName { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        [Display(Name = "审核状态")]
        public string AuditState { get; set; }

        /// <summary>
        /// 证明编号
        /// </summary>
        [Display(Name = "证明编号")]
        public string ProveNumber { get; set; }

        /// <summary>
        /// 车主/业主
        /// </summary>
        [Display(Name = "车主/业主")]
        public string CarOwner { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 入网时间
        /// </summary>
        [Display(Name = "入网时间")]
        public DateTime? NetworkAccessDate { get; set; }

        /// <summary>
        /// 退网时间
        /// </summary>
        [Display(Name = "退网时间")]
        public DateTime? LastOnlineDate { get; set; }

        /// <summary>
        /// 填表人
        /// </summary>
        [Display(Name = "填表人")]
        public string FillingName { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        [Display(Name = "车牌颜色")]
        public string LicensePlateColor { get; set; }

        /// <summary>
        /// 证明备注
        /// </summary>
        [Display(Name = "证明备注")]
        public string ProveRemarks { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 作废备注
        /// </summary>
        [Display(Name = "作废备注")]
        public string InvalidatedRemarks { get; set; }

        /// <summary>
        /// 审核备注
        /// </summary>
        [Display(Name = "审核备注")]
        public string AuditRemarks { get; set; }

        /// <summary>
        /// 车主联证明电子档地址
        /// </summary>
        [Display(Name = "车主联证明电子档地址")]
        public string CarOwnerAllyProveUrlAddress { get; set; }

        /// <summary>
        /// 车主联图片地址
        /// </summary>
        [Display(Name = "车主联图片地址")]
        public string CarOwnerAllyImageUrlAddress { get; set; }

        /// <summary>
        /// 运营商联证明电子档地址
        /// </summary>
        [Display(Name = "运营商联证明电子档地址")]
        public string CarrierAllyProveUrlAddress { get; set; }

        /// <summary>
        /// 运营商联图片地址
        /// </summary>
        [Display(Name = "运营商联图片地址")]
        public string CarrierAllyImageUrlAddress { get; set; }

        /// <summary>
        /// 运营商管理联证明电子档地址
        /// </summary>
        [Display(Name = "运营商管理联证明电子档地址")]
        public string CarrierManageAllyProveUrlAddress { get; set; }

        /// <summary>
        /// 运营商管理联图片地址
        /// </summary>
        [Display(Name = "运营商管理联图片地址")]
        public string CarrierManageAllyImageUrlAddress { get; set; }
    }
}
