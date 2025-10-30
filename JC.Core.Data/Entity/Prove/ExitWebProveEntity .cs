using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Prove
{
    public class ExitWebProveEntity : BaseEntity
    {
        /// <summary>
        /// 电子章使用
        /// </summary>
        [Description("电子章使用")]
        public string ElectronicSealUse { get; set; }

        /// <summary>
        /// 是否作废
        /// </summary>
        [Description("是否作废")]
        public bool IsInvalidated { get; set; }

        /// <summary>
        /// 作废时间
        /// </summary>
        [Description("作废时间")]
        public DateTime? InvalidatedTime { get; set; }

        /// <summary>
        /// 作废人
        /// </summary>
        [Description("作废人")]
        public string InvalidatedName { get; set; }

        /// <summary>
        /// 打印时间
        /// </summary>
        [Description("打印时间")]
        public DateTime? PrintedTime { get; set; }

        /// <summary>
        /// 打印人
        /// </summary>
        [Description("打印人")]
        public string Printed { get; set; }

        /// <summary>
        /// 打印处理状态
        /// </summary>
        [Description("打印处理状态")]
        public string PrintedHandleState { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        [Description("审核时间")]
        public DateTime? AuditTime { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        [Description("审核人")]
        public string AuditName { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        [Description("审核状态")]
        public string AuditState { get; set; }

        /// <summary>
        /// 证明编号
        /// </summary>
        [Description("证明编号")]
        public string ProveNumber { get; set; }

        /// <summary>
        /// 车主/业主
        /// </summary>
        [Description("车主/业主")]
        public string CarOwner { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 入网时间
        /// </summary>
        [Description("入网时间")]
        public DateTime? NetworkAccessDate { get; set; }

        /// <summary>
        /// 退网时间
        /// </summary>
        [Description("退网时间")]
        public DateTime? LastOnlineDate { get; set; }

        /// <summary>
        /// 填表人
        /// </summary>
        [Description("填表人")]
        public string FillingName { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        [Description("车牌颜色")]
        public string LicensePlateColor { get; set; }

        /// <summary>
        /// 证明备注
        /// </summary>
        [Description("证明备注")]
        public string ProveRemarks { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 作废备注
        /// </summary>
        [Description("作废备注")]
        public string InvalidatedRemarks { get; set; }

        /// <summary>
        /// 审核备注
        /// </summary>
        [Description("审核备注")]
        public string AuditRemarks { get; set; }

        /// <summary>
        /// 车主联证明电子档地址
        /// </summary>
        [Description("车主联证明电子档地址")]
        public string CarOwnerAllyProveUrlAddress { get; set; }

        /// <summary>
        /// 车主联图片地址
        /// </summary>
        [Description("车主联图片地址")]
        public string CarOwnerAllyImageUrlAddress { get; set; }

        /// <summary>
        /// 运营商联证明电子档地址
        /// </summary>
        [Description("运营商联证明电子档地址")]
        public string CarrierAllyProveUrlAddress { get; set; }

        /// <summary>
        /// 运营商联图片地址
        /// </summary>
        [Description("运营商联图片地址")]
        public string CarrierAllyImageUrlAddress { get; set; }

        /// <summary>
        /// 运营商管理联证明电子档地址
        /// </summary>
        [Description("运营商管理联证明电子档地址")]
        public string CarrierManageAllyProveUrlAddress { get; set; }

        /// <summary>
        /// 运营商管理联图片地址
        /// </summary>
        [Description("运营商管理联图片地址")]
        public string CarrierManageAllyImageUrlAddress { get; set; }
    }
}
