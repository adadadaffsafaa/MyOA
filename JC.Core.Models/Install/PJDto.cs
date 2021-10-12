using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.Install
{
    /// <summary>
    /// 新装编辑-配件显示下拉框用词表
    /// </summary>
    public class PJDto
    {
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// 键
        /// </summary>
        [Display(Name = "键"), Required]
        public string Value { get; set; }

        /// <summary>
        /// 值
        /// </summary>
        [Display(Name = "值"), Required]
        public string Count { get; set; }

    }
}
