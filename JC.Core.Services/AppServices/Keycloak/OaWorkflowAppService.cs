using JC.Core.Infrastructure.Utilities;
using JC.Core.Models.Workflow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Keycloak
{
    public class OaWorkflowAppService: IOaWorkflowAppService
    {
        private readonly ICurrentUser _currentUser;
        private readonly GatewayApiClient _gateway;

        public OaWorkflowAppService(ICurrentUser currentUser, GatewayApiClient gateway)
        {
            _currentUser = currentUser;
            _gateway = gateway;
        }

        public async Task StartNewInstallUnpaidWriteoffAsync(StartWriteoffDto dto, CancellationToken ct = default)
        {
            if (!_currentUser.IsAuthenticated)
                throw new InvalidOperationException("Not authenticated.");

            // 保障 bizNo
            if (string.IsNullOrWhiteSpace(dto.BizNo))
                dto.BizNo = OaBizNo.NewWriteoffBizNo("OAXZ", null);

            // 组装网关审批中心需要的变量
            var variables = new Dictionary<string, object>
            {
                ["bizNo"] = dto.BizNo!,
                ["summary"] = dto.Summary,
                ["reason"] = dto.Reason,
                ["correlationIdList"] = dto.CorrelationIdList,

                // 强烈建议附带：网关用来识别/审计/权限
                ["initiatorSub"] = _currentUser.Sub,
                ["initiatorName"] = _currentUser.PreferredUserName,
                ["oaLoginUserId"] = _currentUser.LoginUserId,
                ["orgId"] = _currentUser.OrgId,
                ["orgName"] = _currentUser.OrgName
            };

            // 外层结构按你网关实际 API 来；这里给一个通用版本
            var payload = new
            {
                bizType = "new_install_unpaid_writeoff",
                variables
            };

            // 由 GatewayApiClient 自动加 Authorization: Bearer {access_token}
            var resp = await _gateway.PostAsJsonAsync("/api/workflow/processes/start", payload, ct);

            if (!resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync(ct);
                throw new Exception($"Gateway start workflow failed: {(int)resp.StatusCode} {resp.ReasonPhrase}\n{body}");
            }
        }
    }
}
