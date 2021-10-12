using System;

namespace JC.Core.Infrastructure.CBLApiModels
{
    public class TerminalsInfoAPI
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
        /// 定位经度
        /// </summary>
        public double LONGITUDE
        {
            get;
            set;
        }

        /// <summary>
        /// 定位纬度
        /// </summary>
        public double LATITUDE
        {
            get;
            set;
        }

        /// <summary>
        /// 卫星速度
        /// </summary>
        public ushort SPEED_SATELLITE
        {
            get;
            set;
        }

        /// <summary>
        /// 速度传感器速度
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
        public uint IO_STATE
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

        /// <summary>
        /// ACC状态改变时间
        /// </summary>
        public DateTime ACC_CHANGE_TIME
        {
            get;
            set;
        }

        /// <summary>
        /// ACC开怠速标识
        /// </summary>
        public byte ACCON_STATIC_FLAG
        {
            get;
            set;
        }

        /// <summary>
        /// ACC开怠速开始时间
        /// </summary>
        public DateTime ACCON_STATIC_TIME
        {
            get;
            set;
        }

        /// <summary>
        /// 终端中文地位位置
        /// </summary>
        public string LOCATION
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
		/// 自编号码
		/// </summary>
		public string SELF_MADE_NUMBER
        {
            get;
            set;
        }

        /// <summary>
        /// SIMID或设备IMEI(终端编号)
        /// </summary>
        public string SIM_ID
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
        /// 所属车队编码
        /// </summary>
        public string MOTORCADE_ID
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
    }
}
