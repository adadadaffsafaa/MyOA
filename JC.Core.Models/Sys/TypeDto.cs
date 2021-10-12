using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    /// <summary>
    /// 字典DTO
    /// </summary>
    public class TypeDto
    {
        /// <summary>
        /// 字典ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 字典Code
        /// </summary>
        [Display(Name = "字典Code")]
        [Required, MinLength(6), MaxLength(50)]
        public string TypeCode { get; set; }

        /// <summary>
        /// 字典名称
        /// </summary>
        [Display(Name = "字典名称")]
        [Required, MinLength(6), MaxLength(12)]
        public string TypeName { get; set; }

        /// <summary>
        /// 字典类型名称
        /// </summary>
        public string TypeGroupName { get; set; }
        /// <summary>
        /// 创建日期
        /// </summary>
        public DateTime CreateDateTime { get; set; }

        public string TypeGroupId { get; set; }

    }
}
