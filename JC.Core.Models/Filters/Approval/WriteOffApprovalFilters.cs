using JC.Core.Models.Filters;

namespace JC.Core.Models.Approval
{
    public class WriteOffApprovalFilters : BaseFilter
    {
        /// <summary>
        /// 单号
        /// </summary>
        public string BizNo { get; set; }

        /// <summary>
        /// 申请人
        /// </summary>
        public string ApplicantName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string Status { get; set; }
    }
}

