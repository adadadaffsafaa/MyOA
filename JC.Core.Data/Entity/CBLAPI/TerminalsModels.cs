using System;

namespace JC.Core.Data.Entity.CBLAPI
{
    public class TerminalsModels
	{
		/// <summary>
		/// 终端记录唯一编号
		/// </summary>
		public int TERMINALS_ID
		{
			get;
			set;
		}

		/// <summary>
		/// 车牌号
		/// </summary>
		public string DISPLAY_NAME
		{
			get;
			set;
		}

		/// <summary>
		/// 号牌颜色
		/// </summary>
		public string PLATE_COLOR
		{
			get;
			set;
		}

		/// <summary>
		/// 车辆颜色
		/// </summary>
		public string VEHICLE_COLOR
		{
			get;
			set;
		}

		/// <summary>
		/// 自编号码
		/// </summary>
		public string SELF_MADE_NUMBER
		{
			get;
			set;
		}

		/// <summary>
		/// SIMID或设备IMEI
		/// </summary>
		public string SIM_ID
		{
			get;
			set;
		}

		/// <summary>
		/// 设备编码
		/// </summary>
		public string DEVICE_ID
		{
			get;
			set;
		}

		/// <summary>
		/// 摄像头安装(个数）
		/// </summary>
		public string CAMERA_NUMBER
		{
			get;
			set;
		}

		/// <summary>
		/// 终端设备型号编码
		/// </summary>
		public string DEVICETYPE_ID
		{
			get;
			set;
		}

		public string DEVICETYPE_NAME
		{
			get;
			set;
		}

		/// <summary>
		/// 车辆类型编码
		/// </summary>
		public string DEVICEMODEL_ID
		{
			get;
			set;
		}

		public string DEVICEMODEL_NAME
		{
			get;
			set;
		}

		/// <summary>
		/// 车辆品牌
		/// </summary>
		public string VEHICLE_BRAND
		{
			get;
			set;
		}

		/// <summary>
		/// 终端限速值
		/// </summary>
		public int SPEED_LIMIT
		{
			get;
			set;
		}

		/// <summary>
		/// 所属车队编码
		/// </summary>
		public string MOTORCADE_ID
		{
			get;
			set;
		}

		public string MOTORCADE_NAME
		{
			get;
			set;
		}

		/// <summary>
		/// 通信卡号码
		/// </summary>
		public string MOBILE_ID
		{
			get;
			set;
		}

		/// <summary>
		/// 报警联系人名称
		/// </summary>
		public string ALARM_CONTACT_NAME
		{
			get;
			set;
		}

		/// <summary>
		/// 报警联系人电话
		/// </summary>
		public string ALARM_CONTACT_TEL
		{
			get;
			set;
		}

		/// <summary>
		/// 登录验证口令
		/// </summary>
		public string VERIFICATION_PW
		{
			get;
			set;
		}

		/// <summary>
		/// 终端运营状态
		/// </summary>
		public int SERVICE_STATE
		{
			get;
			set;
		}

		/// <summary>
		/// 终端锁状态
		/// </summary>
		public int LOCK_STATE
		{
			get;
			set;
		}

		/// <summary>
		/// 所属客户编码
		/// </summary>
		public string CUSTOMER_ID
		{
			get;
			set;
		}

		public string CUSTOMER_NAME
		{
			get;
			set;
		}

		/// <summary>
		/// 创建用户编码
		/// </summary>
		public string CREATE_USERID
		{
			get;
			set;
		}

		/// <summary>
		/// 创建时间
		/// </summary>
		public DateTime? CREATE_TIME
		{
			get;
			set;
		}

		/// <summary>
		/// 修改时间
		/// </summary>
		public DateTime? UPDATE_TIME
		{
			get;
			set;
		}

		/// <summary>
		/// 版本号
		/// </summary>
		public string TERMINALS_VERSION
		{
			get;
			set;
		}

		/// <summary>
		/// 安装日期
		/// </summary>
		public DateTime? INSTALL_DATE
		{
			get;
			set;
		}

		/// <summary>
		/// 服务期限
		/// </summary>
		public DateTime? DURATION_OF_SERVICE
		{
			get;
			set;
		}

		/// <summary>
		/// 核载人数
		/// </summary>
		public int MANNED
		{
			get;
			set;
		}

		/// <summary>
		/// 核载重量
		/// </summary>
		public int DEADWEIGHT
		{
			get;
			set;
		}

		/// <summary>
		/// 生产日期
		/// </summary>
		public DateTime? DATE_OF_PRODUCTION
		{
			get;
			set;
		}

		/// <summary>
		/// 购买日期
		/// </summary>
		public DateTime? DATE_OF_PURCHASE
		{
			get;
			set;
		}

		/// <summary>
		/// 年审日期
		/// </summary>
		public DateTime? MOT
		{
			get;
			set;
		}

		/// <summary>
		/// 发动机号
		/// </summary>
		public string ENGINE_No
		{
			get;
			set;
		}

		/// <summary>
		/// 终端图标
		/// </summary>
		public int VEHICLE_ICON
		{
			get;
			set;
		}

		/// <summary>
		/// 传感器扩展
		/// </summary>
		public int IO_EXTEND
		{
			get;
			set;
		}

		public int TEMP_COUNT
		{
			get;
			set;
		}

		public string TEMP_NAME
		{
			get;
			set;
		}

		public string REMARKS
		{
			get;
			set;
		}
	}
}
