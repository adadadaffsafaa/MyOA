using System;

namespace JC.Core.Models.Approval
{
    public class WriteOffApprovalDto
    {
        public string Id { get; set; }
        public string BizNo { get; set; }
        public string Summary { get; set; }
        public string Reason { get; set; }
        public decimal Amount { get; set; }
        public string CorrelationIds { get; set; }
        public string ApplicantId { get; set; }
        public string ApplicantName { get; set; }
        public string Status { get; set; }
        public string ProcessInstanceId { get; set; }
        public DateTime CreateDateTime { get; set; }
    }
}

