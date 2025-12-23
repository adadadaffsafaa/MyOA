using System;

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
        public WorkflowVariablesDto Variables { get; set; }
    }
}


