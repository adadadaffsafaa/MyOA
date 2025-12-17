using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Approval
{
    public class WriteOffApprovalAddDto
    {
        /// <summary>
        /// 选择的挂账Id集合
        /// </summary>
        [Required]
        public List<string> InstallAccountIds { get; set; }

        /// <summary>
        /// 销账原因
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; }
    }
}

