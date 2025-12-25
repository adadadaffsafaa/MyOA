using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Prove;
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
        StatusDto Fail(string message) => new StatusDto { Success = false, Message = message };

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

        public async Task<StatusDto> VerifyInstallAccountsDataAsync(string id, string value, string[] businessIdArray)
        {
            if (id.IsBlank() && value.IsBlank())
                return Fail("请选择或者输入车牌号");

            var query = _context.InstallAccount.Where(x => !x.IsDeleted);

            if (id.IsNotBlank())
            {
                query = query.Where(x => x.Id == id);
            }
            if (value.IsNotBlank())
            {
                query = query.Where(x => x.CarNum == value);
            }

            var account = await query.FirstOrDefaultAsync();

            if (account == null)
                return Fail("没找到该车辆");

            if (!businessIdArray.Contains(account.BelongingBusinessId))
                return Fail("该车辆挂账所属人不在你的权限范围内，不能下单");

            if (string.Equals(account.PaymentState, "已回款", StringComparison.OrdinalIgnoreCase))
                return Fail("该车辆已回款，不能下单");

            if (account.NotReceivedAmount <= 0)
                return Fail("该车辆挂账未回金额不大于零，不能下单");


            return new StatusDto { Success = true };
        }

        public async Task<List<WriteOffApprovalCarOptionDto>> GetAvailableGpsRenewalProveAsync(string keyword, string[] businessIdArray)
        {
            var query = _context.GpsRenewalProve
                .Where(x => !x.IsDeleted && businessIdArray.Contains(x.BelongingBusinessId) && !x.IsInvalidated && x.PaymentState != "已回款");

            if (keyword.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(keyword) || x.ProveNumber.Contains(keyword));
            }

            return await query.OrderByDescending(x => x.CreateDateTime)
                .Take(20)
                .Select(x => new WriteOffApprovalCarOptionDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    ProveNumber = x.ProveNumber,
                    ServeValidStartDateStr = x.ServeValidStartDate.Value.ToString("yyyy-MM-dd"),
                    ServeValidLastDateStr = x.ServeValidLastDate.Value.ToString("yyyy-MM-dd"),
                    Money = x.Money
                }).ToListAsync();
        }

        public async Task<StatusDto> VerifyGpsRenewalProveDataAsync(string id, string value, string[] businessIdArray)
        {
            if (id.IsBlank() && value.IsBlank())
                return Fail("请选择或者输入证明编号");

            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted);
            if (id.IsNotBlank())
            {
                query = query.Where(x => x.Id == id);
            }
            if (value.IsNotBlank())
            {
                query = query.Where(x => x.ProveNumber == value);
            }

            var prove = await query.FirstOrDefaultAsync();

            if (prove == null)
                return Fail("没找到该证明");

            if (!businessIdArray.Contains(prove.BelongingBusinessId))
                return Fail("该证明所属人不在你的权限范围内，不能下单");

            if (prove.IsInvalidated)
                return Fail("该证明已作废，不能下单");

            if (string.Equals(prove.PaymentState, "已回款", StringComparison.OrdinalIgnoreCase))
                return Fail("该证明已回款，不能下单");

            return new StatusDto { Success = true };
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
                Status = GetStatusString(item.Status, item.Variables.ApproveAction),
                CurrentStepName = item.CurrentStepName,
                CurrentAssignees = item.CurrentAssignees,
                CanCancel = item.CanCancel,
                Reason = item.Variables.Reason,
                Summary = item.Variables.Summary,
                SummaryExt = item.Variables.Summary.Length > 10 ? item.Variables.Summary[..10] + "..." : item.Variables.Summary,
                ApproveComment = item.Variables.ApproveComment,
                CorrelationIdListStr = item.Variables.CorrelationIdList,
            }).ToList();

            return new PagedResult<WriteOffApprovalDto>
            {
                rows = dtos,
                records = started.Count,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        public async Task<StatusDto> SubmitInstallWriteOffAsync(WriteOffApprovalAddDto dto, string[] businessIdArray)
        {
            if (dto?.SelectIds == null || !dto.SelectIds.Any())
            {
                return new StatusDto { Success = false, Message = "请先选择车牌" };
            }

            if (!_currentUser.IsAuthenticated)
            {
                return new StatusDto { Success = false, Message = "用户未认证" };
            }

            var installAccounts = await _context.InstallAccount
                .Where(x => !x.IsDeleted && businessIdArray.Contains(x.BelongingBusinessId) && dto.SelectIds.Contains(x.Id) && x.NotReceivedAmount > 0 && x.PaymentState != "已回款")
                .ToListAsync();

            if (!installAccounts.Any())
            {
                return new StatusDto { Success = false, Message = "未找到符合条件的挂账记录" };
            }

            var summary = BuildInstallWriteOffSummary(installAccounts);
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

        public async Task<StatusDto> SubmitGpsRenewalProveWriteOffAsync(WriteOffApprovalAddDto dto, string[] businessIdArray)
        {
            if (dto?.SelectIds == null || !dto.SelectIds.Any())
            {
                return new StatusDto { Success = false, Message = "请先选择证明" };
            }

            if (!_currentUser.IsAuthenticated)
            {
                return new StatusDto { Success = false, Message = "用户未认证" };
            }

            var gpsRenewalProves =await _context.GpsRenewalProve
               .Where(x => !x.IsDeleted && businessIdArray.Contains(x.BelongingBusinessId) && !x.IsInvalidated && x.PaymentState != "已回款")
               .ToListAsync();

            if (!gpsRenewalProves.Any())
            {
                return new StatusDto { Success = false, Message = "未找到符合条件的证明记录" };
            }

            var summary = BuildProveWriteOffSummary(gpsRenewalProves);
            var correlationIdList = gpsRenewalProves.Select(x => x.Id).ToList();
            var bizNo = OaBizNo.NewWriteoffBizNo("OAXZ", null);

            // 组装网关审批中心需要的变量
            var variables = new Dictionary<string, object>
            {
                ["bizNo"] = bizNo,
                ["summary"] = summary,
                ["backapi"] = "approval/workflow/renewalProveWrite",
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
                ProcessDefinitionKey = "renewal_prove_writeoff",
                AppCode = "jcoa",
                BizType = "RENEWAL_PROVE_WRITROFF",
                BusinessKey = $"OA:RENEWAL_PROVE_WRITROFF:{ Guid.NewGuid().ToString("N")}",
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

        private static string BuildInstallWriteOffSummary(IEnumerable<InstallAccountEntity> accounts)
        {
            var sb = new StringBuilder();

            foreach (var group in accounts.GroupBy(x => x.CostomerUnit ?? "未填写客户"))
            {
                // 将每个分组的名称添加到输出中
                sb.AppendLine($"{group.Key}：");

                // 格式化每个安装账户的详细信息
                foreach (var item in group)
                {
                    var installDate = item.InstallDate?.ToString("yyyy-MM-dd") ?? "";
                    var receivable = item.ReceivableAmount?.ToString("0.##") ?? "0";
                    var notReceived = item.NotReceivedAmount?.ToString("0.##") ?? "0";
                    var received = item.ReceivedAmount?.ToString("0.##") ?? "0";

                    // 按照要求的格式拼接每一行
                    sb.AppendLine($"{item.CarNum}-{item.CarType}-{installDate}-应收：{receivable}-未收{notReceived}-已收{received}");
                }

                sb.AppendLine(); // 分组间增加空行
            }

            return sb.ToString().Trim(); // 返回最终的总结，去除结尾多余的换行
        }

        private static string BuildProveWriteOffSummary(IEnumerable<GpsRenewalProveEntity> accounts)
        {
            var sb = new StringBuilder();

            foreach (var item in accounts)
            {
                var serveValidStartDate = item.ServeValidStartDate?.ToString("yyyy-MM-dd") ?? "";
                var serveValidLastDate = item.ServeValidLastDate?.ToString("yyyy-MM-dd") ?? "";
                var money = item.Money?.ToString("0.##") ?? "0";

                // 按照要求的格式拼接每一行
                sb.AppendLine($"{item.CarNum}-编号：{item.ProveNumber}-金额：{money}-服务时间：{serveValidStartDate}-{serveValidLastDate}");
            }

            return sb.ToString().Trim(); // 返回最终的总结，去除结尾多余的换行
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
        private static string GetStatusString(int status, string approveResult)
        {
            // 根据状态码映射基本状态
            string statusString = status switch
            {
                0 => "找不到",
                1 => "进行中",
                2 => // 审批完成时需要进一步校验 approveResult
                    approveResult switch
                    {
                        "APPROVE" => "同意",
                        "REJECT" => "拒绝",
                        _ => "完成（状态不明）"
                    },
                _ => "挂起审批流"
            };

            return statusString;
        }

        public Task<StatusDto> InstallWriteCallbackAsync(WorkflowCallbackDto dto)
        {
            throw new NotImplementedException();
        }

        public async Task<StatusDto> DeleteAsync(string processInstanceId)
        {
            StatusDto statusDto = new();
            if (!_currentUser.IsAuthenticated)
            {
                return new StatusDto { Success = false, Message = "用户未认证" };
            }

            try
            {
                var path = $"/api/workflow/center/processes/{processInstanceId}/cancel";

                // 由 GatewayApiClient 自动加 Authorization: Bearer {access_token}
                var response = await _gateway.PostAsJsonAsync(path, null, CancellationToken.None);

                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    _log.Error($"删除失败: {(int)response.StatusCode} {response.ReasonPhrase}\n{body}");
                    return new StatusDto
                    {
                        Success = false,
                        Message = $"删除失败：{response.StatusCode}"
                    };
                }

                return new StatusDto
                {
                    Success = true,
                    Message = "删除成功"
                };
            }
            catch (Exception ex)
            {
                _log.Error($"删除失败: {ex.Message}", ex);
                return new StatusDto
                {
                    Success = false,
                    Message = $"删除失败：{ex.Message}"
                };
            }
        }
    }
}


