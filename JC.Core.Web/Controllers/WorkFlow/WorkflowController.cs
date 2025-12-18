using JC.Core.Infrastructure.Utilities;
using JC.Core.Models.Workflow;
using JC.Core.Services.AppServices.Keycloak;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.WorkFlow
{
    public class WorkflowController: Controller
    {
        private readonly IOaWorkflowAppService _workflowApp;
        private readonly ILogger<WorkflowController> _logger;

        public WorkflowController(IOaWorkflowAppService workflowApp, ILogger<WorkflowController> logger)
        {
            _workflowApp = workflowApp;
            _logger = logger;
        }

        [Authorize]
        [HttpPost("workflow/new_install_unpaid_writeoff/start")]
        public async Task<IActionResult> StartWriteoff([FromBody] StartWriteoffDto dto, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(dto.BizNo))
                dto.BizNo = OaBizNo.NewWriteoffBizNo("OAXZ", null);

            await _workflowApp.StartNewInstallUnpaidWriteoffAsync(dto, ct);
            return Ok(new { dto.BizNo });
        }

        [HttpPost("open/workflow/callback")]
        [Authorize(Policy = "GatewayCallback")]
        public IActionResult Callback([FromBody] WorkflowCallbackDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.EventId))
                return BadRequest("EventId is required.");

            // 先做示例：只打印日志 + 返回 200
            _logger.LogInformation("Callback received, EventId={EventId}, BizType={BizType}, BizId={BizId}, Status={Status}",
                dto.EventId, dto.BizType, dto.BizId, dto.Status);

            return Ok(new { ok = true, eventId = dto.EventId });
        }
    }
}
