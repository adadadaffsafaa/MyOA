using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Prove
{
    public class MaintainProveEntity : BaseEntity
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
        /// 业主/车主
        /// </summary>
        [Description("业主/车主")]
        public string CarOwner { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        [Description("车牌颜色")]
        public string LicensePlateColor { get; set; }

        /// <summary>
        /// 报修时间
        /// </summary>
        [Description("报修时间")]
        public DateTime? RepairDate { get; set; }

        /// <summary>
        /// 修复时间
        /// </summary>
        [Description("修复时间")]
        public DateTime? MaintainDate { get; set; }

        /// <summary>
        /// 是否维修终端
        /// </summary>
        [Description("是否维修终端")]
        public bool IsMaintainVehicleTerminal { get; set; }

        /// <summary>
        /// 是否更换Sim
        /// </summary>
        [Description("是否更换Sim")]
        public bool IsReplaceSim { get; set; }

        /// <summary>
        /// 原卡号
        /// </summary>
        [Description("原卡号")]
        public string OldSImCardNumber { get; set; }

        /// <summary>
        /// 新卡号
        /// </summary>
        [Description("新卡号")]
        public string NewSImCardNumber { get; set; }

        /// <summary>
        /// 是否更换车载终端
        /// </summary>
        [Description("是否更换车载终端")]
        public bool IsReplaceVehicleTerminal { get; set; }

        /// <summary>
        /// 原终端型号
        /// </summary>
        [Description("原终端型号")]
        public string OldVehicleTerminalType { get; set; }

        /// <summary>
        /// 新终端型号
        /// </summary>
        [Description("新终端型号")]
        public string NewVehicleTerminalType { get; set; }

        /// <summary>
        /// 卫星定位模块型号
        /// </summary>
        [Description("卫星定位模块型号")]
        public string GpsDeviceType { get; set; }

        /// <summary>
        /// 生产厂家
        /// </summary>
        [Description("生产厂家")]
        public string ProduceFactory { get; set; }

        /// <summary>
        /// 卫星定位装置模式
        /// </summary>
        [Description("卫星定位装置模式")]
        public string GpsDeviceModel { get; set; }

        /// <summary>
        /// 业务经办人
        /// </summary>
        [Description("业务经办人")]
        public string HandleName { get; set; }

        /// <summary>
        /// 业务经办人联系手机
        /// </summary>
        [Description("业务经办人联系手机")]
        public string HandleDriverTel { get; set; }

        /// <summary>
        /// 经办时间
        /// </summary>
        [Description("经办时间")]
        public DateTime? HandleDate { get; set; }

        /// <summary>
        /// 维修人员
        /// </summary>
        [Description("维修人员")]
        public string WorkMan { get; set; }

        /// <summary>
        /// 维修人员联系手机
        /// </summary>
        [Description("维修人员联系手机")]
        public string WorkManDriverTel { get; set; }

        /// <summary>
        /// 维修时间
        /// </summary>
        [Description("维修时间")]
        public DateTime? WorkDate { get; set; }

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
    }
}
