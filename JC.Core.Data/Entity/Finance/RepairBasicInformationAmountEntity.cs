using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Finance
{
    /// <summary>
    /// 修复基础资料金额
    /// </summary>
    public class RepairBasicInformationAmountEntity
    {

        /// <summary>
        /// Id
        /// </summary>
        [Description("id")]
        [MaxLength(20)]
        public string Id { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Description("设备名称")]
        [MaxLength(20)]
        public string EquipmentName { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Description("金额")]
        [MaxLength(20)]
        public decimal? Amount { get; set; }
    }
}
