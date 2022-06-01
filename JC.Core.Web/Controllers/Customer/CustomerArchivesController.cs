using JC.Core.Interfaces;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Customer
{
    public class CustomerArchivesController : Controller
    {
        private readonly ICustomerArchivesService _customerarchivesService;

        public CustomerArchivesController(ICustomerArchivesService customerArchivesService)
        {
            _customerarchivesService = customerArchivesService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("客户档案-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();

            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-搜索页面")]
        public async Task<IActionResult> GetListWithPager(CustomerArchivesFilters filters)
        {
            var result = await _customerarchivesService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

    }
}