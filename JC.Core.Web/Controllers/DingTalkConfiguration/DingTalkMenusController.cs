using JC.Core.Interfaces.DingTalkConfiguration;
using JC.Core.Models.DingTalkConfiguration;
using JC.Core.Models.Filters.DingTalkConfiguration;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.DingTalkConfiguration
{
    /// <summary>
    /// 钉钉菜单配置控制器
    /// </summary>
    [Authorize]
    public class DingTalkMenusController : Controller
    {
        private readonly IDingTalkMenusService _dingTalkMenuService;
        private readonly IUserService _userService;

        public DingTalkMenusController(IUserService userService, IDingTalkMenusService dingTalkMenuService)
        {
            _userService = userService;
            _dingTalkMenuService = dingTalkMenuService;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/DingTalkMenus/Add").Result;
            var editRight = _userService.HasRightAsync(userid, "/DingTalkMenus/Edit").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/DingTalkMenus/Delete").Result;
            @ViewBag.AddRight = addRight;
            @ViewBag.EditRight = editRight;
            @ViewBag.DeleteRight = deleteRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("钉钉菜单-搜索页面")]
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(DingTalkConfigurationFilters filters)
        {
            var result = await _dingTalkMenuService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 添加菜单页面
        /// </summary>
        /// <returns></returns>
        [Description("钉钉菜单-添加菜单页面")]
        public IActionResult Add()
        {
            return View(new DingTalkConfigurationDto());
        }

        /// <summary>
        /// 判断该菜单是否已经存在数据库了
        /// </summary>
        /// <param name="name">菜单名称</param>
        /// <param name="url">菜单地址</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("钉钉菜单-判断该菜单是否存在数据库")]
        public async Task<IActionResult> IsExistName(string name, string url)
        {
            var result = await _dingTalkMenuService.IsExistNameAsync(name, url);
            return Json(result);
        }

        /// <summary>
        /// 添加菜单操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("钉钉菜单-添加菜单操作")]
        public async Task<IActionResult> AddDate(DingTalkConfigurationFilters filters)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _dingTalkMenuService.AddAsync(filters.Name, filters.Url, userName);
            return Json(result);
        }

        /// <summary>
        /// 删除菜单操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [Description("钉钉菜单-删除菜单操作")]
        public async Task<IActionResult> Delete(string id)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _dingTalkMenuService.Delete(id, userName);
            return Json(result);
        }

        /// <summary>
        /// 修改菜单名称页面
        /// </summary>
        /// <returns></returns>
        [Description("钉钉菜单-修改菜单名称页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var result = await _dingTalkMenuService.EditAsync(id);

            return View(result);
        }

        /// <summary>
        /// 修改菜单操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("钉钉菜单-修改菜单操作")]
        public async Task<IActionResult> EditDate(DingTalkConfigurationFilters filters)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _dingTalkMenuService.EditDateAsync(filters.Id, filters.Name, filters.Url, userName);
            return Json(result);
        }

    }
}
