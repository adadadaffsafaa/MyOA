using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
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
        /// 预览
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult SelectPay(IndustryCustomerCarPayDto dto)
        {
            var result = _industryCustomerAccountService.PreviewExcel(dto);

            result.BusinessContacts = User.Identity.GetLoginUserName();

            return View(result);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var result = await _industryCustomerAccountService.FindAsync(id).ConfigureAwait(false);

            if (result.FeeType != null)
            {
                if (result.FeeType == "服务费")
                {
                    ViewBag.ServiceFee = "selected";
                }
                else if (result.FeeType == "安装费")
                {
                    ViewBag.InstallFee = "selected";
                }
            }

            return View(result);
        }

        /// <summary>
        /// 入账页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Entry(string id)
        {
            var result = await _industryCustomerAccountService.FindEntry(id).ConfigureAwait(false);

            result.EntryBusiness = User.Identity.GetLoginUserName();
            result.EntryBusinessExt = result.EntryBusiness;
            result.EntryBusinessId = User.Identity.GetLoginUserId();

            return View(result);
        }

        /// <summary>
        /// 行业客户入账确认
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> confirmEntry(IndustryCustomerCarPayDto dto)
        {
            var result = new JsonResultModel<bool>();
            dto.Creator = User.Identity.Name;
            dto.EntryBusinessId = dto.EntryBusinessId;
            dto.EntryBusiness = dto.EntryBusinessExt;

           result.flag = await _industryCustomerAccountService.EntryAsync(dto).ConfigureAwait(false);

            return result.flag ? Json("ok") : Json("no");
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
        /// 生成编辑车辆支付明细
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户入账-编辑车辆付款申请页面")]
        public IActionResult EditDetails(IndustryCustomerCarPayDto dto)
        {
            return View(dto);
        }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("车辆入账-删除")]
        [IgnoreRightFilter]
        public async Task<IActionResult> DeleteCarPay(string id)
        {
            var result = await _industryCustomerAccountService.DeleteAsync(id, User.Identity.Name);

            return Json(result);
        }

        /// <summary>
        /// 单个车辆付款申请编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> EditCarPay(string id)
        {
            var entity = await _industryCustomerAccountService.FindEditCarPay(id);

            return View(entity);
        }

        /// <summary>
        /// 编辑保存车辆付款申请
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [IgnoreRightFilter]
        [Description("车辆支付明细-编辑保存")]
        public async Task<IActionResult> EditSaveCarPay(IndustryCustomerEditDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _industryCustomerAccountService.UpdateCarPay(dto, User.Identity.Name);

                return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 车辆付款明细分页查询
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("车辆付款明细分页查询")]
        public async Task<IActionResult> GetCarPayEdit(IndustryCustomerAccountEditFilters filters)
        {
            await BatchFilters(filters).ConfigureAwait(false);

            var result = _industryCustomerAccountService.SearchCarDetails(filters);

            return Json(result);
        }

        /// <summary>
        /// 批量编辑
        /// </summary>
        /// <returns></returns>
        [Description("行业客户入账控制器-批量编辑")]
        [IgnoreRightFilter]
        public IActionResult BatchEdit([FromBody] List<string> ids)
        {
            if (ids.AnyOne())
            {
                var result = new IndustryCustomerEditDto();
                result.Ids = string.Join(",", ids);
                return Json(result);
            }
            return Json("参数有误");
        }

        /// <summary>
        /// 批量编辑车辆付款申请
        /// </summary>
        /// <returns></returns>
        [Description("批量编辑车辆支付明细")]
        [IgnoreRightFilter]
        public IActionResult BatchEdits()
        {
            return View(new IndustryCustomerEditDto());
        }

        /// <summary>
        /// 批量编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [IgnoreRightFilter]
        public async Task<IActionResult> SaveBatchEdit(IndustryCustomerEditDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _industryCustomerAccountService.BatchUpdate(dto, User.Identity.Name);

                return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 付款申请编辑保存
        /// </summary>
        /// <returns></returns>
        [Description("行业客户入账-付款申请编辑保存")]
        [IgnoreRightFilter]
        public async Task<IActionResult> EditPayApply(IndustryCustomerAccountEditDto dto)
        {
            dto.Updater = User.Identity.Name;
            dto.UpdateTime = DateTime.Now;

            var result = await _industryCustomerAccountService.SaveIndustryCustomerAccount(dto).ConfigureAwait(false);

            return View(result);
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

        /// <summary>
        /// 过滤批量查询
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private async Task BatchFilters(IndustryCustomerAccountEditFilters filters)
        {
            BatchQueryFilters batchQueryFilters = new()
            {
                Field = filters.Field,
                Separator = filters.Separator,
                Content = filters.Content
            };

            FiltersClassAssignment.BatchIndustryCustomerFilters(batchQueryFilters);

            filters.CarNumArray = batchQueryFilters.CarNumArray;
            filters.TerminalIDArray = batchQueryFilters.TerminalIDArray;
        }
    }
}
