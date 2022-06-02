using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Customer
{
    public class CustomerArchivesController : Controller
    {
        private readonly ICustomerArchivesService _customerarchivesService;
        private readonly IUserService _userService;

        public CustomerArchivesController(ICustomerArchivesService customerArchivesService , IUserService userService)
        {
            _customerarchivesService = customerArchivesService;
            _userService = userService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("客户档案-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/BasicInformation/Add").Result;

            @ViewBag.AddRight = addRight;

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

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("数据档案-添加")]
        public IActionResult Add()
        {
            return View(new CustomerArchivesAddDto());
        }

        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("数据档案--添加保存")]
        public async Task<IActionResult> Add(CustomerArchivesAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _customerarchivesService.AddAsync(dto).ConfigureAwait(false);
                if (result.IsNotBlank())
                    return Json(result);
            }
            return View(dto);
        }

    }
}