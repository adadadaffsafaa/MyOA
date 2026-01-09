using System;

namespace JC.Core.Models.Approval
{
    public class WriteOffApprovalCarOptionDto
    {
        public string Id { get; set; }
        public string CarNum { get; set; }
        public string CostomerUnit { get; set; }
        public string ProveNumber { get; set; }
        public string CarType { get; set; }
        public string InstallDateStr { get; set; }
        public string ServeValidStartDateStr { get; set; }
        public string ServeValidLastDateStr { get; set; }
        public decimal? ReceivableAmount { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public decimal? NotReceivedAmount { get; set; }
        public decimal? Money { get; set; }
        public decimal? NewMoney { get; set; }
    }
}

