using AutoMapper;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Customer
{
    public class PrivateTruckController : Controller
    {
        private readonly IUserService _userService;
        private readonly IPrivateTruckService _privateTruckService;
        private readonly IMapper _mapper;
        private readonly IRoleService _roleService;

        public PrivateTruckController(IMapper mapper, IUserService userService, IPrivateTruckService privateTruckService, IRoleService roleService)
        {
            _userService = userService;
            _privateTruckService = privateTruckService;
            _mapper = mapper;
            _roleService = roleService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("客户档案-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var followRight = _userService.HasRightAsync(userid, "/PrivateTruck/Follow").Result;
            var historyRight = _userService.HasRightAsync(userid, "/PrivateTruck/History").Result;

            @ViewBag.FollowRight = followRight;
            @ViewBag.HistoryRight = historyRight;

            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-搜索页面")]
        public async Task<IActionResult> GetListWithPager(PrivateTruckFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool power = await _roleService.IsPossessRoleNameAsync(userId, "查看个人货车所有").ConfigureAwait(false);

            var result = await _privateTruckService.SearchAsync(filters,power).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 查看历史
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> History(string id)
        {
            var entity = await _privateTruckService.FindAsync(id).ConfigureAwait(false);
            return View(entity);
        }

        /// <summary>
        /// 跟进
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Follow(string id)
        {
            var entity = await _privateTruckService.FindAsync(id).ConfigureAwait(false);
            return View(entity);
        }

        /// <summary>
        /// 确认跟进
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("客户档案-编辑保存")]
        public async Task<IActionResult> Follow(PrivateTruckFollowDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                var result = await _privateTruckService.UpdateAsync(dto).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 各类个人货车数量
        /// </summary>
        /// <returns></returns>
        public IActionResult FollowStates()
        {
            var carnum = _privateTruckService.TruckCount();
            return Json(carnum);
        }

    }
}
