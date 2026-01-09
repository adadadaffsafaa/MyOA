using JC.Core.Models.Workflow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace JC.Core.Models.Approval
{
    public class WorkflowTimelineItemDto
    {
        public string TaskId { get; set; }
        public string StepCode { get; set; }
        public string TaskName { get; set; }
        public string AssigneeId { get; set; }
        public string AssigneeName { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public WorkflowVariablesDto TransVariables { get; set; }
        [JsonPropertyName("variables")]
        public List<VariableItem>? Variables { get; set; }
    }
}


