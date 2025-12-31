using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Approval
{
    public class ApprovalSectionDto
    {
        public string SectionType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public List<object> Rows { get; set; } = new();
    }
}
