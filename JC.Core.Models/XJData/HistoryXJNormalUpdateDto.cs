using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.XJData
{
    /// <summary>
    /// 历史正常巡检记录AUpdateDto
    /// </summary>
    public class HistoryXJNormalUpdateDto
    {

        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public Guid Id { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Display(Name = "客户级别")]
        public string CostomerLevel { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        [Display(Name = "车队名称")]
        public string MotorCadeInfoName { get; set; }

        /// <summary>
        /// 账号名称
        /// </summary>
        [Display(Name = "账号名称")]
        public string Account { get; set; }

        /// <summary>
        /// 车辆总数
        /// </summary>
        [Display(Name = "车辆总数")]
        public string CarsCount { get; set; }

        /// <summary>
        /// 巡检情况
        /// </summary>
        [Display(Name = "巡检情况")]
        public string XJSituation { get; set; }

        /// <summary>
        /// 巡检区域
        /// </summary>
        [Display(Name = "巡检区域")]
        public string XJAreaName { get; set; }

        /// <summary>
        /// 巡检时间
        /// </summary>
        [Display(Name = "巡检时间")]
        public DateTime XJDateTime { get; set; }

        /// <summary>
        /// 巡检人
        /// </summary>
        [Display(Name = "巡检人")]
        public string XJPerson { get; set; }

    }
}
