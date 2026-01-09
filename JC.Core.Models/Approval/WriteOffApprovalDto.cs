using System;
using System.Collections.Generic;

namespace JC.Core.Models.Approval
{
    public class WriteOffApprovalDto
    {
        public string Id { get; set; }
        public string BizNo { get; set; }
        public string Summary { get; set; }
        public string ApproveComment { get; set; }
        public string Reason { get; set; }
        public decimal Amount { get; set; }
        public string CorrelationIds { get; set; }
        public string ApplicantId { get; set; }
        public string ApplicantName { get; set; }
        public string Status { get; set; }
        public string ProcessInstanceId { get; set; }
        public string CurrentStepName { get; set; }
        public string CurrentAssignees { get; set; }
        public List<string> CorrelationIdList { get; set; }
        public string CorrelationIdListStr { get; set; }
        public string ApprovalContent { get; set; }
        public bool CanCancel { get; set; }
        public DateTime CreateDateTime { get; set; }

        public WorkflowVariablesDto Variables { get; set; }
    }
}

