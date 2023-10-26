using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// UsersGroupRelation
    /// </summary>
    [Authorize]
    public class UsersGroupRelationController : Controller
    {
        private readonly IUsersGroupRelationService _usersgrouprelationService;
        private readonly IUserService _userService;
        private readonly ITGroupService _tGroupService;
        private readonly IMapper _mapper;

        public UsersGroupRelationController(IUsersGroupRelationService usersgrouprelationSvc, IUserService userService, ITGroupService tGroupService, IMapper mapper)
        {
            _usersgrouprelationService = usersgrouprelationSvc;
            _userService = userService;
            _tGroupService = tGroupService;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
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
            return View(new UsersGroupRelationAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _usersgrouprelationService.FindAsync(id);
            var model = _mapper.Map<UsersGroupRelationDto, UsersGroupRelationUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(UsersGroupRelationAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _usersgrouprelationService.AddAsync(dto);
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UsersGroupRelationUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _usersgrouprelationService.UpdateAsync(dto);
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
                result.flag = await _usersgrouprelationService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(UsersGroupRelationFilters filters)
        {
            var result = await _usersgrouprelationService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 用户分组
        /// </summary>
        /// <param name="userId">用户Id</param>
        /// <param name="userName">用户名称</param>
        /// <param name="groupIds">组Id</param>
        /// <param name="groupNames">组名称</param>
        /// <param name="groupAlterTimeStr">小组变更时间字符串</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> EditUserGroup(string userId, string userName, string groupIds, string groupNames, string groupAlterTimeStr)
        {
            //var userdto = await _userService.FindAsync(userId);
            var result = new JsonResultModel<bool>
            {
                flag = await _usersgrouprelationService.EditUserGroup(userId, userName, groupIds, groupNames, groupAlterTimeStr, User.Identity.Name)
            };
            return Json(result);
        }
    }
}