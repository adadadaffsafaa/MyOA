using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AbnormalDaily
{
    /// <summary>
    /// 批量添加异常说明DTO
    /// </summary>
    [Display(Name = "批量添加异常说明DTO")]
    public class AbnormalRemarkBatchAddDto
    {
        /// <summary>
        /// 异常池ID列表
        /// </summary>
        [Display(Name = "异常池ID列表")]
        public List<string> AbnormalIds { get; set; }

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
        /// 是否需要业务介入说明（协调/技服批量补充后使用）
        /// </summary>
        [Display(Name = "是否需要业务介入说明")]
        public bool? NeedBusinessExplain { get; set; }
    }
}


