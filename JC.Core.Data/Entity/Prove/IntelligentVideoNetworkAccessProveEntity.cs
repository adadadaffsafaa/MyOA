using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Prove
{
    /// <summary>
    /// 智能视频入账证明实体
    /// </summary>
    public class IntelligentVideoNetworkAccessProveEntity : BaseEntity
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
        /// 车架号
        /// </summary>
        [Description("车架号")]
        public string FrameNumber { get; set; }

        /// <summary>
        /// 入网类型（初次入网、转网接入）
        /// </summary>
        [Description("入网类型（初次入网、转网接入）")]
        public string NetworkAccessType { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Description("设备名称")]
        public string EquipmentName { get; set; }

        /// <summary>
        /// 监控装置型号
        /// </summary>
        [Description("监控装置型号")]
        public string MonitoringDeviceModel { get; set; }

        /// <summary>
        /// 生产厂家
        /// </summary>
        [Description("生产厂家")]
        public string Manufacturer { get; set; }

        /// <summary>
        /// 公告批次
        /// </summary>
        [Description("公告批次")]
        public string AnnouncementBatch { get; set; }

        /// <summary>
        /// 安装位置
        /// </summary>
        [Description("安装位置")]
        public string InstallPosition { get; set; }

        /// <summary>
        /// 是否符合苏标要求
        /// </summary>
        [Description("是否符合苏标要求")]
        public string ComplyWithSuBiao { get; set; }

        /// <summary>
        /// 安装测试
        /// </summary>
        [Description("安装测试")]
        public string InstallTest { get; set; }

        /// <summary>
        /// 入网时间
        /// </summary>
        [Description("入网时间")]
        public DateTime? NetworkAccessDate { get; set; }

        /// <summary>
        /// 摄像头数量
        /// </summary>
        [Description("摄像头数量")]
        public int CameraNum { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        [Description("处理状态")]
        public string HandleState { get; set; }

        /// <summary>
        /// 是否打印实体证明
        /// </summary>
        [Description("是否打印实体证明")]
        public bool IsPrinted { get; set; }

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
        /// 证明类型（作废单，空白单，不完整信息，完整信息）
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
