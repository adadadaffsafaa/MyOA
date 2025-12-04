using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Prove
{
    /// <summary>
    /// 设备信息绑定
    /// </summary>
    public class EquipmentMessageBindEntity : BaseEntity
    {
        /// <summary>
        /// 设备名称
        /// </summary>
        [Description("设备名称")]
        public string EquipmentName { get; set; }

        /// <summary>
        /// 设备信息id
        /// </summary>
        [Description("设备信息id")]
        public string EquipmentMessageId { get; set; }
    }
}
