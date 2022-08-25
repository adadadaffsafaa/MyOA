using JC.Core.Interfaces;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Customer
{
    /// <summary>
    /// 行业客户入账控制器
    /// </summary>
    [Authorize]
    [Description("行业客户入账控制器")]
    public class IndustryCustomerAccountController : Controller
    {

        private readonly IIndustryCustomerAccountService _industryCustomerAccountService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;

        public IndustryCustomerAccountController(IIndustryCustomerAccountService industryCustomerAccountService, IUserService userService, IRoleService roleService, IUsersGroupRelationService usersGroupRelationService)
        {
            _industryCustomerAccountService = industryCustomerAccountService;
            _userService = userService;
            _roleService = roleService;
            _usersGroupRelationService = usersGroupRelationService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("行业客户入账-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var selectRight = _userService.HasRightAsync(userid, "/CustomerArchives/SelectPay").Result;

            @ViewBag.SelectRight = selectRight;

            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户入账-搜索页面")]
        public async Task<IActionResult> GetListWithPager(IndustryCustomerAccountFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _industryCustomerAccountService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 查看付款申请
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult SelectPay(string id)
        {
            var result = _industryCustomerAccountService.PreviewExcel(id);

            result.BusinessContacts = User.Identity.GetLoginUserName();

            return View(result);
        }

        /// <summary>
        /// 查看付款申请表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看付款申请表")]
        public async Task<IActionResult> GetSelectPay(IndustryCustomerAccountFilters filters)
        {
            var result = await _industryCustomerAccountService.SelectPayApply(filters);

            return Json(result);
        }

        /// <summary>
        /// 导出付款申请excal
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="customerUnit"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> SelectPayExport(IndustryCustomerAccountFilters filters)
        {
            var name = User.Identity.GetLoginUserName();
            var data = await _industryCustomerAccountService.ExportPayExcel(name, filters);

            return Json(data);
        }

        /// <summary>
        /// 初始化过滤条件
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private async Task InitFilters(IndustryCustomerAccountFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看行业客户信息所有").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);

            if (null != belongingbusinessIdArrayFilters)
                filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;
        }
    }
}
