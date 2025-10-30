using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Prove
{
    /// <summary>
    /// 维修证明Dto
    /// </summary>
    [Display(Name = "维修证明Dto")]
    public class MaintainProveDto
    {
        /// <summary>
        /// 主键id
        /// </summary>
        [Display(Name = "主键id")]
        public String Id { get; set; }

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
        /// 车牌颜色
        /// </summary>
        [Display(Name = "车牌颜色")]
        public string LicensePlateColor { get; set; }

        /// <summary>
        /// 报修时间
        /// </summary>
        [Display(Name = "报修时间")]
        public DateTime? RepairDate { get; set; }

        /// <summary>
        /// 修复时间
        /// </summary>
        [Display(Name = "修复时间")]
        public DateTime? MaintainDate { get; set; }

        /// <summary>
        /// 业务类别
        /// </summary>
        [Display(Name = "业务类别")]
        public string BusinessTypeStr { get; set; }

        /// <summary>
        /// 是否维修终端
        /// </summary>
        [Display(Name = "是否维修终端")]
        public bool IsMaintainVehicleTerminal { get; set; }

        /// <summary>
        /// 是否更换Sim
        /// </summary>
        [Display(Name = "是否更换Sim")]
        public bool IsReplaceSim { get; set; }

        /// <summary>
        /// 原卡号
        /// </summary>
        [Display(Name = "原卡号")]
        public string OldSImCardNumber { get; set; }

        /// <summary>
        /// 新卡号
        /// </summary>
        [Display(Name = "新卡号")]
        public string NewSImCardNumber { get; set; }

        /// <summary>
        /// 是否更换车载终端
        /// </summary>
        [Display(Name = "是否更换车载终端")]
        public bool IsReplaceVehicleTerminal { get; set; }

        /// <summary>
        /// 原终端型号
        /// </summary>
        [Display(Name = "原终端型号")]
        public string OldVehicleTerminalType { get; set; }

        /// <summary>
        /// 新终端型号
        /// </summary>
        [Display(Name = "新终端型号")]
        public string NewVehicleTerminalType { get; set; }

        /// <summary>
        /// 卫星定位模块型号
        /// </summary>
        [Display(Name = "卫星定位模块型号")]
        public string GpsDeviceType { get; set; }

        /// <summary>
        /// 生产厂家
        /// </summary>
        [Display(Name = "生产厂家")]
        public string ProduceFactory { get; set; }

        /// <summary>
        /// 卫星定位装置模式
        /// </summary>
        [Display(Name = "卫星定位装置模式")]
        public string GpsDeviceModel { get; set; }

        /// <summary>
        /// 业务经办人
        /// </summary>
        [Display(Name = "业务经办人")]
        public string HandleName { get; set; }

        /// <summary>
        /// 业务经办人联系手机
        /// </summary>
        [Display(Name = "业务经办人联系手机")]
        public string HandleDriverTel { get; set; }

        /// <summary>
        /// 经办时间
        /// </summary>
        [Display(Name = "经办时间")]
        public DateTime? HandleDate { get; set; }

        /// <summary>
        /// 维修人员
        /// </summary>
        [Display(Name = "维修人员")]
        public string WorkMan { get; set; }

        /// <summary>
        /// 维修人员联系手机
        /// </summary>
        [Display(Name = "维修人员联系手机")]
        public string WorkManDriverTel { get; set; }

        /// <summary>
        /// 维修时间
        /// </summary>
        [Display(Name = "维修时间")]
        public DateTime? WorkDate { get; set; }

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
    }
}

