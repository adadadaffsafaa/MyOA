using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using HanSa.Core.Models.Sys;
using JC.Core.Interfaces.DingTalkConfiguration;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 用户
    /// </summary>
    [Authorize]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IDingTalkRoleService _dingTalkRoleService;
        private readonly IMapper _mapper;

        public UserController(IUserService userSvc, IRoleService roleSvc, IDingTalkRoleService dingTalkRoleService, IMapper mapper)
        {
            _userService = userSvc;
            _roleService = roleSvc;
            _dingTalkRoleService = dingTalkRoleService;
            _mapper = mapper;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 用户角色授权
        /// </summary>
        /// <returns></returns>
        public IActionResult Authen(string id)
        {
            var user = new UserDto
            {
                Id = id
            };
            return View(user);
        }

        /// <summary>
        /// 钉钉用户角色授权
        /// </summary>
        /// <returns></returns>
        public IActionResult DingTalkAuthen(string id)
        {
            var user = new UserDto
            {
                Id = id
            };
            return View(user);
        }

        /// <summary>
        /// 用户分组
        /// </summary>
        /// <param name="id">用户Id</param>
        /// <param name="username">用户名称</param>
        /// <param name="groupName">小组名称</param>
        /// <returns></returns>
        public IActionResult Group(string id, string username,string groupName)
        {
            var user = new UserDto
            {
                Id = id,
                RealName = username,
                GroupName = groupName,

            };
            return View(user);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        public IActionResult Add()
        {
            return View(new UserAddDto());
        }

        public async Task<IActionResult> EditPwd()
        {
            var id = User.Identity.GetLoginUserId();
            var dto = await _userService.FindAsync(id);
            var model = _mapper.Map<UserDto, UserPwdDto>(dto);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPwd(UserPwdDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _userService.UpdateUserPwdAsync(dto);
                if (result)
                {
                    return Json(data: true);
                }
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _userService.FindAsync(id);
            var model = _mapper.Map<UserDto, UserUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(UserAddDto userAddDto)
        {
            if (ModelState.IsValid)
            {
                var userName = User.Identity.GetLoginUserName();

                var result = await _userService.AddAsync(userAddDto, userName);
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(userAddDto);
        }

        [IgnoreRightFilter]
        public async Task<IActionResult> VerifyPwd(string oldPassword)
        {
            var isExists = await _userService.ExistsUserPwdAsync(User.Identity.GetLoginUserId(), oldPassword);
            return isExists ? Json(data: true): Json("原密码不正确") ;
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Updater = User.Identity.Name;
                var result = await _userService.UpdateAsync(dto);
                if (result)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _userService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(UserFilters filters)
        {
            var result = await _userService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 我的角色
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetMyRoles(RoleFilters filters)
        {
            var result = await _roleService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 我的角色(钉钉)
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetDingTalkMyRoles(RoleFilters filters)
        {
            var result = await _dingTalkRoleService.UserRoleSearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 我尚未拥有的角色
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetNotMyRoles(RoleFilters filters)
        {
            filters.ExcludeMyRoles = true;
            var result = await _roleService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 我尚未拥有的角色(钉钉)
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetNotDingTalkMyRoles(RoleFilters filters)
        {
            filters.ExcludeMyRoles = true;
            var result = await _dingTalkRoleService.UserRoleSearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 用户角色授权
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <param name="userId">用户Id</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GiveRight(string id, string userId)
        {
            var result = new JsonResultModel<bool>
            {
                flag = await _userService.GiveAsync(userId, id)
            };
            return Json(result);
        }

        /// <summary>
        /// 用户角色授权(钉钉)
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <param name="userId">用户Id</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GiveDingTalkRight(string id, string userId)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = new JsonResultModel<bool>
            {
                flag = await _userService.GiveDingTalkAsync(userId, id, userName)
            };
            return Json(result);
        }

        /// <summary>
        /// 用户角色取消
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <param name="userId">用户Id</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> CancelRight(string id, string userId)
        {
            var result = new JsonResultModel<bool>
            {
                flag = await _userService.CancelAsync(userId, id)
            };
            return Json(result);
        }

        /// <summary>
        /// 用户角色取消（钉钉）
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <param name="userId">用户Id</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> CancelDingTalkRight(string id, string userId)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = new JsonResultModel<bool>
            {
                flag = await _userService.CancelDingTalkAsync(userId, id, userName)
            };
            return Json(result);
        }

        /// <summary>
        /// 验证登录名是否重复
        /// </summary>
        /// <param name="loginName">登录名</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> VerifyLoginName(string loginName)
        {
            var isExists = await _userService.ExistsLoginNameAsync(null, loginName);
            return isExists ? Json("登录帐号已存在") : Json(data: true);
        }

        /// <summary>
        /// 获取树
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetUsers(string q)
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
                keywords = q
            };
            var result = await _userService.Search(filter);
            var depts = new
            {
                results = result.rows.Select(x => new { id = x.Id, text = x.RealName })
            };
            return Json(depts);
        }
    }
}