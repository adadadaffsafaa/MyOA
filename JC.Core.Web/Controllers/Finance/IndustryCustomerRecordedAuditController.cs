using JC.Core.Interfaces;
using JC.Core.Interfaces.Finance;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Customer;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Finance
{
    /// <summary>
    /// 行业客户入账审核
    /// </summary>
    [Authorize]
    [Description("行业客户入账审核控制器")]
    public class IndustryCustomerRecordedAuditController : Controller
    {

        private readonly IIndustryCustomerRecordedAuditService _industryCustomerRecordedAuditService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;

        public IndustryCustomerRecordedAuditController(IIndustryCustomerRecordedAuditService industryCustomerRecordedAuditService, IUserService userService, IUsersGroupRelationService usersGroupRelationService, IRoleService roleService)
        {
            _industryCustomerRecordedAuditService = industryCustomerRecordedAuditService;
            _userService = userService;
            _roleService = roleService;
            _usersGroupRelationService = usersGroupRelationService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("行业客户入账审核-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var auditRight = _userService.HasRightAsync(userid, "/IndustryCustomerRecordedAudit/Audit").Result;
            var cancelAuditRight = _userService.HasRightAsync(userid, "/IndustryCustomerRecordedAudit/CancelAudit").Result;
            var bouncedRight = _userService.HasRightAsync(userid, "/IndustryCustomerRecordedAudit/Bounced").Result;
            @ViewBag.AuditRight = auditRight;
            @ViewBag.CancelAuditRight = cancelAuditRight;
            @ViewBag.BouncedRight = bouncedRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户入账审核-搜索页面")]
        public async Task<IActionResult> GetListWithPager(IndustryCustomerRecordedFilters filters)
        {
            //获取到所属业务员组id
            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await InitFilters().ConfigureAwait(false);

            //将获取到所属业务员组id赋值给所属业务员数组
            filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;

            var result = await _industryCustomerRecordedAuditService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [Description("行业客户入账审核-审核操作")]
        public async Task<IActionResult> Audit(string id)
        {
            var updater= User.Identity.GetLoginUserName();
            
            var result = await _industryCustomerRecordedAuditService.AuditAsync(id, updater).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 行业客户入账审核-取消审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [Description("行业客户入账审核-取消审核操作")]
        public async Task<IActionResult> CancelAudit(string id)
        {
            var updater = User.Identity.GetLoginUserName();
            var result = await _industryCustomerRecordedAuditService.CancelAuditAsync(id, updater).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 行业客户入账审核-退回操作
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("行业客户入账审核-退回操作")]
        public IActionResult Bounced(string id)
        {
            var result = _industryCustomerRecordedAuditService.BouncedAsync(id);
            return View(result);
        }

        /// <summary>
        /// 行业客户入账审核-退回操作说明
        /// </summary>
        /// <param name="auditStateRemarks">退回说明</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户入账审核-退回操作说明")]
        public async Task<IActionResult> BouncedExplain(string auditStateRemarks,string industryCustomerAccountId)
        {
            var updater = User.Identity.GetLoginUserName();
            var result = await _industryCustomerRecordedAuditService.BouncedExplainAsync(auditStateRemarks, industryCustomerAccountId, updater).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 查询当前登录业务员的所属业务员组id
        /// </summary>
        /// <returns></returns>
        private async Task<BelongingBusinessIdArrayFilters> InitFilters()
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);
            return belongingbusinessIdArrayFilters;
        }

    }
}
