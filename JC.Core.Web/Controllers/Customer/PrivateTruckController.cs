using AutoMapper;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.ExitWebTask;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Customer
{
    /// <summary>
    /// 个人货车管理
    /// </summary>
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
        [Description("个人货车-列表页")]
        public IActionResult Index()
        {
            var userId = User.Identity.GetLoginUserId();
            var followRight = _userService.HasRightAsync(userId, "/PrivateTruck/Follow").Result;
            var historyRight = _userService.HasRightAsync(userId, "/PrivateTruck/History").Result;
            var batchFollowRight = _userService.HasRightAsync(userId, "/PrivateTruck/BatchFollow").Result;
            var exportExcelRight = _userService.HasRightAsync(userId, "/PrivateTruck/ExportExcel").Result;
            @ViewBag.FollowRight = followRight;
            @ViewBag.HistoryRight = historyRight;
            @ViewBag.BatchFollowRight = batchFollowRight;
            @ViewBag.ExportExcelRight = exportExcelRight;

            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车-搜索页面")]
        public async Task<IActionResult> GetListWithPager(PrivateTruckFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool power = await _roleService.IsPossessRoleNameAsync(userId, "个人货车").ConfigureAwait(false);

            var result = await _privateTruckService.SearchAsync(filters, power).ConfigureAwait(false);

            return Json(result);
        }


        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("导出")]
        public async Task<IActionResult> ExportExcel(PrivateTruckFilters filters)
        {

            var data = await _privateTruckService.ExportExcel(filters);

            return Json(data);
        }

        /// <summary>
        /// 查看历史
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> History(string id)
        {
            var entity = await _privateTruckService.FindAsync(id).ConfigureAwait(false);
            if (null != entity)
            {
                entity.NextTimePayDateStr = entity.NextTimePayDate == null ? "" : Convert.ToDateTime(entity.NextTimePayDate).ToString("yyyy-MM-dd");
                entity.EndCertifyTimeStr = entity.EndCertifyTime == null ? "" : Convert.ToDateTime(entity.EndCertifyTime).ToString("yyyy-MM-dd");
                entity.LastPayDateStr = entity.LastPayDate == null ? "" : Convert.ToDateTime(entity.LastPayDate).ToString("yyyy-MM-dd");
                entity.NextFollowTimeStr = entity.NextFollowTime == null ? "" : Convert.ToDateTime(entity.NextFollowTime).ToString("yyyy-MM-dd");
            }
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
            if (null != entity)
            {
                entity.NextTimePayDateStr = entity.NextTimePayDate == null ? "" : Convert.ToDateTime(entity.NextTimePayDate).ToString("yyyy-MM-dd");
                entity.EndCertifyTimeStr = entity.EndCertifyTime == null ? "" : Convert.ToDateTime(entity.EndCertifyTime).ToString("yyyy-MM-dd");
                entity.LastPayDateStr = entity.LastPayDate == null ? "" : Convert.ToDateTime(entity.LastPayDate).ToString("yyyy-MM-dd");
                entity.LicenseExpirationTimeStr = entity.LicenseExpirationTime == null ? "" : Convert.ToDateTime(entity.LicenseExpirationTime).ToString("yyyy-MM-dd");
            }
            return View(entity);
        }

        /// <summary>
        /// 批量跟进
        /// </summary>
        /// <returns></returns>
        [Description("个人货车-批量跟进")]
        public IActionResult BatchFollow()
        {
            return View(new PrivateTruckFollowDto());
        }


        /// <summary>
        /// 返回批量跟进车辆信息
        /// </summary>
        /// <param name="batchFollowIdArrays">批量跟进所选id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车-查询批量跟进车辆信息")]
        public async Task<IActionResult> GetBatchFollowFiled(string[] batchFollowIdArrays)
        {
            var entity = await _privateTruckService.FindBatchFollowAsync(batchFollowIdArrays).ConfigureAwait(false);
            return Json(entity);
        }

        /// <summary>
        /// 存储批量跟进数据
        /// </summary>
        /// <param name="dto">批量跟进数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车-存储批量跟进数据")]
        public async Task<IActionResult> StorageBatchFollowData(PrivateTruckFollowDto dto)
        {
            dto.Updater = User.Identity.Name;
            dto.UserName = User.Identity.GetLoginUserName();
            dto.UpdateTime = DateTime.Now;
            var result = await _privateTruckService.StorageBatchFollowData(dto).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 确认跟进
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("个人货车-编辑保存")]
        public async Task<IActionResult> Follow(PrivateTruckFollowDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Updater = User.Identity.Name;
                dto.UserName = User.Identity.GetLoginUserName();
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
        /// <param name="costomerType">客户类型</param>
        /// <returns></returns>
        public async Task<IActionResult> FollowStates(string costomerType)
        {
            var carNum = await _privateTruckService.TruckCategoryCount(costomerType);
            return Json(carNum);
        }

        /// <summary>
        /// 选择任务类型
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-选择任务类型")]
        public IActionResult SelectTaskType(string idArrayString)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.IdArrayString = idArrayString;

            return View(exitWebTaskDto);
        }
    }
}
