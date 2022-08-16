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

        public IndustryCustomerController(IIndustryCustomerService industryCustomerService, IUserService userService)
        {
            _industryCustomerService = industryCustomerService;
            _userService = userService;
        }

        IQueryable<IndustryCustomerEditDto> arrs;

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("个人货车-列表页")]
        public IActionResult Index()
        {
            var userId = User.Identity.GetLoginUserId();
            var editRight = _userService.HasRightAsync(userId, "/IndustryCustomer/Edit").Result;

            @ViewBag.EditRight = editRight;
            return View();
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
            var result = await _industryCustomerService.SearchAsync(filters).ConfigureAwait(false);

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
        /// 查看预览
        /// </summary>
        /// <param name="id"></param>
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
        /// <param name="id"></param>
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
        /// <returns></returns>
        [Description("行业客户车辆明细-查看所选车辆付款申请")]
        [IgnoreRightFilter]
        public IActionResult BatchSelectCar([FromBody] List<string> ids)
        {
                var result = _industryCustomerService.BatchCar(ids);
                return Json(result);
        }

        /// <summary>
        /// 所选车辆支付明细
        /// </summary>
        /// <returns></returns>
        [Description("行业客户信息控制器--所选车辆支付明细")]
        [IgnoreRightFilter]
        public IActionResult SelectCarPay()
        {
            var result = _industryCustomerService.BatchCarPay();
            result.BusinessContacts = User.Identity.GetLoginUserName();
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
        /// <param name="customerUnit"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> Export(IndustryCustomerEditFilters filters, string customerUnit)
        {
            await BatchFilters(filters).ConfigureAwait(false);

            var data = _industryCustomerService.ExportExcel(filters);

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
    }
}