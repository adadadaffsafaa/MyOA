using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Filters.Prove
{
    /// <summary>
    /// 入网证明设备信息查询过滤类
    /// </summary>
    public class NetworkAccessProveEquipmentMessageFiters : BaseFilter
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
        /// 生产厂家
        /// </summary>
        public string Manufacturer { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        public string EquipmentModel { get; set; }

        /// <summary>
        /// 批次
        /// </summary>
        public string Batch { get; set; }

    }
}
