using JC.Core.Interfaces;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

        public IndustryCustomerController(IIndustryCustomerService industryCustomerService)
        {
            _industryCustomerService = industryCustomerService;
        }
        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("个人货车-列表页")]
        public IActionResult Index()
        {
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
    }
}
