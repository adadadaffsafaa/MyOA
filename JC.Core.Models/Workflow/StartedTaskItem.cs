using JC.Core.Models.Approval;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace JC.Core.Models.Workflow
{
    public class StartedTaskItem
    {
        // ====== Flowable 原始字段（用于反序列化） ======

        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("processDefinitionId")]
        public string ProcessDefinitionId { get; set; } = string.Empty;

        [JsonPropertyName("processDefinitionKey")]
        public string? ProcessDefinitionKey { get; set; }

        [JsonPropertyName("processDefinitionName")]
        public string? ProcessDefinitionName { get; set; }

        [JsonPropertyName("businessKey")]
        public string? BusinessKey { get; set; }

        [JsonPropertyName("businessStatus")]
        public string? BusinessStatus { get; set; }

        [JsonPropertyName("startUserId")]
        public string? StartUserId { get; set; }

        [JsonPropertyName("startTime")]
        public DateTimeOffset? StartTime { get; set; }

        [JsonPropertyName("endTime")]
        public DateTimeOffset? EndTime { get; set; }

        [JsonPropertyName("durationInMillis")]
        public long? DurationInMillis { get; set; }

        [JsonPropertyName("deleteReason")]
        public string? DeleteReason { get; set; }

        [JsonPropertyName("tenantId")]
        public string? TenantId { get; set; }

        // ====== 业务补齐字段（由你在 GetStartedByUserPageAsync 写回） ======

        public ProcessRuntimeStatus Status { get; set; }

        /// <summary>当前环节编码（通常来自 runtime task 的 taskDefinitionKey）</summary>
        public string? CurrentStepCode { get; set; }

        /// <summary>当前环节名称（通常来自 runtime task 的 name）</summary>
        public string? CurrentStepName { get; set; }

        /// <summary>当前处理人（通常来自 runtime task 的 assignee，多任务并行用逗号拼接）</summary>
        public string? CurrentAssignees { get; set; }

        /// <summary>
        /// 仅用于“我发起”页显示按钮的粗判定，最终是否允许撤销以 CancelAsync 的严格逻辑为准
        /// </summary>
        public bool CanCancel { get; set; }

        [JsonPropertyName("variables")]
        public List<FlowableVariableItem>? Variables { get; set; }
    }

    /// <summary>
    /// Flowable 历史实例返回的 variables 子项
    /// </summary>
    public sealed class FlowableVariableItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("value")]
        public object? Value { get; set; }

        [JsonPropertyName("valueUrl")]
        public string? ValueUrl { get; set; }

        [JsonPropertyName("scope")]
        public string? Scope { get; set; }
    }

    public enum ProcessRuntimeStatus
    {
        NotFound = 0,
        Running = 1,
        Finished = 2,
        Suspended = 3,
        Canceled = 4
    }
}
