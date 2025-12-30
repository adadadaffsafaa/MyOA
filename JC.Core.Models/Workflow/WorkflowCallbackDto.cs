using JC.Core.Models.Approval;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Workflow
{
    public class WorkflowCallbackDto
    {
        /// <summary>
        /// 回调事件ID（网关生成，建议 GUID 字符串）
        /// OA 用它做幂等/定位处理（即使你暂时不落库，也要先把链路打通）
        /// </summary>
        public string EventId { get; set; } = default!;

        public string AppCode { get; set; } = default!;     // "OA"
        public string BizType { get; set; } = default!;     // "new_install_unpaid_writeoff" / "CONTRACT" 等
        public string BizId { get; set; } = default!;       // ctx.BizId
        public string? BusinessKey { get; set; }

        public string ProcessInstanceId { get; set; } = default!;
        public string? TaskId { get; set; }
        public string? TaskName { get; set; }

        public string Outcome { get; set; } = default!;     // APPROVE/REJECT/...
        public bool ProcessEnded { get; set; }              // true/false
        public string Status { get; set; } = default!;      // APPROVED/REJECTED/IN_PROGRESS/CANCELED
        public string UserId { get; set; } //审批人id

        public DateTimeOffset OccurredAt { get; set; }      // 回调发生时间（网关填 UTC）

        public List<VariableItem>? Variables { get; set; }
    }
}
