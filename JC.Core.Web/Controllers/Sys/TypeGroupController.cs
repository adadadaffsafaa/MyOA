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
using System;
using JC.Core.Interfaces;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 用户
    /// </summary>
    [Authorize]
    public class TypeGroupController : Controller
    {
        private readonly ITypeGroupService _TypeGroupService;
        private readonly IMapper _mapper;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;

        public TypeGroupController(ITypeGroupService _TypeGroupSvc, IMapper mapper, IUsersGroupRelationService usersGroupRelationService, IUserService userService, IRoleService roleService)
        {
            _TypeGroupService = _TypeGroupSvc;
            _mapper = mapper;
            _usersGroupRelationService = usersGroupRelationService;
            _userService = userService;
            _roleService = roleService;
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
        /// 添加
        /// </summary>
        /// <returns></returns>
        public IActionResult Add()
        {
            return View(new TypeGroupDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var model = await _TypeGroupService.FindAsync(id);
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(TypeGroupDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _TypeGroupService.AddAsync(dto);
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Edit(TypeGroupDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _TypeGroupService.UpdateAsync(dto);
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
        public async Task<IActionResult> Delete([FromBody]IEnumerable<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _TypeGroupService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(TypeGroupFilters filters)
        {
            var result = await _TypeGroupService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithKeywords(TypeGroupFilters filters)
        {
            filters.page = 1;
            filters.rows = 10;
            //filters.ExcludeType = MenuType.Action; 
            var result = await _TypeGroupService.SearchAsync(filters);
            return Json(new { value = result.rows });
        }

        /// <summary>
        /// 获取树-用户
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetTypes_User(string q)
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };
            var result = await _TypeGroupService.Search_User(filter, q);
            var depts = new
            {
                results = result.Select(x => new { Id = x.id, text = x.name })
            };
            return Json(depts);
        }

        /// <summary>
        /// 获取树-用户扩展
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetTypes_UserExt(string q)
        {
            string userId = User.Identity.GetLoginUserId();
            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有");
            //string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId);
            string[] businessIdArray = await _userService.FindGroupUsersByUserId(userId);

            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };
            var result = await _TypeGroupService.Search_UserExt(filter, flag, businessIdArray, q);
            var depts = new
            {
                results = result.Select(x => new { Id = x.id, text = x.name })
            };
            return Json(depts);
        }



        /// <summary>
        /// 获取树
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetTypes(string q)
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };
            var result = await _TypeGroupService.Search(filter, q);
            
            var depts = new
            {
                results = result.rows.Select(x => new { id = x.Id, text = x.TypeName })
            };
            return Json(depts);
        }

        /// <summary>
        /// 维护区域获取树
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetDistributionArea()
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };
            var result = await _TypeGroupService.SearchDistributionArea(filter);
            var depts = new
            {
                results = result.rows.Select(x => new { id = x.Id, text = x.AreaName })
            };
            return Json(depts);
        }

        /// <summary>
        /// 获取岗位为技服的用户列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithTypeCode_UserJF(UserFilters filters,string RealName)
        {
            filters.page = 1;
            filters.rows = 50;
            filters.RealName = RealName;
            //filters.TypeGroupName = typeGroupName;
            var result = await _TypeGroupService.SearchAsync_UserJF(filters);
            return Json(new { value = result.rows });
        }

        /// <summary>
        /// 获取岗位为技服的用户列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetListWithTypeCode_UserJFCX(string q)
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };

            var result = await _TypeGroupService.SearchAsync_UserJFCX(filter, q);
            var depts = new
            {
                results = result.Select(x => new { id = x.Id, text = x.RealName })
            };
            return Json(depts);
        }

        /// <summary>
        /// 获取树
        /// </summary>
        /// <param name="a">查询关键字</param>
        /// <param name="q">筛选关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetTypesCustomer(string q , string a)
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };
            var result = await _TypeGroupService.Search_Customer(filter, q,a);

            var depts = new
            {
                results = result.rows.Select(x => new { id = x.Id, text = x.TypeName })
            };
            return Json(depts);
        }

        /// <summary>
        /// 获取树-客户单位
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetTypes_Customer(string q)
        {
            var result = await _TypeGroupService.Search_CustomerUnit(q);

            var depts = new
            {
                results = result.Select(x => new { Id = x.Id, text = x.CustomerUnit, principal = x.Principal, principalPhone = x.PrincipalPhone, customerType = x.CustomerType })
            };
            return Json(depts);
        }

        /// <summary>
        /// 获取树-客户单位(行业客户)
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetTypes_IndustryCustomer(string q)
        {
            var result = await _TypeGroupService.Search_IndustryCustomerUnit(q);

            var depts = new
            {
                results = result.Select(x => new { Id = x.Id, text = x.CustomerUnit, principal = x.Principal, principalPhone = x.PrincipalPhone, customerType = x.CustomerType })
            };
            return Json(depts);
        }

        /// <summary>
        /// 获取树-个人客户单位
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetTypes_PersonalCustomer(string q)
        {
            var result = await _TypeGroupService.Search_PersonalCustomerUnit(q);

            var depts = new
            {
                results = result.Select(x => new { Id = x.Id, text = x.CustomerUnit, principal = x.Principal, principalPhone = x.PrincipalPhone, customerType = x.CustomerType })
            };
            return Json(depts);
        }
    }
}