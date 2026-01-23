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
using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Interfaces.Approval;
using JC.Core.Models.Approval;
using JC.Core.Models.Enum;
using JC.Core.Models.Workflow;
using JC.Core.Services.AppServices.Api.DingTalk;
using JC.Core.Services.AppServices.Keycloak;
using JC.Core.Services.AppServices.Workflow;
using log4net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace JC.Core.Services.AppServices.Approval
{
    public class WriteOffApprovalService : IWriteOffApprovalService
    {
        private readonly MySQLContext _context;
        private readonly GatewayApiClient _gateway;
        private readonly ICurrentUser _currentUser;
        private readonly WorkflowGatewayClient _workflowClient;
        private readonly IDingTalkService _dingTalkService;
        private readonly DingTalkSetting _dingTalkSetting;
        private readonly ILog _log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(WriteOffApprovalService));
        StatusDto Fail(string message) => new StatusDto { Success = false, Message = message };

        public WriteOffApprovalService(MySQLContext context, GatewayApiClient gateway, ICurrentUser currentUser, WorkflowGatewayClient workflowClient, IDingTalkService dingTalkService, IOptionsSnapshot<DingTalkSetting> opt)
        {
            _context = context;
            _gateway = gateway;
            _currentUser = currentUser;
            _workflowClient = workflowClient;
            _dingTalkService = dingTalkService;
            _dingTalkSetting = opt.Value;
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

        public async Task<List<WriteOffApprovalCarOptionDto>> GetInstallAccountsByIdsAsync(List<string> ids)
        {
            var query = _context.InstallAccount
                .Where(x => !x.IsDeleted && ids.Contains(x.Id) && x.NotReceivedAmount > 0 && x.PaymentState != "已回款");

            return await query.OrderByDescending(x => x.CreateDateTime)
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

        public async Task<List<WriteOffApprovalCarOptionDto>> GetGpsRenewalProveByIdsAsync(List<string> ids)
        {
            var query = _context.GpsRenewalProve
                .Where(x => !x.IsDeleted && ids.Contains(x.Id) && !x.IsInvalidated && x.PaymentState != "已回款");

            return await query.OrderByDescending(x => x.CreateDateTime)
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

        public async Task<List<WriteOffApprovalCarOptionDto>> GetGpsRenewalProveByNumbersAsync(List<string> numbers)
        {
            var query = _context.GpsRenewalProve
                .Where(x => !x.IsDeleted && numbers.Contains(x.ProveNumber) && !x.IsInvalidated && x.PaymentState != "已回款");

            return await query.OrderByDescending(x => x.CreateDateTime)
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

            var result= await _workflowClient.GetStartedTasksAsync(filters.ProcessDefinitionKey,filters.Status, filters.page, filters.rows, CancellationToken.None);

            if (result.Total <= 0)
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
            var dtos = result.Data.Select(item =>
            {
                var summary = item.Variables.GetString("summary");
                var reason = item.Variables.GetString("reason");
                var approveComment = item.Variables.GetString("approveComment");
                var approvalContent = item.Variables.GetString("sections");
                var correlationIdList = item.Variables.GetString("correlationIdList");
                var approveResult = item.Variables.GetString("approveResult");

                return new WriteOffApprovalDto
                {
                    Id = item.Id,
                    BizNo = item.BusinessKey,
                    CreateDateTime = item.StartTime?.DateTime ?? DateTime.MinValue,

                    Status = GetStatusString(item.Status, approveResult),

                    CurrentStepName = item.CurrentStepName,
                    CurrentAssignees = item.CurrentAssignees,
                    CanCancel = item.CanCancel,

                    Reason = reason,
                    Summary = summary,

                    ApproveComment = approveComment,
                    CorrelationIdListStr = correlationIdList,
                    ApprovalContent = approvalContent
                };
            }).ToList();

            return new PagedResult<WriteOffApprovalDto>
            {
                rows = dtos,
                records = result.Total,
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

            var installAccounts = await _context.InstallAccount
                .Where(x => !x.IsDeleted && businessIdArray.Contains(x.BelongingBusinessId) && dto.SelectIds.Contains(x.Id) && x.NotReceivedAmount > 0 && x.PaymentState != "已回款")
                .ToListAsync();

            if (!installAccounts.Any())
            {
                return new StatusDto { Success = false, Message = "未找到符合条件的挂账记录" };
            }

            dto.Summary = $"本次申请共 {installAccounts.Count} 条记录，未收款金额合计 {installAccounts.Sum(x => x.NotReceivedAmount):0.##} 元";
            ApprovalSectionDto approvalContent = BuildInstallWriteOffSection(installAccounts);
            dto.Sections = JsonConvert.SerializeObject(approvalContent);
            dto.CorrelationIdList = installAccounts.Select(x => x.Id).ToList();
            dto.BackApi = "approval/workflow/installwrite";
            dto.ProcessDefinitionKey = "new_install_unpaid_writeoff";
            dto.BizType = "NEW_INSTALL_UNPAID_WRITEOFF";
            dto.BusinessKey = $"OA:NEW_INSTALL_UNPAID_WRITEOFF:{ Guid.NewGuid().ToString("N")}";
            return await SubmitWriteOffAsync(dto);
        }

        public async Task<StatusDto> SubmitGpsRenewalProveWriteOffAsync(WriteOffApprovalAddDto dto, string[] businessIdArray)
        {
            if (dto?.SelectIds == null || !dto.SelectIds.Any())
            {
                return new StatusDto { Success = false, Message = "请先选择证明" };
            }
        
            var gpsRenewalProves =await _context.GpsRenewalProve
               .Where(x => !x.IsDeleted && businessIdArray.Contains(x.BelongingBusinessId) && dto.SelectIds.Contains(x.Id) && !x.IsInvalidated && x.PaymentState != "已回款")
               .ToListAsync();

            if (!gpsRenewalProves.Any())
            {
                return new StatusDto { Success = false, Message = "未找到符合条件的证明记录" };
            }

            dto.Summary = $"本次申请共 {gpsRenewalProves.Count} 条记录，金额合计 {gpsRenewalProves.Sum(x => x.Money):0.##} 元";
            ApprovalSectionDto approvalContent = BuildProveWriteOffSection(gpsRenewalProves);
            dto.Sections = JsonConvert.SerializeObject(approvalContent);
            dto.CorrelationIdList = gpsRenewalProves.Select(x => x.Id).ToList();
            dto.BackApi = "approval/workflow/renewalprovewrite";
            dto.ProcessDefinitionKey = "renewal_prove_writeoff";
            dto.BizType = "RENEWAL_PROVE_WRITEOFF";
            dto.BusinessKey = $"OA:RENEWAL_PROVE_WRITEOFF:{ Guid.NewGuid().ToString("N")}";
            return await SubmitWriteOffAsync(dto);
        }

        public async Task<StatusDto> SubmitGpsRenewalProveUpdateMoneyAsync(WriteOffApprovalAddDto dto, string[] businessIdArray)
        {
            if (dto?.Items == null || !dto.Items.Any())
            {
                return new StatusDto { Success = false, Message = "请先选择证明" };
            }

            var selectIds = dto.Items.Select(x => x.Id).ToArray();

            var gpsRenewalProves = await _context.GpsRenewalProve
               .Where(x => !x.IsDeleted && businessIdArray.Contains(x.BelongingBusinessId) && selectIds.Contains(x.Id) && !x.IsInvalidated && x.PaymentState != "已回款")
               .ToListAsync();

            if (!gpsRenewalProves.Any())
            {
                return new StatusDto { Success = false, Message = "未找到符合条件的证明记录" };
            }

            dto.Summary = $"本次申请共 {gpsRenewalProves.Count} 条记录，金额合计 {gpsRenewalProves.Sum(x => x.Money):0.##} 元";
            ApprovalSectionProveUpdateMoneyDto approvalContent = BuildProveUpdateMoneySection(gpsRenewalProves, dto.Items);
            dto.Sections = JsonConvert.SerializeObject(approvalContent);
            dto.CorrelationIdList = gpsRenewalProves.Select(x => x.Id).ToList();
            dto.BackApi = "approval/workflow/renewalproveupdatemoney";
            dto.ProcessDefinitionKey = "renewal_prove_update_money";
            dto.BizType = "RENEWAL_PROVE_UPDATE_MONEY";
            dto.BusinessKey = $"OA:RENEWAL_PROVE_UPDATE_MONEY:{ Guid.NewGuid().ToString("N")}";
            return await SubmitWriteOffAsync(dto);
        }

        public async Task<StatusDto> SubmitWriteOffAsync(WriteOffApprovalAddDto dto )
        {
            if (!_currentUser.IsAuthenticated)
            {
                return new StatusDto { Success = false, Message = "用户未认证" };
            }

            var bizNo = OaBizNo.NewWriteoffBizNo("OAXZ", null);

            // 组装网关审批中心需要的变量
            var variables = new Dictionary<string, object>
            {
                ["bizNo"] = bizNo,
                ["summary"] = dto.Summary,
                ["sections"] = dto.Sections,
                ["backapi"] = dto.BackApi,
                ["reason"] = dto.Reason,
                ["correlationIdList"] = dto.CorrelationIdList,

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
                ProcessDefinitionKey = dto.ProcessDefinitionKey,
                AppCode = "jcoa",
                BizType = dto.BizType,
                BusinessKey = dto.BusinessKey,
                variables
            };

            try
            {
                // 由 GatewayApiClient 自动加 Authorization: Bearer {access_token}
                var response = await _gateway.PostAsJsonAsync("/api/workflow/processes/start", payload, CancellationToken.None);

                if (!response.IsSuccessStatusCode)

                {
                    var body = await response.Content.ReadAsStringAsync();
                    _log.Error($"发起审批失败: {(int)response.StatusCode} {response.ReasonPhrase}\n{body}");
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
                _log.Error($"发起审批失败: {ex.Message}", ex);
                return new StatusDto
                {
                    Success = false,
                    Message = $"发起审批失败：{ex.Message}"
                };
            }
        }

        private static ApprovalSectionDto BuildInstallWriteOffSection(IEnumerable<InstallAccountEntity> accounts)
        {
            return new ApprovalSectionDto
            {
                SectionType = "OAInstallWriteOff",
                Title = "新装未回款明细",
                Rows = accounts.Select(x => new
                {
                    x.CarNum,
                    x.CarType,
                    InstallDate = x.InstallDate?.ToString("yyyy-MM-dd"),
                    ReceivableAmount = x.ReceivableAmount ?? 0,
                    NotReceivedAmount = x.NotReceivedAmount ?? 0,
                    ReceivedAmount = x.ReceivedAmount ?? 0,
                    Customer = x.CostomerUnit
                })
                .Cast<object>()
                .ToList()
            };
        }
        private static ApprovalSectionDto BuildProveWriteOffSection(IEnumerable<GpsRenewalProveEntity> accounts)
        {
            return new ApprovalSectionDto
            {
                SectionType = "OAGpsRenewalProveWriteOff",
                Title = "续费证明明细",
                Rows = accounts.Select(x => new
                {
                    x.CarNum,
                    x.ProveNumber,
                    Money = x.Money ?? 0,
                    ServeValidDate =
                        $"{x.ServeValidStartDate:yyyy-MM-dd} ~ {x.ServeValidLastDate:yyyy-MM-dd}"
                })
                .Cast<object>()
                .ToList()
            };
        }

        private static ApprovalSectionProveUpdateMoneyDto BuildProveUpdateMoneySection(IEnumerable<GpsRenewalProveEntity> accounts, List<UpdateMoneyItemDto> Items)
        {
            return new ApprovalSectionProveUpdateMoneyDto
            {
                SectionType = "OAGpsRenewalProveUpdateMoney",
                Title = "续费证明明细",
                Rows = accounts.Select(x => new ProveUpdateMoneyRowDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    ProveNumber = x.ProveNumber,
                    ServeValidStartDateStr = $"{x.ServeValidStartDate:yyyy-MM-dd}",
                    ServeValidLastDateStr = $"{x.ServeValidLastDate:yyyy-MM-dd}",
                    Money = x.Money ?? 0,
                    ServeValidDate = $"{x.ServeValidStartDate:yyyy-MM-dd} ~ {x.ServeValidLastDate:yyyy-MM-dd}",
                    NewMoney = Items.FirstOrDefault(item => item.Id == x.Id)?.NewMoney ?? 0
                })
                .ToList()
        };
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

                var dtos = timeline.Select(item =>
                {
                    return new WorkflowTimelineItemDto
                    {
                        TaskId = item.TaskId,
                        StepCode = item.StepCode,
                        TaskName = item.TaskName,
                        AssigneeId = item.AssigneeId,
                        AssigneeName = item.AssigneeName,
                        StartTime = item.StartTime,
                        EndTime = item.EndTime,
                        // 原始变量保留
                        Variables = item.Variables,

                        // 关键：转换后的强类型变量
                        TransVariables = BuildTransVariables(item.Variables)
                    };
                }).ToList();

                return dtos ?? new List<WorkflowTimelineItemDto>();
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
        private static string GetStatusString(ProcessRuntimeStatus status, string approveResult)
        {
            // 根据状态码映射基本状态
            string statusString = status switch
            {
                ProcessRuntimeStatus.NotFound => "找不到",
                ProcessRuntimeStatus.Running => "进行中",
                ProcessRuntimeStatus.Finished => // 审批完成时需要进一步校验 approveResult
                    approveResult switch
                    {
                        "APPROVE" => "同意",
                        "REJECT" => "拒绝",
                        _ => "完成（状态不明）"
                    },
                ProcessRuntimeStatus.Suspended => "挂起",
                ProcessRuntimeStatus.Canceled => "撤销",
                _ => "状态不明"
            };

            return statusString;
        }

        public async Task<StatusDto> InstallWriteCallbackAsync(WorkflowCallbackDto dto)
        {
            return await ExecuteWriteOffCallbackAsync(
                dto,
                8,
                "新装未回款销账审批通过提醒",
                "新装未回款销账审批拒绝提醒",
                async ctx =>
                {
                    var ids = System.Text.Json.JsonSerializer.Deserialize<List<string>>(ctx.Variables.CorrelationIdList);

                    var list = await ctx.Db.InstallAccount
                        .Where(x => !x.IsDeleted &&
                                    ids.Contains(x.Id) &&
                                    x.NotReceivedAmount > 0 &&
                                    x.PaymentState != "已回款")
                        .ToListAsync();

                    foreach (var item in list)
                    {
                        item.PaymentState = "已回款";
                        item.ReceivedAmount = item.ReceivableAmount;
                        item.NotReceivedAmount = 0;
                        item.Remarks =
                            $"{ctx.LoginUser.RealName}申请销账，{ctx.Variables.ApproveAt.Value.ToString("yyyy-MM-dd")}审批已通过，销账原因：{ctx.Variables.Reason}\n{item.Remarks}";
                    }

                    ctx.Db.InstallAccount.UpdateRange(list);
                    return await ctx.Db.SaveChangesAsync() > 0;
                });
        }

        public async Task<StatusDto> RenewalProveWriteCallbackAsync(WorkflowCallbackDto dto)
        {
            return await ExecuteWriteOffCallbackAsync(
                dto,
                9,
                "续费证明销账审批通过提醒",
                "续费证明销账审批拒绝提醒",
                async ctx =>
                {
                    var ids = System.Text.Json.JsonSerializer.Deserialize<List<string>>(ctx.Variables.CorrelationIdList);

                    var list = await ctx.Db.GpsRenewalProve
                        .Where(x => !x.IsDeleted &&
                                    ids.Contains(x.Id) &&
                                    !x.IsInvalidated &&
                                    x.PaymentState != "已回款")
                        .ToListAsync();

                    foreach (var item in list)
                    {
                        item.PaymentState = "已回款";
                        item.Remarks =
                            $"{ctx.LoginUser.RealName}申请销账，{ctx.Variables.ApproveAt.Value.ToString("yyyy-MM-dd")}审批已通过，销账原因：{ctx.Variables.Reason}\n{item.Remarks}";
                    }

                    ctx.Db.GpsRenewalProve.UpdateRange(list);
                    return await ctx.Db.SaveChangesAsync() > 0;
                });
        }

        public async Task<StatusDto> RenewalProveUpdateMoneyCallbackAsync(WorkflowCallbackDto dto)
        {
            try
            {
                return await ExecuteWriteOffCallbackAsync(
                dto,
                9,
                "续费证明价格修改审批通过提醒",
                "续费证明价格修改审批拒绝提醒",
                async ctx =>
                {
                    var approvalContent = System.Text.Json.JsonSerializer.Deserialize<ApprovalSectionProveUpdateMoneyDto>(ctx.Variables.Sections);
                    var ids = approvalContent.Rows.Select(x => x.Id).ToList();

                    var list = await ctx.Db.GpsRenewalProve
                        .Where(x => !x.IsDeleted &&
                                    ids.Contains(x.Id) &&
                                    !x.IsInvalidated &&
                                    x.PaymentState != "已回款")
                        .ToListAsync();

                    foreach (var item in list)
                    {
                        var rows = approvalContent.Rows.SingleOrDefault(x => x.Id == item.Id);
                        var approveDate = ctx.Variables.ApproveAt?.ToString("yyyy-MM-dd") ?? "未知日期";
                        if (rows != null)
                        {
                            var remarksBuilder = new StringBuilder(item.Remarks);
                            remarksBuilder.AppendLine($"{ctx.LoginUser.RealName}申请修改价格，{approveDate}审批已通过，价格由{item.Money}修改为{rows.NewMoney}，修改价格原因：{ctx.Variables.Reason}\n{item.Remarks}");
                            item.Remarks = remarksBuilder.ToString();

                            item.Money = rows.NewMoney;
                        }
                    }

                    ctx.Db.GpsRenewalProve.UpdateRange(list);
                    return await ctx.Db.SaveChangesAsync() > 0;
                });
            }
            catch (Exception ex)
            {
                return Fail($"通知发送失败: {ex.Message}");
            }
        }

        private async Task<StatusDto> ExecuteWriteOffCallbackAsync(WorkflowCallbackDto dto, int type, string approveTitle, string rejectTitle, Func<WorkflowCallbackContext, Task<bool>> approveHandler)
        {
            if (dto.Outcome != "REJECT" && dto.Outcome != "APPROVE")
                return Fail("未找到审批匹配类型");

            if (dto.UserId.IsBlank())
                return Fail("审批人为空");

            var variables = BuildTransVariables(dto.Variables);

            if (variables.OaLoginUserId.IsBlank())
                return Fail("申请人为空");

            if (dto.Outcome == "APPROVE" && variables.CorrelationIdList.IsBlank())
                return Fail("关联数据id为空");

            var extUser = await _context.ExtUserBindings
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Subject == dto.UserId);

            if (extUser == null)
                return Fail("未找到审批人信息");

            var approveUser = await _context.Users
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == extUser.LocalUserId);

            if (approveUser == null)
                return Fail("未找到审批人信息");

            var loginUser = await _context.Users
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == variables.OaLoginUserId);

            var success = false;
            // 通过才执行业务
            if (dto.Outcome == "APPROVE")
            {
                var context = new WorkflowCallbackContext
                {
                    Dto = dto,
                    Variables = variables,
                    LoginUser = loginUser,
                    Db = _context
                };

                success = await approveHandler(context);
            }

            // 幂等
            var existed = await _context.DingTalkNotice
                .AnyAsync(x => x.AssociationId == dto.ProcessInstanceId && x.Type == type);

            if (existed)
                return new StatusDto { Success = success };

            // 通知
            await SendDingTalkNoticeAsync(
                dto,
                variables,
                loginUser,
                type,
                dto.Outcome == "APPROVE" ? approveTitle : rejectTitle
            );

            return new StatusDto { Success = success };
        }

        private async Task SendDingTalkNoticeAsync(WorkflowCallbackDto dto, WorkflowVariablesDto variables, UserEntity loginUser, int type, string title)
        {
            if (loginUser == null || loginUser.DUserId.IsBlank())
                return;

            var token = _dingTalkService.GetDingTalkAccessToken();
            var agentId = _dingTalkSetting.AgentId;

            var content =
                $"**{title}！**\n\n" +
                $"审批原因：{variables.ApproveComment}\n\n" +
                $"销账内容：{variables.Summary}\n\n" +
                $"销账原因：{variables.Reason}。";

            await _dingTalkService.SendWorkNoticeAsync(
                token,
                agentId,
                loginUser.RealName,
                loginUser.Id,
                loginUser.DUserId,
                dto.ProcessInstanceId,
                type,
                content,
                title,
                true);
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

        public async Task<WriteOffApprovalAddDto> QueryApprovalDataById(string processInstanceId)
        {
            var result = await _workflowClient.GetApprovalDataByIdAsync(processInstanceId, CancellationToken.None);
            if(result.Total <= 0)
            {
                return new WriteOffApprovalAddDto();
            }
            var data = result.Data.FirstOrDefault();
            var summary = data.Variables.GetString("summary");
            var reason = data.Variables.GetString("reason");
            var approveComment = data.Variables.GetString("approveComment");
            var approvalContent = data.Variables.GetString("sections");
            var correlationIdList = data.Variables.GetString("correlationIdList");
            var approveResult = data.Variables.GetString("approveResult");

            var approvalSectionProveUpdateMoneyDto = approvalContent.IsNotBlank() ? JsonConvert.DeserializeObject<ApprovalSectionProveUpdateMoneyDto>(approvalContent) : null;

            return new WriteOffApprovalAddDto
            {
                SelectIds = correlationIdList.IsNotBlank()?JsonConvert.DeserializeObject<List<string>>(correlationIdList) :null,
                SeletctItems = approvalSectionProveUpdateMoneyDto != null ? approvalSectionProveUpdateMoneyDto.Rows : null,
                Summary = summary,
                Reason = reason,
                ApproveComment = approveComment,
            };
        }

        private static WorkflowVariablesDto BuildTransVariables( List<VariableItem>? variables)
        {
            if (variables == null || !variables.Any())
                return null;

            return new WorkflowVariablesDto
            {
                ApproveComment = variables.GetString("approveComment"),
                ApproveResult = variables.GetString("approveResult"),
                BackApi = variables.GetString("backapi"),
                BizAppCode = variables.GetString("bizAppCode"),
                BizId = variables.GetString("bizId"),
                BizNo = variables.GetString("bizNo"),
                BizType = variables.GetString("bizType"),
                CorrelationIdList = variables.GetString("correlationIdList"),
                ApprovalContent = variables.GetString("approvalContent"),
                DeptLeaderIds = variables.GetString("deptLeaderIds"),
                GmIds = variables.GetString("gmIds"),
                InitiatorId = variables.GetString("initiatorId"),
                InitiatorName = variables.GetString("initiatorName"),
                InitiatorSub = variables.GetString("initiatorSub"),
                LastApproverId = variables.GetString("lastApproverId"),
                OaLoginUserId = variables.GetString("oaLoginUserId"),
                OrgId = variables.GetString("orgId"),
                OrgName = variables.GetString("orgName"),
                Reason = variables.GetString("reason"),
                Summary = variables.GetString("summary"),
                Sections = variables.GetString("sections"),
                ApproveAction = variables.GetString("approveAction"),
                ApproveBy = variables.GetString("approveBy"),
                TaskDefinitionKey = variables.GetString("taskDefinitionKey"),
                ApproveAt = DateTime.TryParse(
                    variables.GetString("approveAt"), out var at)
                    ? at
                    : null
            };
        }

        public class WorkflowCallbackContext
        {
            public WorkflowCallbackDto Dto { get; init; }
            public WorkflowVariablesDto Variables { get; init; }
            public UserEntity LoginUser { get; init; }
            public MySQLContext Db { get; init; }
        }
    }
}


