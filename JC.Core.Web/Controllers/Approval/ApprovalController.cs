using System.ComponentModel;
using System.Threading.Tasks;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Approval;
using JC.Core.Models.Approval;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装未回款销账-提交")]
        public async Task<IActionResult> SubmitInstallWriteOff([FromBody] WriteOffApprovalAddDto dto)
        {
            var userId = User.Identity.GetLoginUserId();
            var userName = User.Identity.GetLoginUserName();
            var result = await _writeOffApprovalService.StartAsync(dto, userId, userName);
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
        [Description("新装未回款销账-分页数据")]
        public async Task<IActionResult> GetInstallWriteOffList(WriteOffApprovalFilters filters)
        {
            filters.page = filters.page == 0 ? 1 : filters.page;
            filters.rows = filters.rows == 0 ? 10 : filters.rows;
            var userId = User.Identity.GetLoginUserId();
            var result = await _writeOffApprovalService.SearchAsync(filters, userId);
            return Json(result);
        }

        [IgnoreRightFilter]
        [Description("续费证明价格修改-占位页")]
        public IActionResult RenewalPriceAdjust()
        {
            return View("Placeholder");
        }

        [IgnoreRightFilter]
        [Description("续费证明销账-占位页")]
        public IActionResult RenewalWriteOff()
        {
            return View("Placeholder");
        }
    }
}


