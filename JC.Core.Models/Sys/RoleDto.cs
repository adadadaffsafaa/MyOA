using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    /// <summary>
    /// 角色
    /// </summary>
    public class RoleDto
    {
        /// <summary>
        /// Id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        [Display(Name = "角色名称"), MinLength(2,ErrorMessage = "角色名称最少位2位"), MaxLength(20,ErrorMessage = "角色名称最长为20位")]
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Display(Name = "角色描述"), MaxLength(50,ErrorMessage = "角色描述最多为50位")]
        public string Description { get; set; }
    }
}
