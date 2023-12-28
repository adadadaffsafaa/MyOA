using JC.Core.Interfaces.Sys;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Sys
{
    /// <summary>
    /// 用户变更记录控制器
    /// </summary>
    [Authorize]
    [Description("用户变更记录控制器")]
    public class UserChangeContentController : Controller
    {
        private readonly IUserChangeContentService _userChangeContentService;
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;

        public UserChangeContentController(IUserChangeContentService userChangeContentService, IRoleService roleService, IUserService userService)
        {
            _userChangeContentService = userChangeContentService;
            _roleService = roleService;
            _userService = userService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("用户变更记录--列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var editRight = _userService.HasRightAsync(userid, "/UserChangeContent/Edit").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/UserChangeContent/Delete").Result;
            @ViewBag.EditRight = editRight;
            @ViewBag.DeleteRight = deleteRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("用户变更记录--搜索页面")]
        public async Task<IActionResult> GetListWithPager(UserFilters filters)
        {
            var result = await _userChangeContentService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("用户变更记录--删除")]
        public async Task<IActionResult> Delete(string id)
        {
            var userName = User.Identity.Name;

            var result = await _userChangeContentService.DeleteAsync(id, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 编辑页面
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("用户变更记录--编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var result = await _userChangeContentService.GetUserChangeContentAsync(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 编辑操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("用户变更记录--编辑操作")]
        public async Task<IActionResult> Edit(UserFilters filters)
        {
            filters.UpdateName = User.Identity.Name;

            var result = await _userChangeContentService.EditAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取用户小组
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        [Description("用户变更记录-获取小组")]
        public async Task<ActionResult> GetUsersGroup(string q)
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
                keywords = q
            };
            var result = await _userChangeContentService.GetUsersGroupAsync(filter);
            var depts = new
            {
                results = result.rows.Select(x => new { id = x.Id, text = x.GroupName })
            };
            return Json(depts);
        }
    }
}
