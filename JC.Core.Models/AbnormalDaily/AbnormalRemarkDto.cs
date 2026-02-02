using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AbnormalDaily
{
    /// <summary>
    /// 异常说明DTO
    /// </summary>
    [Display(Name = "异常说明DTO")]
    public class AbnormalRemarkDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public string Id { get; set; }

        /// <summary>
        /// 异常池ID
        /// </summary>
        [Display(Name = "异常池ID")]
        public string AbnormalId { get; set; }

        /// <summary>
        /// 角色类型
        /// </summary>
        [Display(Name = "角色类型")]
        public string RoleType { get; set; }

        /// <summary>
        /// 说明内容
        /// </summary>
        [Display(Name = "说明内容")]
        public string Content { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        [Display(Name = "用户")]
        public string CreatedBy { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }
    }
}


