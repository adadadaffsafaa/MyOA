using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.XJData
{
    /// <summary>
    /// 车辆巡检设置异常时间UpdateDto
    /// </summary>
    public class CarXJAbnormalTimeUpdateDto
    {
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// 设置异常的时间
        /// </summary>
        [Display(Name = "设置异常的时间")]
        public string CarXJAbnormalTime { get; set; }

        /// <summary>
        /// 巡检时间
        /// </summary>
        [Display(Name = "设置异常的时间")]
        public DateTime? XJTime { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        [Display(Name = "单位")]
        public string Company { get; set; }

        /// <summary>
        /// 换算后的时间
        /// </summary>
        [Display(Name = "换算后的时间")]
        public string HSTime { get; set; }
    }
}
