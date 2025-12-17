using System;

namespace JC.Core.Models.Approval
{
    public class WriteOffApprovalCarOptionDto
    {
        public string Id { get; set; }
        public string CarNum { get; set; }
        public string CostomerUnit { get; set; }
        public string CarType { get; set; }
        public string InstallDateStr { get; set; }
        public decimal? ReceivableAmount { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public decimal? NotReceivedAmount { get; set; }
    }
}

