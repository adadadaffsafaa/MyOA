using JC.Core.Infrastructure;
using JC.Core.Models.CarDataLibrary;
using JC.Core.Models.Workflow;
using JC.Core.Services.AppServices.Keycloak;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Workflow
{
    /// <summary>
    /// OA -> 网关 工作流强类型客户端
    /// 依赖 GatewayApiClient（自动带 Bearer + 自动刷新 token）
    /// </summary>
    /// <summary>
    /// OA -> 网关 工作流强类型客户端（对齐你网关真实接口）
    /// </summary>
    public class WorkflowGatewayClient
    {
        private readonly GatewayApiClient _api;
        private readonly GatewayOptions _opt;

        public WorkflowGatewayClient(GatewayApiClient api, IOptions<GatewayOptions> opt)
        {
            _api = api;
            _opt = opt.Value;
        }

        /// <summary>
        /// 发起 new_install_unpaid_writeoff 审批流
        /// 
        /// 网关接口：POST api/workflowprocesses/start
        /// 请求体：StartProcessRequest
        /// </summary>
        public Task<StartProcessResult?> StartNewInstallUnpaidWriteoffAsync(
            string appCode,
            StartWriteoffDto dto,
            CancellationToken ct = default)
        {
            // 你网关的流程 key
            const string processDefinitionKey = "new_install_unpaid_writeoff";

            // 你网关内部用于路由 handler 的 BizType（按你系统约定改）
            // 如果你最终用“一子系统一个回调器”，BizType 其实可以随便填；但仍建议规范化。
            const string bizType = "NEW_INSTALL_UNPAID_WRITEOFF";

            // 按你们约定的变量名写入
            var vars = new Dictionary<string, object?>
            {
                ["bizNo"] = dto.BizNo,
                ["summary"] = dto.Summary,
                ["reason"] = dto.Reason,
                ["backapi"] = dto.BackApi,
                ["correlationIdList"] = dto.CorrelationIdList
            };

            // 合并扩展变量（允许覆盖同名键；如不想覆盖可加判断）
            foreach (var kv in dto.ExtraVariables)
                vars[kv.Key] = kv.Value;

            var req = new StartProcessRequest
            {
                ProcessDefinitionKey = processDefinitionKey,
                AppCode = appCode,
                BizType = bizType,
                BusinessKey = dto.BizNo,
                Variables = vars!
            };

            return _api.PostAsJsonAsync<StartProcessResult>("api/workflowprocesses/start", req, ct);
        }

        /// <summary>
        /// 通用启动（如果你后续还有其它流程，直接走这个）
        /// </summary>
        public Task<StartProcessResult?> StartProcessAsync(
            StartProcessRequest req,
            CancellationToken ct = default)
        {
            return _api.PostAsJsonAsync<StartProcessResult>("api/workflowprocesses/start", req, ct);
        }

        /// <summary>
        /// 查询“我发起的流程”（started）
        /// GET /api/workflow/tasks/started?appCode=...&page=...&pageSize=...
        /// </summary>
        public Task<ApiPagedResult<StartedTaskItem>?> GetStartedTasksAsync(
            string? processDefinitionKey = null,
            int status = 0,
            int page = 1,
            int pageSize = 20,
            CancellationToken ct = default)
        {
            // 你的真实路径
            var path = $"{_opt.WorkflowPrefix.TrimEnd('/')}/tasks/started";

            return _api.GetFromJsonAsync<ApiPagedResult<StartedTaskItem>>(
                path,
                new Dictionary<string, string?>
                {
                    ["processDefinitionKey"] = processDefinitionKey,
                    ["status"] = status.ToString(),
                    ["page"] = page.ToString(),
                    ["pageSize"] = pageSize.ToString()
                },
                ct);
        }

        /// <summary>
        /// 根据审批流id查询详情（started）
        /// GET /api/workflow/tasks/started?appCode=...&page=...&pageSize=...
        /// </summary>
        public Task<ApiPagedResult<StartedTaskItem>> GetApprovalDataByIdAsync(
            string processInstanceId = null,
            CancellationToken ct = default)
        {
            // 你的真实路径
            var path = $"{_opt.WorkflowPrefix.TrimEnd('/')}/processes/query";

            return _api.GetFromJsonAsync<ApiPagedResult<StartedTaskItem>>(
                path,
                new Dictionary<string, string?>
                {
                    ["processInstanceId"] = processInstanceId
                },
                ct);
        }

        /// <summary>
        /// 根据车牌号查询钉盘中的文件（默认 bucket/page/pageSize/expires）
        /// </summary>
        public Task<DingpanFileResponse?> GetPlateFilesAsync(
            string plateKey,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(plateKey))
            {
                throw new ArgumentException("plateKey不能为空", nameof(plateKey));
            }

            var prefix = _opt.MinioPrefix?.Trim('/') ?? "api/minio";
            var path = $"{ _opt.MinioBaseUrl.TrimEnd('/')}/{prefix}/plates/{plateKey}/images";

            return _api.GetFromJsonAsync<DingpanFileResponse>(
                path,
                new Dictionary<string, string?>
                {
                    ["bucket"] = "jc-oa",
                    ["page"] = "1",
                    ["pageSize"] = "50",
                    ["expires"] = "600"
                },
                ct);
        }
    }


    /// <summary>统一启动流程请求（建议你网关侧也这么收）</summary>
    public class StartProcessRequest
    {
        public string ProcessDefinitionKey { get; set; } = default!;
        public string AppCode { get; set; } = default!;
        public string BizType { get; set; } = default!;
        public string BusinessKey { get; set; } = default!;
        public Dictionary<string, object>? Variables { get; set; }
    }

    /// <summary>启动流程返回（按你网关实际返回结构调整）</summary>
    public class StartProcessResult
    {
        public string ProcessInstanceId { get; set; } = default!;
        public string BusinessKey { get; set; } = default!;
        public string? Message { get; set; }
    }
}
