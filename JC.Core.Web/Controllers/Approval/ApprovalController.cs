using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Approval;
using JC.Core.Models.Approval;
using JC.Core.Models.Workflow;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace JC.Core.Web.Controllers.Approval
{
    [Authorize]
    [Description("审批管理")]
    public class ApprovalController : Controller
    {
        private readonly IWriteOffApprovalService _writeOffApprovalService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;

        public ApprovalController(IWriteOffApprovalService writeOffApprovalService, IUsersGroupRelationService usersGroupRelationService, IUserService userService, IRoleService roleService)
        {
            _writeOffApprovalService = writeOffApprovalService;
            _usersGroupRelationService = usersGroupRelationService;
            _userService = userService;
            _roleService = roleService;
        }

        [Description("审批类型选择页")]
        public IActionResult Index()
        {
            return View();
        }

        [IgnoreRightFilter]
        [Description("新装未回款销账-列表页")]
        public IActionResult InstallWriteOffList()
        {
            return View();
        }

        [IgnoreRightFilter]
        [Description("新装未回款销账-新增页")]
        public IActionResult InstallWriteOff()
        {
            return View();
        }

        [IgnoreRightFilter]
        [Description("新装未回款销账-重新发起页")]
        public IActionResult InstallWriteOffAgainInitiate(string processInstanceId, string correlationIdListStr, string approveComment, string reason)
        {
            WriteOffApprovalAddDto dto = new()
            {
                SelectIds = JsonConvert.DeserializeObject<List<string>>(correlationIdListStr),
                ApproveComment = approveComment,
                Reason = reason,
            };
            // 复用新增页的View，只是多了初始化数据
            return View("InstallWriteOff", dto);
        }

        [HttpPost]
        [IgnoreRightFilter]
        [Description("新装未回款销账-提交")]
        public async Task<IActionResult> SubmitInstallWriteOff([FromBody] WriteOffApprovalAddDto dto)
        {
            var businessIdArray = await InitFilters().ConfigureAwait(false);
            var result = await _writeOffApprovalService.SubmitInstallWriteOffAsync(dto, businessIdArray);
            return Json(result);
        }

        [HttpPost]
        [IgnoreRightFilter]
        [Description("续费证明销账-提交")]
        public async Task<IActionResult> SubmitGpsRenewalProveWriteOff([FromBody] WriteOffApprovalAddDto dto)
        {
            var businessIdArray = await InitFilters().ConfigureAwait(false);
            var result = await _writeOffApprovalService.SubmitGpsRenewalProveWriteOffAsync(dto, businessIdArray);
            return Json(result);
        }

        [HttpPost]
        [IgnoreRightFilter]
        [Description("续费证明价格修改-提交")]
        public async Task<IActionResult> SubmitGpsRenewalProveUpdateMoney([FromBody] WriteOffApprovalAddDto dto)
        {
            var businessIdArray = await InitFilters().ConfigureAwait(false);
            var result = await _writeOffApprovalService.SubmitGpsRenewalProveUpdateMoneyAsync(dto, businessIdArray);
            return Json(result);
        }

        [HttpGet]
        [IgnoreRightFilter]
        [Description("新装未回款销账-可选车牌列表")]
        public async Task<IActionResult> GetInstallAccounts(string keyword)
        {
            var businessIdArray = await InitFilters().ConfigureAwait(false);
            var result = await _writeOffApprovalService.GetAvailableInstallAccountsAsync(keyword, businessIdArray);
            return Json(result);
        }

        [HttpGet]
        [IgnoreRightFilter]
        [Description("新装未回款销账-根据id集合查询车辆数据")]
        public async Task<IActionResult> GetInstallAccountsByIds(List<string> ids)
        {
            var businessIdArray = await InitFilters().ConfigureAwait(false);
            var result = await _writeOffApprovalService.GetInstallAccountsByIdsAsync(ids);
            return Json(result);
        }

        [HttpGet]
        [IgnoreRightFilter]
        [Description("新装未回款销账-校验所选车辆是否符合")]
        public async Task<IActionResult> VerifyInstallAccountsData(string id, string value)
        {
            var businessIdArray = await InitFilters().ConfigureAwait(false);
            var result = await _writeOffApprovalService.VerifyInstallAccountsDataAsync(id, value, businessIdArray);
            return Json(result);
        }

        [IgnoreRightFilter]
        [Description("续费证明销账-列表页")]
        public IActionResult GpsRenewalProveWriteOffList()
        {
            return View();
        }

        [IgnoreRightFilter]
        [Description("续费证明销账-新增页")]
        public IActionResult GpsRenewalProveWriteOff(WriteOffApprovalAddDto dto = null)
        {
            return View(dto);
        }

        [IgnoreRightFilter]
        [Description("续费证明销账-重新发起页")]
        public IActionResult GpsRenewalProveWriteOffAgainInitiate(string processInstanceId, string correlationIdListStr, string approveComment, string reason)
        {
            WriteOffApprovalAddDto dto = new()
            {
                SelectIds = JsonConvert.DeserializeObject<List<string>>(correlationIdListStr),
                ApproveComment = approveComment,
                Reason = reason,
            };
            // 复用新增页的View，只是多了初始化数据
            return View("GpsRenewalProveWriteOff", dto);
        }

        [HttpGet]
        [IgnoreRightFilter]
        [Description("续费证明-根据id集合查询证明数据")]
        public async Task<IActionResult> GetGpsRenewalProveByIds(List<string> ids)
        {
            var result = await _writeOffApprovalService.GetGpsRenewalProveByIdsAsync(ids);
            return Json(result);
        }

        [HttpGet]
        [IgnoreRightFilter]
        [Description("续费证明-根据编号集合查询证明数据")]
        public async Task<IActionResult> GetGpsRenewalProveByNumbers(List<string> numbers)
        {
            var result = await _writeOffApprovalService.GetGpsRenewalProveByNumbersAsync(numbers);
            return Json(result);
        }

        [HttpGet]
        [IgnoreRightFilter]
        [Description("续费证明-可选车牌列表")]
        public async Task<IActionResult> GetGpsRenewalProve(string keyword)
        {
            var businessIdArray = await InitFilters().ConfigureAwait(false);
            var result = await _writeOffApprovalService.GetAvailableGpsRenewalProveAsync(keyword, businessIdArray);
            return Json(result);
        }

        [HttpGet]
        [IgnoreRightFilter]
        [Description("续费证明-校验所选车辆是否符合")]
        public async Task<IActionResult> VerifyGpsRenewalProveData(string id, string value)
        {
            var businessIdArray = await InitFilters().ConfigureAwait(false);
            var result = await _writeOffApprovalService.VerifyGpsRenewalProveDataAsync(id, value, businessIdArray);
            return Json(result);
        }

        [IgnoreRightFilter]
        [Description("续费证明价格修改-列表页")]
        public IActionResult GpsRenewalProveUpdateMoneyList()
        {
            return View();
        }

        [IgnoreRightFilter]
        [Description("续费证明价格修改-新增页")]
        public IActionResult GpsRenewalProveUpdateMoney(WriteOffApprovalAddDto dto = null)
        {
            return View(dto);
        }

        [IgnoreRightFilter]
        [Description("续费证明价格修改-重新发起页")]
        public IActionResult GpsRenewalProveUpdateMoneyAgainInitiate(string processInstanceId, string correlationIdListStr, string approveComment, string reason, string approvalContent)
        {
            var approvalSectionProveUpdateMoneyDto = approvalContent.IsNotBlank() ? JsonConvert.DeserializeObject<ApprovalSectionProveUpdateMoneyDto>(approvalContent) : null;
            WriteOffApprovalAddDto dto = new()
            {
                SelectIds = correlationIdListStr.IsNotBlank() ? JsonConvert.DeserializeObject<List<string>>(correlationIdListStr) : null,
                SeletctItems = approvalSectionProveUpdateMoneyDto != null ? approvalSectionProveUpdateMoneyDto.Rows : null,
                ApproveComment = approveComment,
                Reason = reason,
            };
            // 复用新增页的View，只是多了初始化数据
            return View("GpsRenewalProveUpdateMoney", dto);
        }

        /// <summary>
        /// 初始化过滤条件
        /// </summary>
        /// <returns></returns>
        private async Task<string[]>  InitFilters()
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);
            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);
            string[] businessIdArray = System.Array.Empty<string>();
            if (groupId == null)
            {
                string[] userIdArr = new string[1];
                userIdArr[0] = userId;
                businessIdArray = userIdArr;
            }
            else
            {
                businessIdArray = await _userService.FindGroupUsersByUserId(userId).ConfigureAwait(false);
            }

            return businessIdArray;
        }

        [HttpGet]
        [IgnoreRightFilter]
        [Description("获取已发的审批数据列表")]
        public async Task<IActionResult> GetStartedList(WriteOffApprovalFilters filters)
        {
            filters.page = filters.page == 0 ? 1 : filters.page;
            filters.rows = filters.rows == 0 ? 10 : filters.rows;
            var userId = User.Identity.GetLoginUserId();
            var result = await _writeOffApprovalService.SearchAsync(filters, userId);
            return Json(result);
        }

        [IgnoreRightFilter]
        [Description("审批流轨迹")]
        public IActionResult ApprovalTimeline(string processInstanceId)
        {
            ViewBag.ProcessInstanceId = processInstanceId;
            return View();
        }

        [HttpGet]
        [IgnoreRightFilter]
        [Description("获取审批流轨迹数据")]
        public async Task<IActionResult> GetApprovalTimeline(string processInstanceId)
        {
            if (string.IsNullOrWhiteSpace(processInstanceId))
            {
                return Json(new { success = false, message = "流程实例ID不能为空" });
            }

            var result = await _writeOffApprovalService.GetTimelineAsync(processInstanceId);
            return Json(new { success = true, data = result });
        }

        [HttpPost("approval/workflow/installwrite")]
        [Authorize(Policy = "GatewayCallback")]
        public async Task<IActionResult> InstallWriteCallback([FromBody] WorkflowCallbackDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.EventId))
                return BadRequest("EventId is required.");

            var result = await _writeOffApprovalService.InstallWriteCallbackAsync(dto);

            return Ok(new { ok = result.Success, eventId = dto.EventId });
        }

        [HttpPost("approval/workflow/renewalprovewrite")]
        [Authorize(Policy = "GatewayCallback")]
        public async Task<IActionResult> RenewalProveWriteCallback([FromBody] WorkflowCallbackDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.EventId))
                return BadRequest("EventId is required.");

            var result = await _writeOffApprovalService.RenewalProveWriteCallbackAsync(dto);

            return Ok(new { ok = result.Success, eventId = dto.EventId });
        }

        [HttpPost("approval/workflow/renewalProveUpdateMoney")]
        [Authorize(Policy = "GatewayCallback")]
        public async Task<IActionResult> RenewalProveUpdateMoneyCallback([FromBody] WorkflowCallbackDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.EventId))
                return BadRequest("EventId is required.");

            var result = await _writeOffApprovalService.RenewalProveUpdateMoneyCallbackAsync(dto);

            return Ok(new { ok = result.Success, eventId = dto.EventId });
        }

        /// <summary>
        /// 删除操作
        /// </summary>
        /// <param name="processInstanceId">processInstanceId</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("删除操作")]
        public async Task<IActionResult> Delete(string processInstanceId)
        {
            var result = await _writeOffApprovalService.DeleteAsync(processInstanceId).ConfigureAwait(false);

            return Json(result);
        }
    }
}



