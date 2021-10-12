
using System.ComponentModel.DataAnnotations;
using JC.Core.Models.Enum;
using JC.Core.Infrastructure.Extentions;
using System;

namespace JC.Core.Models
{
    /// <summary>
    /// 客户分类模型
    /// </summary>
    public class CostomerTypeDto
    {
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// 客户类型名称
        /// </summary>
        [Display(Name = "客户类型名称")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 服务标准
        /// </summary>
        [Display(Name = "服务标准")]
        public string ServiceStandard { get; set; }

        /// <summary>
        /// 巡检天数
        /// </summary>
        [Display(Name = "巡检天数")]
        public int XJDay { get; set; }

        /// <summary>
        /// 维护天数
        /// </summary>
        [Display(Name = "维护天数")]
        public int MaintainDay { get; set; }


        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

    }
}
