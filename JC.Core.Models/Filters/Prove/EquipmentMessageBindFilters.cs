using JC.Core.Models.Filters;

namespace JC.Core.Models.Filters.Prove
{
    /// <summary>
    /// 设备信息绑定查询过滤类
    /// </summary>
    public class EquipmentMessageBindFilters : BaseFilter
    {
        /// <summary>
        /// 主键id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        public string EquipmentName { get; set; }

        /// <summary>
        /// 设备信息id
        /// </summary>
        public string EquipmentMessageId { get; set; }
    }
}

