using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.XJData
{
    /// <summary>
    /// 车辆巡检设置异常时间
    /// </summary>
    [Description("车辆巡检异常间隔时间信息")]
    public class CarXJAbnormalTimeEntity : BaseEntity
    {
        /// <summary>
        /// 设置异常的时间
        /// </summary>
        [Description("设置异常的时间")]
        public string CarXJAbnormalTime { get; set; }

        /// <summary>
        /// 巡检时间
        /// </summary>
        [Description("巡检时间")]
        public DateTime? XJTime { get; set; }

        /// <summary>
        /// 油检时间
        /// </summary>
        [Description("油检时间")]
        public DateTime? YJTime { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        [Description("单位")]
        public string Company { get; set; }
    }
}
