using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Approval
{
    public class ApprovalContentDto
    {
        public string Summary { get; set; } = string.Empty;
        public List<ApprovalSectionDto> Sections { get; set; } = new();
    }
}
