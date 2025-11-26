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
using HanSa.Core.Models.Sys;
using JC.Core.Infrastructure;
using System.ComponentModel;
using JC.Core.Data;
using Microsoft.EntityFrameworkCore;
using JC.Core.Models.Filters.XJData;
using JC.Core.Interfaces.Sys;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using JC.Core.Data.Entity.XJData;
using JC.Core.Models.logging;
using JC.Core.Models.Filters.Install;
using JC.Core.Models.CKSIMInfo;
using JC.Core.Interfaces.Install;
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Models.Filters.CKSIMInfo;
using JC.Core.Models.Install;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 安装数据
    /// </summary>
    [Authorize]
    public class StoreHouseController : Controller
    {

        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IUserService _userService;
        private readonly ISysService _sysService;
        private readonly IStoreHouseService _storeHouseService;
        private readonly ICKSIMInfoService _cksiminfoService;

        public StoreHouseController(IMapper mapper, MySQLContext context, IUserService userSvc, ISysService sysService, IStoreHouseService storeHouseService, ICKSIMInfoService cksiminfoSvc)
        {

            _mapper = mapper;
            _context = context;
            _userService = userSvc;
            _sysService = sysService;
            _storeHouseService = storeHouseService;
            _cksiminfoService = cksiminfoSvc;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("安装数据-首页")]
        public IActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("安装跟进-处理页面")]
        public async Task<IActionResult> Process(string id)
        {
            var dto = await _storeHouseService.FindAsync(id);

            ////当前登录人ID
            var userid = User.Identity.GetLoginUserId();
            //ViewBag.UserID = userid;
            ViewBag.EditID = dto.Id;//删除用的ID
            return View(dto);

        }

        /// <summary>
        /// 仓库处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("安装跟进-仓库操作处理")]
        public async Task<IActionResult> Process(InstallDto dto)
        {
            var username = User.Identity.GetLoginUserName();

            if (ModelState.IsValid)
            {
                var result = await _storeHouseService.Process(dto,username);

                return RedirectToAction("Index", "CloseWindows");
            }

            return View(dto);
        
        }



        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(string id, InstallFilters filters)
        {
            var result = await _storeHouseService.SearchAsync(filters);

            var idList = result.rows.Select(x => x.Id).ToList();
            var allParts = await _context.parts
                            .Where(x => !x.IsDeleted && idList.Contains(x.InstallID))
                            .ToListAsync();

            var partGroup = allParts
                            .GroupBy(x => x.InstallID)
                            .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var item in result.rows)
            {
                partGroup.TryGetValue(item.Id, out var parts);

                // 设备
                item.Equipment = parts != null
                    ? string.Join(",", parts.Where(x => x.PartsType == "设备").Select(x => x.PartsName))
                    : string.Empty;
                item.EquipmentNumber = parts != null
                    ? string.Join(",", parts.Where(x => x.PartsType == "设备").Select(x => x.PartsNum))
                    : string.Empty;

                // 常规配件
                item.RegularAccessories = parts != null
                    ? string.Join(",", parts.Where(x => x.PartsType == "常规配件").Select(x => x.PartsName))
                    : string.Empty;
                item.RegularAccessoriesNumber = parts != null
                    ? string.Join(",", parts.Where(x => x.PartsType == "常规配件").Select(x => x.PartsNum))
                    : string.Empty;

                // 摄像头配件
                item.CameraAccessories = parts != null
                    ? string.Join(",", parts.Where(x => x.PartsType == "摄像头配件").Select(x => x.PartsName))
                    : string.Empty;
                item.CameraAccessoriesNumber = parts != null
                    ? string.Join(",", parts.Where(x => x.PartsType == "摄像头配件").Select(x => x.PartsNum))
                    : string.Empty;

                // 存储配件
                item.StorageAccessories = parts != null
                    ? string.Join(",", parts.Where(x => x.PartsType == "存储配件").Select(x => x.PartsName))
                    : string.Empty;
                item.StorageAccessoriesNumber = parts != null
                    ? string.Join(",", parts.Where(x => x.PartsType == "存储配件").Select(x => x.PartsNum))
                    : string.Empty;
            }

            return Json(result);

        }


        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_process(CKSIMInfoFilters filters, string id)
        {
            var result = await _cksiminfoService.SearchAsync(filters, id);
            return Json(result);
        }


        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _cksiminfoService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("安装单跟进-查看页面")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _storeHouseService.SelectFindAsync(id);

            return View(dto);
        }


    }
}