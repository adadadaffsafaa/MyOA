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
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Customer
{
    /// <summary>
    /// 行业客户信息控制器
    /// </summary>
    [Authorize]
    [Description("行业客户信息控制器")]
    public class IndustryCustomerController : Controller
    {
        private readonly IIndustryCustomerService _industryCustomerService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService; 
        private readonly IUsersGroupRelationService _usersGroupRelationService;

        public IndustryCustomerController(IIndustryCustomerService industryCustomerService, IUserService userService, IRoleService roleService, IUsersGroupRelationService usersGroupRelationService)
        {
            _industryCustomerService = industryCustomerService;
            _userService = userService;
            _roleService = roleService;
            _usersGroupRelationService = usersGroupRelationService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("个人货车-列表页")]
        public IActionResult Index()
        {
            var userId = User.Identity.GetLoginUserId();
            var editRight = _userService.HasRightAsync(userId, "/IndustryCustomer/Edit").Result;
            _industryCustomerService.BasicInformationLoad();

            @ViewBag.EditRight = editRight;
            return View();
        }

        /// <summary>
        /// 生成付款申请
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("行业客户信息-生成付款申请")]
        public async Task<IActionResult> AddApply(IndustryCustomerEditFilters filters)
        {
            filters.Creator = User.Identity.GetLoginUserName();

            var result = await _industryCustomerService.AddIndustryCustomerAccount(filters).ConfigureAwait(false);

            if(result != null)
            return View(result);

            return View(filters);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-搜索页面")]
        public async Task<IActionResult> GetListWithPager(IndustryCustomerFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _industryCustomerService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 车辆付款明细分页查询
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("车辆付款明细分页查询")]
        public async Task<IActionResult> GetCarPayEdit(IndustryCustomerEditFilters filters)
        {
            await BatchFilters(filters).ConfigureAwait(false);

            var result = _industryCustomerService.SearchCarPay(filters);

            return Json(result);
        }

        /// <summary>
        /// 查看车辆明细
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var result = await _industryCustomerService.FindAsync(id).ConfigureAwait(false);
            return View(result);
        }

        /// <summary>
        /// 生成编辑车辆支付明细
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-编辑车辆付款申请页面")]
        public IActionResult EditCar(IndustryCustomerEditFilters filters)
        {
            var result = _industryCustomerService.FindCarPay(filters);
            return View(result);
        }

        /// <summary>
        /// 编辑车辆支付明细
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult EditCarPay(string id)
        {
            var entity = _industryCustomerService.FindEditCarPay(id);
            return View(entity);
        }

        /// <summary>
        /// 编辑保存车辆支付明细
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("车辆支付明细-编辑保存")]
        public IActionResult EditSaveCarPay(IndustryCustomerEditDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = _industryCustomerService.UpdateCarPay(dto);
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 批量编辑
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("新装回款记录控制器-批量编辑")]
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
        /// 批量编辑车辆支付明细
        /// </summary>
        /// <returns></returns>
        [Description("批量编辑车辆支付明细")]
        [IgnoreRightFilter]
        public IActionResult AddEditCarPay()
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
        public IActionResult SaveBatchEdit(IndustryCustomerEditDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = new JsonResultModel<bool>();
                result.flag = _industryCustomerService.BatchUpdate(dto);
                
                    return Json(result.flag);
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("车辆支付明细编辑-删除")]
        [IgnoreRightFilter]
        public IActionResult DeleteCarPay(string id)
        {
            var result = _industryCustomerService.DeleteAsync(id);

            return Json(result);
        }

        /// <summary>
        /// 查看预览
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult Preview(IndustryCustomerEditFilters filters)
        {
            var result = _industryCustomerService.FindPreview(filters);
            return View(result);
        }



        /// <summary>
        /// 查看所有车辆付款申请
        /// </summary>
        /// <param name="customerUnit"></param>
        /// <returns></returns>
        public async Task<IActionResult> AllCarPay(string customerUnit)
        {
            var result = await _industryCustomerService.FindAllCar(customerUnit).ConfigureAwait(false);
            result.BusinessContacts = User.Identity.GetLoginUserName();
            return View(result);
        }

        /// <summary>
        /// 查看所选车辆付款申请
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("行业客户车辆明细-查看所选车辆付款申请")]
        [IgnoreRightFilter]
        public IActionResult BatchSelectCar([FromBody] List<string> ids)
        {
            var result = _industryCustomerService.BatchCar(ids, User.Identity.GetLoginUserName());
            return Json(result);
        }

        /// <summary>
        /// 所选车辆支付明细
        /// </summary>
        /// <param name="whether">是否生成过金额</param>
        /// <returns></returns>
        [Description("行业客户信息控制器--所选车辆支付明细")]
        [IgnoreRightFilter]
        public async Task<IActionResult> SelectCarPay(string whether)
        {
            var result = await _industryCustomerService.BatchCarPay(whether);
            if (result.FeeType != null)
            {
                if (result.FeeType == "服务费")
                {
                    ViewBag.ServiceFee = "selected";
                } else if (result.FeeType == "安装费")
                {
                    ViewBag.InstallFee = "selected";
                }
            }
            return View(result);
        }

        /// <summary>
        /// 批量查询
        /// </summary>
        /// <returns></returns>
        [Description("行业客户信息-批量查询")]
        public IActionResult BatchQuery()
        {
            return View(new IndustryCustomerEditFilters());
        }

        /// <summary>
        /// 基于单位名称查询基础资料
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="customerUnit"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetBasicInformation(IndustryCustomerEditFilters filters, string customerUnit)
        {
            await BatchFilters(filters).ConfigureAwait(false);

            var result = await _industryCustomerService.FindBasicInformation(filters, customerUnit).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出excal
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> Export(IndustryCustomerEditFilters filters)
        {
            await BatchFilters(filters).ConfigureAwait(false);

            var data = _industryCustomerService.ExportExcel(filters);

            return Json(data);
        }

        /// <summary>
        /// 导出车辆付款申请excal
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult ExportPay()
        {
            var data =  _industryCustomerService.ExportPayExcel();

            return Json(data);
        }

        /// <summary>
        /// 过滤批量查询
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private async Task BatchFilters(IndustryCustomerEditFilters filters)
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

        /// <summary>
        /// 初始化过滤条件
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private async Task InitFilters(IndustryCustomerFilters filters)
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