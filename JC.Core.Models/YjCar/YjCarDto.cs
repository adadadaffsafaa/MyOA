using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.YjCar
{

    public class YjCarDto
	{
		/// <summary>
		/// 终端ID
		/// </summary>
		[Display(Name = "终端ID")]
		public String TerminalId { get; set; }

		/// <summary>
		/// SimId
		/// </summary>
		[Display(Name = "SimId")]
		public String SimId { get; set; }

		/// <summary>
		/// 车牌号
		/// </summary>
		[Display(Name = "车牌号")]
		public String CarNum { get; set; }

		/// <summary>
		/// 自编号
		/// </summary>
		[Display(Name = "自编号")]
		public String SelfMadeNumber { get; set; }

		/// <summary>
		/// 司机电话
		/// </summary>
		[Display(Name = "司机电话")]
		public String DrivePhoneNum { get; set; }

		/// <summary>
		/// 油箱长
		/// </summary>
		[Display(Name = "油箱长")]
		public Decimal TankLong { get; set; }

		/// <summary>
		/// 油箱宽
		/// </summary>
		[Display(Name = "油箱宽")]
		public Decimal TankWide { get; set; }

		/// <summary>
		/// 油箱高
		/// </summary>
		[Display(Name = "油箱高")]
		public Decimal TankHigh { get; set; }

		/// <summary>
		/// 是否有油针
		/// </summary>
		[Display(Name = "是否有油针")]
		public Boolean IsNeedle { get; set; }

		/// <summary>
		/// 油针高度
		/// </summary>
		[Display(Name = "油针高度")]
		public Decimal OilNeedleHigh { get; set; }

		/// <summary>
		/// 是否有油针
		/// </summary>
		[Display(Name = "是否有油针")]
		public string IsNeedlestring { get; set; }


		/// <summary>
		/// 是否是泵车
		/// </summary>
		[Display(Name = "是否是泵车")]
		public Boolean IsPumpCar { get; set; }

		/// <summary>
		/// 是否是泵车
		/// </summary>
		[Display(Name = "是否是泵车")]
		public string IsPumpCarstring { get; set; }

		/// <summary>
		/// 账号名称
		/// </summary>
		[Display(Name = "账号名称")]
		public String Account { get; set; }

		/// <summary>
		/// 车队名称
		/// </summary>
		[Display(Name = "车队名称")]
		public String MotorcadeName { get; set; }

		/// <summary>
		/// 车队电话
		/// </summary>
		[Display(Name = "车队电话")]
		public String MotorcadeTel { get; set; }

		/// <summary>
		/// 车队ID
		/// </summary>
		[Display(Name = "车队ID")]
		public String MotorcadeId { get; set; }

		/// <summary>
		/// 车百路车队id
		/// </summary>
		[Display(Name = "车百路车队id")]
		public String CBLMotorcadeId { get; set; }

		/// <summary>
		/// 油检车辆数
		/// </summary>
		[Display(Name = "油检车辆数")]
		public Int32 YjCarnumber { get; set; }

		/// <summary>
		/// 客户类型
		/// </summary>
		[Display(Name = "客户类型")]
		public String CustomerType { get; set; }

		/// <summary>
		/// 客户级别
		/// </summary>
		[Display(Name = "客户级别")]
		public String CustomerLevel { get; set; }

		/// <summary>
		/// 客户名称
		/// </summary>
		[Display(Name = "客户名称")]
		public String CustomerName { get; set; }

		/// <summary>
		/// 所属区域
		/// </summary>
		[Display(Name = "所属区域")]
		public String Region { get; set; }

		public String RegionId { get; set; }

		/// <summary>
		/// 车队联系人
		/// </summary>
		[Display(Name = "车队联系人")]
		public String MotorcadeContacts { get; set; }

		/// <summary>
		/// 老板电话
		/// </summary>
		[Display(Name = "老板电话")]
		public String BoosPhoneNum { get; set; }

		/// <summary>
		/// 业务负责人
		/// </summary>
		[Display(Name = "业务负责人")]
		public String Business { get; set; }

		/// <summary>
		/// 沟通天数
		/// </summary>
		[Display(Name = "沟通天数")]
		public Int32 CommunicateDays { get; set; }

		/// <summary>
		/// 维护天数
		/// </summary>
		[Display(Name = "维护天数")]
		public Int32 MaintainDays { get; set; }

		/// <summary>
		/// 备注
		/// </summary>
		[Display(Name = "备注")]
		public String Remarks { get; set; }

		/// <summary>
		/// 主键
		/// </summary>
		[Display(Name = "主键")]
		public String Id { get; set; }

		/// <summary>
		/// 创建日期
		/// </summary>
		[Display(Name = "创建日期")]
		public DateTime CreateDateTime { get; set; }

		/// <summary>
		/// 创建者
		/// </summary>
		[Display(Name = "创建者")]
		public String Creator { get; set; }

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
		/// 是否删除
		/// </summary>
		[Display(Name = "是否删除")]
		public Boolean IsDeleted { get; set; }


		/// <summary>
		/// 上升油量
		/// </summary>
		[Display(Name = "上升油量")]
		public decimal RiseOil { get; set; }

		/// <summary>
		/// 下降油量
		/// </summary>
		[Display(Name = "下降油量")]
		public decimal DeclineOil { get; set; }

		/// <summary>
		/// 上升时间
		/// </summary>
		[Display(Name = "上升时间")]
		public string RiseTime { get; set; }

		/// <summary>
		/// 下降时间
		/// </summary>
		[Display(Name = "下降时间")]
		public string DeclineTime { get; set; }

		/// <summary>
		/// 用户Id
		/// </summary>
		[Display(Name = "用户Id")]
		public string UserId { get; set; }

		/// <summary>
		/// 上次结束时间
		/// </summary>
		[Description("上次结束时间")]
		public DateTime Lasttime { get; set; }
	}
}