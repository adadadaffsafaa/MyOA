using System;

namespace JC.Core.Data.Entity.CBLAPI
{
    public class LocationHistory
    {
		/// <summary>
		/// 行号
		/// </summary>
		public int rowId
		{
			get;
			set;
		}

		/// <summary>
		/// 定位时间
		/// </summary>
		public DateTime LOCATION_TIME
		{
			get;
			set;
		}

		/// <summary>
		/// 平台接收时间
		/// </summary>
		public DateTime RECEIVE_TIME
		{
			get;
			set;
		}

		/// <summary>
		/// 经度
		/// </summary>
		public double LONGITUDE
		{
			get;
			set;
		}

		/// <summary>
		/// 纬度
		/// </summary>
		public double LATITUDE
		{
			get;
			set;
		}

		/// <summary>
		/// 卫星速度 单位：1/10km/h
		/// </summary>
		public ushort SPEED_SATELLITE
		{
			get;
			set;
		}

		/// <summary>
		/// 速度传感器速度 单位：1/10km/h
		/// </summary>
		public ushort SPEED_SENSOR
		{
			get;
			set;
		}

		/// <summary>
		/// 方向
		/// </summary>
		public ushort DIRECTION
		{
			get;
			set;
		}

		/// <summary>
		/// 海拔高度
		/// </summary>
		public ushort ALTITUDE
		{
			get;
			set;
		}

		/// <summary>
		/// 终端运行状态
		/// </summary>
		public uint STATE
		{
			get;
			set;
		}

		/// <summary>
		/// 终端报警状态
		/// </summary>
		public uint ALARM
		{
			get;
			set;
		}

		/// <summary>
		/// 油量值
		/// </summary>
		public double OIL
		{
			get;
			set;
		}

		/// <summary>
		/// 终端输入电压
		/// </summary>
		public double VOLTAGE
		{
			get;
			set;
		}

		/// <summary>
		/// 终端运行总里程
		/// </summary>
		public int MILEAGE
		{
			get;
			set;
		}

		/// <summary>
		/// 温度值1
		/// </summary>
		public int THERMOMETER_1
		{
			get;
			set;
		}

		/// <summary>
		/// 温度值2
		/// </summary>
		public int THERMOMETER_2
		{
			get;
			set;
		}

		/// <summary>
		/// 扩展状态
		/// </summary>
		public int EXTEND_STATE
		{
			get;
			set;
		}

		/// <summary>
		/// IO状态
		/// </summary>
		public int IO_STATE
		{
			get;
			set;
		}

		/// <summary>
		/// 定位星数
		/// </summary>
		public ushort MOONS
		{
			get;
			set;
		}

		public ushort MSG_ID
		{
			get;
			set;
		}

		public string DRIVER_NAME
		{
			get;
			set;
		}
	}
}
