using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Models.BasicData
{
    public class Terminals
    {
        public int TERMINALS_ID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string DISPLAY_NAME { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string DEVICE_ID { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string PLATE_COLOR { get; set; }

        public string SELF_MADE_NUMBER { get; set; }

        /// <summary>
        /// SIM-ID
        /// </summary>
        public string SIM_ID { get; set; }

        public string MOTORCADE_ID { get; set; }

        public string MOBILE_ID { get; set; }

        public string CUSTOMER_ID { get; set; }
    }
}
