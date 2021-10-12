using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.XJData
{
    /// <summary>
    /// 巡检车辆的故障描述Entity
    /// </summary>
    [Description("巡检车辆的故障描述Entity")]
    public class FaultDescriptionEntity : BaseEntity
    {
        /// <summary>
        /// 故障描述
        /// </summary>
        [Description("故障描述")]
        public string FaultDescription { get; set; }
    }
}
