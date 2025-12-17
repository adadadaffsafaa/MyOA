using JC.Core.Infrastructure.Utilities;
using JC.Core.Models.Workflow;
using JC.Core.Services.AppServices.Keycloak;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.WorkFlow
{
    public class WorkflowController: Controller
    {
        private readonly IOaWorkflowAppService _workflowApp;

        public WorkflowController(IOaWorkflowAppService workflowApp)
        {
            _workflowApp = workflowApp;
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
    }
}
