using JC.Core.Models.Workflow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Keycloak
{
    public interface IOaWorkflowAppService
    {
        Task StartNewInstallUnpaidWriteoffAsync(StartWriteoffDto dto, CancellationToken ct = default);
    }
}
