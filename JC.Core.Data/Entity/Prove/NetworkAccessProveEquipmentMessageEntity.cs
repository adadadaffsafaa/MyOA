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
    }
}
