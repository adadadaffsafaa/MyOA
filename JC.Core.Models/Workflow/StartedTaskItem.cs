using JC.Core.Models.Approval;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Workflow
{
    public class StartedTaskItem
    {
        public string ProcessInstanceId { get; set; } = default!;
        public string BusinessKey { get; set; } = default!;
        public string ProcessDefinitionName { get; set; } = default!;
        public DateTimeOffset StartTime { get; set; }
        public DateTimeOffset? EndTime { get; set; }

        public int Status { get; set; }

        public string? CurrentStepCode { get; set; }
        public string? CurrentStepName { get; set; }

        public string? CurrentAssignees { get; set; }
        public bool CanCancel { get; set; }

        public WorkflowVariablesDto Variables { get; set; }
    }
}
