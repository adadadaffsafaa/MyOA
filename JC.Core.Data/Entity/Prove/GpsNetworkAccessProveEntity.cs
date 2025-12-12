using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Prove
{
    /// <summary>
    /// GPS入网证明实体
    /// </summary>
    public class GpsNetworkAccessProveEntity : BaseEntity
    {
        /// <summary>
        /// 打印人
        /// </summary>
        [Description("打印人")]
        public string Printed { get; set; }

        /// <summary>
        /// 打印时间
        /// </summary>
        [Description("打印时间")]
        public DateTime? PrintedTime { get; set; }

        /// <summary>
        /// 业户/车主
        /// </summary>
        [Description("业户/车主")]
        public string CarOwner { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Description("联系人")]
        public string Contacts { get; set; }

        /// <summary>
        /// 联系手机
        /// </summary>
        [Description("联系手机")]
        public string ContactPhone { get; set; }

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
        /// 车载号
        /// </summary>
        [Description("车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        [Description("车辆类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 车辆品牌
        /// </summary>
        [Description("车辆品牌")]
        public string CarBrand { get; set; }

        /// <summary>
        /// 车辆型号
        /// </summary>
        [Description("车辆型号")]
        public string CarModel { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        [Description("车架号")]
        public string FrameNumber { get; set; }

        /// <summary>
        /// 准牵引总质量
        /// </summary>
        [Description("准牵引总质量")]
        public string QuasiTractionTotalMass { get; set; }

        /// <summary>
        /// 核定载质量
        /// </summary>
        [Description("核定载质量")]
        public string ApprovedLoadCapacity { get; set; }

        /// <summary>
        /// 核定载客数
        /// </summary>
        [Description("核定载客数")]
        public string ApprovedPassengerCapacity { get; set; }

        /// <summary>
        /// 车载终端型号
        /// </summary>
        [Description("车载终端型号")]
        public string VehicleTerminalModel { get; set; }

        /// <summary>
        /// 入网类型（初次入网、转网接入）
        /// </summary>
        [Description("入网类型（初次入网、转网接入）")]
        public string NetworkAccessType { get; set; }

        /// <summary>
        /// 生产厂家
        /// </summary>
        [Description("生产厂家")]
        public string ProduceFactory { get; set; }

        /// <summary>
        /// 交通运输部公告批次   
        /// </summary>
        [Description("交通运输部公告批次")]
        public string AnnouncementBatch { get; set; }

        /// <summary>
        /// 卫星定位装置模式
        /// </summary>
        [Description("卫星定位装置模式")]
        public string GpsDeviceMode { get; set; }

        /// <summary>
        /// 卫星定位模块型号
        /// </summary>
        [Description("卫星定位模块型号")]
        public string GpsDeviceType { get; set; }

        /// <summary>
        /// 安装方式（前装后装）
        /// </summary>
        [Description("安装方式（前装后装）")]
        public string InstallMethod { get; set; }

        /// <summary>
        /// Sim卡号
        /// </summary>
        [Description("Sim卡号")]
        public string SimCardNumber { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Description("设备名称")]
        public string EquipmentName { get; set; }

        /// <summary>
        /// 入网时间
        /// </summary>
        [Description("入网时间")]
        public DateTime? NetworkAccessDate { get; set; }

        /// <summary>
        /// 经办人
        /// </summary>
        [Description("经办人")]
        public string HandledBy { get; set; }

        /// <summary>
        /// 经办人手机
        /// </summary>
        [Description("经办人手机")]
        public string HandledByPhone { get; set; }

        /// <summary>
        /// 是否打印实体证明
        /// </summary>
        [Description("是否打印实体证明")]
        public bool IsPrinted { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        [Description("处理状态")]
        public string HandleState { get; set; }

        /// <summary>
        /// 批量下单id
        /// </summary>
        [Description("批量下单id")]
        public string BatchPlaceAnOrderId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Description("所属业务员")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 所属业务员id
        /// </summary>
        [Description("所属业务员id")]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 证明编号
        /// </summary>
        [Description("证明编号")]
        public string ProveNumber { get; set; }

        /// <summary>
        /// 证明类型（空白单，不完整信息单，完整信息单）
        /// </summary>
        [Description("证明类型")]
        public string ProveType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 车主联证明电子档地址
        /// </summary>
        [Description("车主联证明电子档地址")]
        public string CarOwnerAllyProveUrlAddress { get; set; }

        /// <summary>
        /// 运管机构联证明电子档地址
        /// </summary>
        [Description("运管机构联证明电子档地址")]
        public string CarrierManageAllyProveUrlAddress { get; set; }
    }
}
