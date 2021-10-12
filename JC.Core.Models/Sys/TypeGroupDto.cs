using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    /// <summary>
    /// 用户DTO
    /// </summary>
    public class TypeGroupDto
    {
        /// <summary>
        /// 字典ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 字典Code
        /// </summary>         



        [Display(Name = "字典Code"), Required, MinLength(1), MaxLength(20)]
        public string TypeGroupCode { get; set; }

        /// <summary>
        /// 字典名称
        /// </summary>
        [Display(Name = "字典名称"), Required, MinLength(1), MaxLength(20)]
        public string TypeGroupName { get; set; }


        /// <summary>
        /// 创建日期
        /// </summary>
        public DateTime CreateDateTime { get; set; }

    }
}
