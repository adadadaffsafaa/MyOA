using System.ComponentModel;

namespace JC.Core.Data.Entity.TechnicalServiceCommission
{
    /// <summary>
    /// 设备单价提成实体表
    /// </summary>
    public class EquipmentMonovalentCommissionEntity : BaseEntity
    {
        /// <summary>
        /// 设备名称
        /// </summary>
        [Description("设备名称")]
        public string EquipmentName { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [Description("设备类型")]
        public string EquipmentType { get; set; }

        /// <summary>
        /// 设备价格
        /// </summary>
        [Description("设备价格")]
        public decimal EquipmentMoney { get; set; }
    }
}
