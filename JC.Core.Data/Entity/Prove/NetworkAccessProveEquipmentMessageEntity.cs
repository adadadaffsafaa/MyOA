using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Prove
{
    /// <summary>
    /// 入账证明设备信息
    /// </summary>
    public class NetworkAccessProveEquipmentMessageEntity : BaseEntity
    {
        /// <summary>
        /// 设备名称
        /// </summary>
        [Description("设备名称")]
        public string EquipmentName { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [Description("设备型号")]
        public string EquipmentModel { get; set; }

        /// <summary>
        /// 生产厂家
        /// </summary>
        [Description("生产厂家")]
        public string Manufacturer { get; set; }

        /// <summary>
        /// 批次
        /// </summary>
        [Description("批次")]
        public string Batch { get; set; }

        /// <summary>
        /// 卫星定位模块型号
        /// </summary>
        [Description("卫星定位模块型号")]
        public string GpsDeviceType { get; set; }

        /// <summary>
        /// 卫星定位装置模式
        /// </summary>
        [Description("卫星定位装置模式")]
        public string GpsDeviceMode { get; set; }
    }
}
