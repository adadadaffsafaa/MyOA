using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.BasicData
{
    public class TrackDto
    {
        /// <summary>
        /// 经度
        /// </summary>
        public string LONGITUDE { get; set; }


        /// <summary>
        /// 维度
        /// </summary>
        public string LATITUDE { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string DISPLAY_NAME { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string PLATE_COLOR { get; set; }

        /// <summary>
        /// 卫星速度
        /// </summary>
        public string SPEED_SATELLITE { get; set; }
        /// <summary>
        /// 传感器速度
        /// </summary>
        public string SPEED_SENSOR { get; set; }

        /// <summary>
        /// 电压
        /// </summary>
        public string VOLTAGE { get; set; }

        /// <summary>
        /// 里程
        /// </summary>
        public string MILEAGE { get; set; }

        /// <summary>
        /// 油量
        /// </summary>
        public string OIL { get; set; }

        /// <summary>
        /// 定位时间
        /// </summary>
        public string LOCATION_TIME { get; set; }

        /// <summary>
        /// ACC
        /// </summary>
        public string ACCState { get; set; }

        /// <summary>
        /// 定位
        /// </summary>
        public string GPSType { get; set; }

        /// <summary>
        /// 载重
        /// </summary>
        public string CZState { get; set; }

        /// <summary>
        /// 正反转
        /// </summary>
        public string ZFZState { get; set; }
    }
}
