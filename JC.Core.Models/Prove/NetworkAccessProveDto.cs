using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Prove
{
    /// <summary>
    /// 入网证明Dto
    /// </summary>
    [Display(Name = "入网证明Dto")]
    public class NetworkAccessProveDto
    {
		/// <summary>
		/// 主键id
		/// </summary>
		[Display(Name = "主键id")]
        public String Id { get; set; }

		/// <summary>
		/// 主键id数组字符串
		/// </summary>
		[Display(Name = "主键id数组字符串")]
		public String IdArrayStr { get; set; }

        /// <summary>
		/// 是否完整
		/// </summary>
		[Display(Name = "是否完整")]
        public bool BoolFull { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        [Display(Name = "处理状态")]
        public String HandleState { get; set; }

		/// <summary>
		/// 入网类型
		/// </summary>
		[Display(Name = "入网类型")]
		public String NetworkAccessProveType { get; set; }

		/// <summary>
		/// 车主
		/// </summary>
		[Display(Name = "车主")]
        public String CarOwner { get; set; }

		/// <summary>
		/// 车辆数
		/// </summary>
		[Display(Name = "车辆数")]
        public int CarSum { get; set; }

		/// <summary>
		/// 创建者
		/// </summary>
		[Display(Name = "创建者")]
		public String Creator { get; set; }

		/// <summary>
		/// 批量id
		/// </summary>
		[Display(Name = "批量id")]
		public String BatchPlaceAnOrderId { get; set; }

		/// <summary>
		/// 创建时间
		/// </summary>
		[Display(Name = "创建时间")]
		public DateTime CreateDateTime { get; set; }

		/// <summary>
		/// 打印人
		/// </summary>
		[Display(Name = "打印人")]
		public String Printed { get; set; }

        /// <summary>
		/// 打印人扩展
		/// </summary>
		[Display(Name = "打印人扩展")]
        public String PrintedExt { get; set; }

        /// <summary>
        /// 打印时间
        /// </summary>
        [Display(Name = "打印时间")]
		public DateTime? PrintedTime { get; set; }

        /// <summary>
		/// 所属人
		/// </summary>
		[Display(Name = "所属人")]
        public String BelongingBusiness { get; set; }

        /// <summary>
        /// 所属人扩展
        /// </summary>
        [Display(Name = "所属人扩展")]
        public String BelongingBusinessExt { get; set; }

        /// <summary>
        /// 所属人id
        /// </summary>
        [Display(Name = "所属人id")]
        public String BelongingBusinessId { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Display(Name = "联系人")]
        public string Contacts { get; set; }

        /// <summary>
        /// 联系手机
        /// </summary>
        [Display(Name = "联系手机")]
        public string ContactPhone { get; set; }

        /// <summary>
        /// 证明编号
        /// </summary>
        [Display(Name = "证明编号")]
        public string ProveNumber { get; set; }

        /// <summary>
        /// 最后的证明编号
        /// </summary>
        [Display(Name = "最后的证明编号")]
        public string FinalProveNumber { get; set; }

        /// <summary>
        /// 开证明数量
        /// </summary>
        [Display(Name = "开证明数量")]
        public int ProveNum { get; set; }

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
        /// 车牌号扩展
        /// </summary>
        [Display(Name = "车牌号扩展")]
        public string CarNumExt { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 车牌拼接车载号
        /// </summary>
        [Display(Name = "车牌拼接车载号")]
        public string CarNumAndTerminalID { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        [Display(Name = "车辆类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 车辆类型扩展
        /// </summary>
        [Display(Name = "车辆类型扩展")]
        public string CarTypeExt { get; set; }

        /// <summary>
        /// 车辆品牌
        /// </summary>
        [Display(Name = "车辆品牌")]
        public string CarBrand { get; set; }

        /// <summary>
        /// 车辆型号
        /// </summary>
        [Display(Name = "车辆型号")]
        public string CarModel { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        [Display(Name = "车架号")]
        public string FrameNumber { get; set; }

        /// <summary>
        /// 准牵引总质量
        /// </summary>
        [Display(Name = "准牵引总质量")]
        public string QuasiTractionTotalMass { get; set; }

        /// <summary>
        /// 核定载质量
        /// </summary>
        [Display(Name = "核定载质量")]
        public string ApprovedLoadCapacity { get; set; }

        /// <summary>
        /// 核定载客数
        /// </summary>
        [Display(Name = "核定载客数")]
        public string ApprovedPassengerCapacity { get; set; }

        /// <summary>
        /// 车载终端型号
        /// </summary>
        [Display(Name = "车载终端型号")]
        public string VehicleTerminalModel { get; set; }

        /// <summary>
        /// 车载终端型号扩展
        /// </summary>
        [Display(Name = "车载终端型号扩展")]
        public string VehicleTerminalModelExt { get; set; }

        /// <summary>
        /// 入网类型（初次入网、转网接入）
        /// </summary>
        [Description("入网类型（初次入网、转网接入）")]
        public string NetworkAccessType { get; set; }

        /// <summary>
        /// 是否符合苏标要求
        /// </summary>
        [Description("是否符合苏标要求")]
        public string ComplyWithSuBiao { get; set; }

        /// <summary>
        /// 生产厂家
        /// </summary>
        [Display(Name = "生产厂家")]
        public string ProduceFactory { get; set; }

        /// <summary>
        /// 交通运输部公告批次   
        /// </summary>
        [Display(Name = "交通运输部公告批次")]
        public string AnnouncementBatch { get; set; }

        /// <summary>
        /// 卫星定位模块型号   
        /// </summary>
        [Display(Name = "卫星定位模块型号")]
        public string GpsDeviceType { get; set; }

        /// <summary>
        /// 安装方式（前装后装）
        /// </summary>
        [Description("安装方式（前装后装）")]
        public string InstallMethod { get; set; }

        /// <summary>
        /// 摄像头安装位置   
        /// </summary>
        [Display(Name = "摄像头安装位置")]
        public string InstallPosition { get; set; }

        /// <summary>
        /// 安装测试   
        /// </summary>
        [Display(Name = "安装测试")]
        public string InstallTest { get; set; }

        /// <summary>
        /// Sim卡号
        /// </summary>
        [Display(Name = "Sim卡号")]
        public string SimCardNumber { get; set; }

        /// <summary>
        /// 入网时间
        /// </summary>
        [Display(Name = "入网时间")]
        public DateTime? NetworkAccessDate { get; set; }

        /// <summary>
        /// 经办人
        /// </summary>
        [Display(Name = "经办人")]
        public string HandledBy { get; set; }

        /// <summary>
        /// 经办人手机
        /// </summary>
        [Display(Name = "经办人手机")]
        public string HandledByPhone { get; set; }

        /// <summary>
        /// 监控装置型号
        /// </summary>
        [Display(Name = "监控装置型号")]
        public string MonitoringDeviceModel { get; set; }

        /// <summary>
        /// 监控装置型号扩展
        /// </summary>
        [Display(Name = "监控装置型号扩展")]
        public string MonitoringDeviceModelExt { get; set; }

        /// <summary>
        /// 生产厂家
        /// </summary>
        [Display(Name = "生产厂家")]
        public string Manufacturer { get; set; }

        /// <summary>
        /// 摄像头数量
        /// </summary>
        [Display(Name = "摄像头数量")]
        public int CameraNum { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 批量展示备注
        /// </summary>
        [Display(Name = "批量展示备注")]
        public string ShowRemarks { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Display(Name = "设备名称")]
        public string EquipmentName { get; set; }

        /// <summary>
        /// 卫星定位装置模式
        /// </summary>
        [Display(Name = "卫星定位装置模式")]
        public string GpsDeviceMode { get; set; }

        /// <summary>
        /// 批量查询分隔符
        /// </summary>
        [Display(Name = "批量查询分隔符")]
        public string Separator { get; set; }

        /// <summary>
        /// 批量查询内容
        /// </summary>
        [Display(Name = "批量查询内容")]
        public string Content { get; set; }

        /// <summary>
        /// 字段
        /// </summary>
        [Display(Name = "字段")]
        public string Field { get; set; }

        /// <summary>
        /// 证明类型（空白单，不完整信息单，完整信息单）
        /// </summary>
        [Display(Name = "证明类型")]
        public string ProveType { get; set; }

        /// <summary>
        /// 是否打印实体证明
        /// </summary>
        [Description("是否打印实体证明")]
        public string IsPrintedStr { get; set; }

        /// <summary>
        /// 车主联证明电子档地址
        /// </summary>
        [Description("车主联证明电子档地址")]
        public string CarOwnerAllyProveUrlAddress { get; set; }

        /// <summary>
        /// 管理部门联证明电子档地址
        /// </summary>
        [Description("管理部门联证明电子档地址")]
        public string CarrierManageAllyProveUrlAddress { get; set; }
    }
}
