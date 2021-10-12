using JC.Core.Models.Filters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.Filters.XJData
{
    /// <summary>
    /// 账号下车队的异常车辆-条件过滤
    /// </summary>
    public class CarAbnormalFilters : BaseFilter
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string carNum { get; set; }



        /// <summary>
        /// 是否异常
        /// </summary>
        [Display(Name = "是否异常")]
        public string abnormalFLg { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Display(Name = "异常类型")]
        public string abnormalType { get; set; }

        /// <summary>
        /// 是否处理
        /// </summary>
        [Display(Name = "是否处理")]
        public string processFlg { get; set; }
    }
}
