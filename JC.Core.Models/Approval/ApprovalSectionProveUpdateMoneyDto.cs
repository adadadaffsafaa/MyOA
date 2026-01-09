using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Approval
{
    public class ApprovalSectionProveUpdateMoneyDto
    {
        public string SectionType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public List<ProveUpdateMoneyRowDto> Rows { get; set; } = new();
    }

    public class ProveUpdateMoneyRowDto
    {
        public string Id { get; set; }
        public string CarNum { get; set; }
        public string ServeValidStartDateStr { get; set; }
        public string ServeValidLastDateStr { get; set; }
        public string ProveNumber { get; set; }
        public decimal Money { get; set; }
        public string ServeValidDate { get; set; }
        public decimal NewMoney { get; set; }
    }
}
