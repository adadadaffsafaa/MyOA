using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Approval;
using JC.Core.Models.Approval;
using JC.Core.Models.Enum;
using JC.Core.Models.Workflow;
using JC.Core.Services.AppServices.Keycloak;
using JC.Core.Services.AppServices.Workflow;
using log4net;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace JC.Core.Services.AppServices.Approval
{
    public class WriteOffApprovalService : IWriteOffApprovalService
    {
        private readonly MySQLContext _context;
        private readonly GatewayApiClient _gateway;
        private readonly ICurrentUser _currentUser;
        private readonly WorkflowGatewayClient _workflowClient;
        private readonly ILog _log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(WriteOffApprovalService));

        public WriteOffApprovalService(MySQLContext context, GatewayApiClient gateway, ICurrentUser currentUser, WorkflowGatewayClient workflowClient)
        {
            _context = context;
            _gateway = gateway;
            _currentUser = currentUser;
            _workflowClient = workflowClient;
        }

        public async Task<List<WriteOffApprovalCarOptionDto>> GetAvailableInstallAccountsAsync(string keyword, string[] businessIdArray)
        {
            var query = _context.InstallAccount
                .Where(x => !x.IsDeleted && businessIdArray.Contains(x.BelongingBusinessId) && x.NotReceivedAmount > 0 && x.PaymentState != "已回款");

            if (keyword.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(keyword));
            }

            return await query.OrderByDescending(x => x.CreateDateTime)
                .Take(20)
                .Select(x => new WriteOffApprovalCarOptionDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    CostomerUnit = x.CostomerUnit,
                    CarType = x.CarType,
                    InstallDateStr = x.InstallDate.Value.ToString("yyyy-MM-dd"),
                    ReceivableAmount = x.ReceivableAmount,
                    ReceivedAmount = x.ReceivedAmount,
                    NotReceivedAmount = x.NotReceivedAmount
                }).ToListAsync();
        }

        public async Task<PagedResult<WriteOffApprovalDto>> SearchAsync(WriteOffApprovalFilters filters, string userId)
        {
            if (filters == null)
            {
                return new PagedResult<WriteOffApprovalDto>(1, 0);
            }

            if (!_currentUser.IsAuthenticated)
            {
                return new PagedResult<WriteOffApprovalDto>(1, 0);
            }

            var started = await _workflowClient.GetStartedTasksAsync("jcoa", filters.BizType, filters.page, filters.rows, CancellationToken.None);

            if (started == null)
            {
                return new PagedResult<WriteOffApprovalDto>
                {
                    rows = new List<WriteOffApprovalDto>(),
                    records = 0,
                    page = filters.page,
                    pagesize = filters.rows
                };
            }

            // 将 StartedTaskItem 映射到 WriteOffApprovalDto
            var dtos = started.Select(item => new WriteOffApprovalDto
            {
                Id = item.ProcessInstanceId,
                BizNo = item.BusinessKey,
                ProcessInstanceId = item.ProcessInstanceId,
                CreateDateTime = item.StartTime.DateTime,
                Status = GetStatusString(item.Status),
                CurrentStepName = item.CurrentStepName,
                CurrentAssignees = item.CurrentAssignees,
                CanCancel = item.CanCancel
            }).ToList();

            return new PagedResult<WriteOffApprovalDto>
            {
                rows = dtos,
                records = started.Count,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        public async Task<StatusDto> StartAsync(WriteOffApprovalAddDto dto, string[] businessIdArray)
        {
            if (dto?.InstallAccountIds == null || !dto.InstallAccountIds.Any())
            {
                return new StatusDto { Success = false, Message = "请先选择车牌" };
            }

            if (!_currentUser.IsAuthenticated)
            {
                return new StatusDto { Success = false, Message = "用户未认证" };
            }

            var installAccounts = await _context.InstallAccount
                .Where(x => !x.IsDeleted && businessIdArray.Contains(x.BelongingBusinessId) && dto.InstallAccountIds.Contains(x.Id) && x.NotReceivedAmount > 0 && x.PaymentState != "已回款")
                .ToListAsync();

            if (!installAccounts.Any())
            {
                return new StatusDto { Success = false, Message = "未找到符合条件的挂账记录" };
            }

            var summary = BuildSummary(installAccounts);
            var correlationIdList = installAccounts.Select(x => x.Id).ToList();
            var bizNo = OaBizNo.NewWriteoffBizNo("OAXZ", null);

            // 组装网关审批中心需要的变量
            var variables = new Dictionary<string, object>
            {
                ["bizNo"] = bizNo,
                ["summary"] = summary,
                ["backapi"] = "approval/workflow/installWrite",
                ["reason"] = dto.Reason,
                ["correlationIdList"] = correlationIdList,

                // 强烈建议附带：网关用来识别/审计/权限
                ["initiatorSub"] = _currentUser.Sub,
                ["initiatorName"] = _currentUser.PreferredUserName,
                ["oaLoginUserId"] = _currentUser.LoginUserId,
                ["orgId"] = _currentUser.OrgId,
                ["orgName"] = _currentUser.OrgName
            };

            // 外层结构按网关实际 API 来
            var payload = new
            {
                ProcessDefinitionKey = "new_install_unpaid_writeoff",
                AppCode = "jcoa",
                BizType = "NEW_INSTALL_UNPAID_WRITROFF",
                BusinessKey = $"OA:NEW_INSTALL_UNPAID_WRITROFF:{ Guid.NewGuid().ToString("N")}",
                variables
            };

            try
            {
                // 由 GatewayApiClient 自动加 Authorization: Bearer {access_token}
                var response = await _gateway.PostAsJsonAsync("/api/workflow/processes/start", payload, CancellationToken.None);

                if (!response.IsSuccessStatusCode)

                {
                    var body = await response.Content.ReadAsStringAsync();
                    _log.Error($"发起销账审批失败: {(int)response.StatusCode} {response.ReasonPhrase}\n{body}");
                    return new StatusDto
                    {
                        Success = false,
                        Message = $"提交失败：{response.StatusCode}"
                    };
                }

                return new StatusDto
                {
                    Success = true,
                    Message = "提交成功",
                    Data = bizNo
                };
            }
            catch (Exception ex)
            {
                _log.Error($"发起销账审批失败: {ex.Message}", ex);
                return new StatusDto
                {
                    Success = false,
                    Message = $"发起审批失败：{ex.Message}"
                };
            }
        }

        private static string BuildSummary(IEnumerable<InstallAccountEntity> accounts)
        {
            var sb = new StringBuilder();
            foreach (var group in accounts.GroupBy(x => x.CostomerUnit ?? "未填写客户"))
            {
                var detail = string.Join("；", group.Select(item =>
                {
                    var installDate = item.InstallDate.HasValue ? item.InstallDate.Value.ToString("yyyy-MM-dd") : "";
                    var receivable = item.ReceivableAmount ?? 0;
                    var notReceived = item.NotReceivedAmount ?? 0;
                    var received = item.ReceivedAmount ?? 0;
                    return $"{item.CarNum}-{item.CarType}-{installDate}-应收：{receivable:0.##}-未收{notReceived:0.##}-已收{received:0.##}";
                }));

                sb.Append(group.Key).Append("：").Append(detail).AppendLine();
            }

            return sb.ToString();
        }

        /// <summary>
        /// 获取审批流时间线
        /// </summary>
        public async Task<List<WorkflowTimelineItemDto>> GetTimelineAsync(string processInstanceId)
        {
            if (string.IsNullOrWhiteSpace(processInstanceId))
            {
                return new List<WorkflowTimelineItemDto>();
            }

            if (!_currentUser.IsAuthenticated)
            {
                return new List<WorkflowTimelineItemDto>();
            }

            try
            {
                var path = $"/api/workflow/center/processes/{processInstanceId}/timeline";
                var timeline = await _gateway.GetFromJsonAsync<List<WorkflowTimelineItemDto>>(path, CancellationToken.None);

                return timeline ?? new List<WorkflowTimelineItemDto>();
            }
            catch (Exception ex)
            {
                _log.Error($"获取审批流时间线失败: {ex.Message}", ex);
                return new List<WorkflowTimelineItemDto>();
            }
        }

        /// <summary>
        /// 将工作流状态码转换为状态字符串
        /// </summary>
        private static string GetStatusString(int status)
        {
            // 根据实际的状态码定义进行映射
            // 这里提供一个基本映射，您可能需要根据实际的状态码定义进行调整
            return status switch
            {
                0 => "找不到",
                1 => "进行中",
                2 => "审批完成",
                _ => "挂起审批流"
            };
        }

        public Task<StatusDto> InstallWriteCallbackAsync(WorkflowCallbackDto dto)
        {
            throw new NotImplementedException();
        }
    }
}


