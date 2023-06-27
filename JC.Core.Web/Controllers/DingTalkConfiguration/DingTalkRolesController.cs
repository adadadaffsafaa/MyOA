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
    /// 钉钉角色配置控制器
    /// </summary>
    [Authorize]
    public class DingTalkRolesController : Controller
    {
        private readonly IUserService _userService;
        private readonly IDingTalkRoleService _dingTalkRoleService;

        public DingTalkRolesController(IUserService userService, IDingTalkRoleService dingTalkRoleService)
        {
            _userService = userService;
            _dingTalkRoleService = dingTalkRoleService;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/DingTalkRoles/Add").Result;
            var editRight = _userService.HasRightAsync(userid, "/DingTalkRoles/Edit").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/DingTalkRoles/Delete").Result;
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
        [Description("钉钉角色-搜索页面")]
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(DingTalkConfigurationFilters filters)
        {
            var result = await _dingTalkRoleService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 添加角色页面
        /// </summary>
        /// <returns></returns>
        [Description("钉钉菜单-添加角色页面")]
        public IActionResult Add()
        {
            return View(new DingTalkConfigurationDto());
        }

        /// <summary>
        /// 判断该菜单是否已经存在数据库了
        /// </summary>
        /// <param name="name">角色名称</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("钉钉菜单-判断该角色是否存在数据库")]
        public async Task<IActionResult> IsExistName(string name)
        {
            var result = await _dingTalkRoleService.IsExistNameAsync(name);
            return Json(result);
        }

        /// <summary>
        /// 添加角色操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("钉钉菜单-添加菜单操作")]
        public async Task<IActionResult> AddDate(DingTalkConfigurationFilters filters)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _dingTalkRoleService.AddAsync(filters.Name, filters.Description, userName);
            return Json(result);
        }

        /// <summary>
        /// 删除角色操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [Description("钉钉菜单-删除菜单操作")]
        public async Task<IActionResult> Delete(string id)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _dingTalkRoleService.Delete(id, userName);
            return Json(result);
        }

        /// <summary>
        /// 修改菜单名称页面
        /// </summary>
        /// <returns></returns>
        [Description("钉钉菜单-修改菜单名称页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var result = await _dingTalkRoleService.EditAsync(id);

            return View(result);
        }

        /// <summary>
        /// 修改角色操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("钉钉菜单-修改角色操作")]
        public async Task<IActionResult> EditDate(DingTalkConfigurationFilters filters)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _dingTalkRoleService.EditDateAsync(filters.Id, filters.Name, filters.Description, userName);
            return Json(result);
        }
    }
}
