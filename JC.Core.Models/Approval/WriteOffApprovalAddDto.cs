using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Approval
{
    public class WriteOffApprovalAddDto
    {
        /// <summary>
        /// 选择的Id集合
        /// </summary>
        [Required]
        public List<string> SelectIds { get; set; }

        /// <summary>
        /// 审批意见
        /// </summary>
        [Required]
        public string ApproveComment { get; set; }

        /// <summary>
        /// 销账原因
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Required]
        public string Summary { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        [Required]
        public string Sections { get; set; }

        /// <summary>
        /// 传入的Id集合
        /// </summary>
        [Required]
        public List<string> CorrelationIdList { get; set; }

        /// <summary>
        /// 回调api
        /// </summary>
        [Required]
        public string BackApi { get; set; }

        public string ProcessDefinitionKey { get; set; }
        public string BizType { get; set; }
        public string BusinessKey { get; set; }

        public List<UpdateMoneyItemDto> Items { get; set; }
        public List<ProveUpdateMoneyRowDto> SeletctItems { get; set; }
    }

    public class UpdateMoneyItemDto
    {
        public string Id { get; set; }        // 对应前端 id
        public decimal NewMoney { get; set; } // 对应前端 newMoney
    }
}

