using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Sys
{
    /// <summary>
    /// 维护单删除请求（带删除原因）
    /// </summary>
    public class MaintainDataDeleteRequest
    {
        /// <summary>
        /// 待删除的维护单ID集合
        /// </summary>
        [Required]
        public List<string> Ids { get; set; }

        /// <summary>
        /// 删除原因
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string DeleteReason { get; set; }
    }
}


