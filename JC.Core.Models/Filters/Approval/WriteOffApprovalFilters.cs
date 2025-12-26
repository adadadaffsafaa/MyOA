using JC.Core.Models.Filters;

namespace JC.Core.Models.Approval
{
    public class WriteOffApprovalFilters : BaseFilter
    {
        /// <summary>
        /// 类型
        /// </summary>
        public string ProcessDefinitionKey { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string Status { get; set; }
    }
}

