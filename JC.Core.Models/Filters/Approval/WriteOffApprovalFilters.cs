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
        /// 状态 NotFound = 0, Running = 1,Finished = 2,Suspended = 3,Canceled = 4
        /// </summary>
        public int Status { get; set; } = 0;

        /// <summary>
        /// 页数
        /// </summary>
        int page { get; set;  } = 1;

        /// <summary>
        /// 记录数
        /// </summary>
        int pageSize { get;set;  } = 20;
    }
}

