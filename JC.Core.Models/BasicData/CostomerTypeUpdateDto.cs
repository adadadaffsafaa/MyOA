using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.BasicData
{
    public class CostomerTypeUpdateDto
    {
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// 客户类型名称
        /// </summary>
        [Display(Name = "客户类型名称"), Required(ErrorMessage = "客户类型名称不能为空")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 服务标准
        /// </summary>
        [Display(Name = "服务标准"), Required(ErrorMessage = "服务标准不能为空")]
        public string ServiceStandard { get; set; }

        /// <summary>
        /// 巡检天数
        /// </summary>
        [Display(Name = "巡检天数"), Required(ErrorMessage = "巡检天数不能为空")]
        public int XJDay { get; set; }

        /// <summary>
        /// 维护天数
        /// </summary>
        [Display(Name = "维护天数"), Required(ErrorMessage = "维护天数不能为空")]
        public int MaintainDay { get; set; }


        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }
    }
}
