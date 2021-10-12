using System.ComponentModel.DataAnnotations;
using JC.Core.Models.Enum;
using JC.Core.Infrastructure.Extentions;
using System;

namespace JC.Core.Models
{
    /// <summary>
    /// 区域分配模型
    /// </summary>
    public class DistributionAreaDto
    {
        /// <summary>
        /// ID
        /// </summary>
       [Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// 行政区域名称
        /// </summary>
        [Display(Name = "行政区域名称"), Required(ErrorMessage = "行政区域名称不能为空"), MinLength(2, ErrorMessage = "名称必须为两个字以上")]
        public string AreaName { get; set; }


        /// <summary>
        /// 所属巡检区域
        /// </summary>
        [Display(Name = "所属巡检区域"), Required(ErrorMessage = "所属巡检区域不能为空")]
        public string XJAreaName { get; set; }

        /// <summary>
        /// 所属技服区域
        /// </summary>
        [Display(Name = "所属技服区域"), Required(ErrorMessage = "所属技服区域不能为空")]
        public string JFAreaName { get; set; }
        
    }
}
