using System.ComponentModel.DataAnnotations;
using JC.Core.Models.Enum;
using JC.Core.Infrastructure.Extentions;
using System;
using Microsoft.AspNetCore.Mvc;

namespace JC.Core.Models
{
    /// <summary>
    /// 区域分配AddDto
    /// </summary>
    public class DistributionAreaAddDto
    {
        /// <summary>
        /// Id:Guid自动生成不重复的ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 行政区域名称
        /// </summary>
        [Display(Name = "行政区域名称"), Required(ErrorMessage = "行政区域名称不能为空"),MinLength(2,ErrorMessage ="名称必须为两个字以上")]
        [Remote("VerifyAreaName", "DistributionArea", ErrorMessage = "行政区域已经存在")]

        public string AreaName { get; set; }

        /// <summary>
        /// 所属巡检区域
        /// </summary>
        [Display(Name = "所属巡检区域"),Required(ErrorMessage = "所属巡检区域不能为空")]
        public string XJAreaName { get; set; }

        /// <summary>
        /// 所属技服区域
        /// </summary>
        [Display(Name = "所属技服区域"), Required(ErrorMessage = "所属技服区域不能为空")]
        public string JFAreaName { get; set; }
       
    }
}
