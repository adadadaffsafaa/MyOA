using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.DingTalkConfiguration;
using JC.Core.Models;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.DingTalkConfiguration
{
    /// <summary>
    /// 钉钉角色授权配置控制器
    /// </summary>
    [Authorize]
    public class DingTalkRolesMenusController : Controller
    {

        private readonly IDingTalkRolesMenusService _dingTalkRolesMenusService;

        public DingTalkRolesMenusController(IDingTalkRolesMenusService dingTalkRolesMenusService)
        {
            _dingTalkRolesMenusService = dingTalkRolesMenusService;
        }

        /// <summary>
        /// 角色授权
        /// </summary>
        /// <returns></returns>
        public IActionResult DingTalkAuthen()
        {
            return View();
        }

        /// <summary>
        /// 获取菜单树
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> AuthenMenuDatas()
        {
            var list = await _dingTalkRolesMenusService.GetDingTalkMenusAsync();
            return Json(list);
        }

        /// <summary>
        /// 获取角色树
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> AuthenRoleDatas()
        {
            var list = await _dingTalkRolesMenusService.GetDingTalkRolesAsync();
            return Json(list);
        }

        /// <summary>
        /// 获取角色下的菜单
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> AuthenRoleMenus(string id)
        {
            var list = await _dingTalkRolesMenusService.GetMenusByRoleIdAsync(id);
            var menuIds = list?.Select(item => item.Id);
            return Json(menuIds);
        }

        /// <summary>
        /// 授权操作
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> SetRoleMenus([FromBody] List<RoleMenuDto> datas)
        {
            var result = new JsonResultModel<bool>();
            if (datas.AnyOne())
            {
                var userName = User.Identity.GetLoginUserName();
                result.flag = await _dingTalkRolesMenusService.SetRoleMenusAsync(datas, userName);
            }
            else
            {
                result.msg = "请选择权限";
            }
            return Json(result);
        }

        /// <summary>
        /// 清空该角色下的所有权限
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> ClearRoleMenus(string id)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = new JsonResultModel<bool>
            {
                flag = await _dingTalkRolesMenusService.ClearRoleMenusAsync(id, userName)
            };
            return Json(result);
        }
    }
}
