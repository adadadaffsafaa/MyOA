using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Approval
{
    public class WorkflowVariablesDto
    {
        public string ApproveComment { get; set; }
        public string ApproveResult { get; set; }
        public string BackApi { get; set; }
        public string BizAppCode { get; set; }
        public string BizId { get; set; }
        public string BizNo { get; set; }
        public string BizType { get; set; }
        public string CorrelationIdList { get; set; }
        public string DeptLeaderIds { get; set; }
        public string GmIds { get; set; }
        public string InitiatorId { get; set; }
        public string InitiatorName { get; set; }
        public string InitiatorSub { get; set; }
        public string LastApproverId { get; set; }
        public string OaLoginUserId { get; set; }
        public string OrgId { get; set; }
        public string OrgName { get; set; }
        public string Reason { get; set; }
        public string Summary { get; set; }
        public string Sections { get; set; }
        public string ApproveAction { get; set; }
        public DateTime? ApproveAt { get; set; }
        public string ApproveBy { get; set; }
        public string TaskDefinitionKey { get; set; }

        public string ApprovalContent { get; set; }
    }
}
