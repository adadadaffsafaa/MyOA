using AutoMapper;
using JC.Core.Data;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Interfaces.Install;
using JC.Core.Interfaces.Sys;
using JC.Core.Models.Filters.CKSIMInfo;
using JC.Core.Models.Filters.Install;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Sys
{
    public class HomeDataKBController : Controller
    {
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IUserService _userService;
        private readonly ISysService _sysService;
        private readonly ITypeService _TypeService;
        private readonly IInstallService _InstallService;
        private readonly IStoreHouseService _storeHouseService;
        private readonly IPlatformService _platformService;

        public HomeDataKBController(IMapper mapper, MySQLContext context, IUserService userSvc, ISysService sysService, ITypeService _TypeSvc, IInstallService _InstallSvc, IStoreHouseService storeHouseService, IPlatformService platformService)
        {

            _mapper = mapper;
            _context = context;
            _userService = userSvc;
            _sysService = sysService;
            _TypeService = _TypeSvc;
            _InstallService = _InstallSvc;
            _storeHouseService = storeHouseService;
            _platformService = platformService;
        }

        /// <summary>
        /// 安装数据看板页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("安装数据看板页面")]
        public IActionResult Home_InstallKB(string Value)
        {
            //2020-12-18权限：查看、处理、派单、操作记录若没有权限，则不用显示此列
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "Install", "Select");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "Install", "Process");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Edit = Edit;

            //派单按钮
            var recordurl2 = string.Format("/{0}/{1}", "Install", "DistributeLeafletsdistributeLeaflets");
            var DistributeLeafletsdistributeLeaflets = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.DistributeLeafletsdistributeLeaflets = DistributeLeafletsdistributeLeaflets;

            ViewBag.value = Value;
            return View();
        }

        /// <summary>
        /// 仓库数据看板页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("仓库数据看板页面")]
        public IActionResult Home_StoreHouseKB(string Value)
        {
            ViewBag.value = Value;
            return View();
        }

        /// <summary>
        /// 看装数据看板页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("看装数据看板页面")]
        public IActionResult Home_PlatformKB(string Value)
        {
            ViewBag.value = Value;
            return View();
        }


        /// <summary>
        /// 安装列表
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="WhereValue">固定条件</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_Install(InstallFilters filters,string WhereValue)
        {
            if (WhereValue == "未阅")
            {
                filters.YNConsult = "未阅";
            }
            if (WhereValue == "未安排")
            {
                filters.isdistributeLeaflets = "否";
            }
            if (WhereValue == "数量异常")
            {
                filters.NumberYNAbnormal = "数量异常";
            }

            //取cookie中存放的区域
            var XJAreaNameVar = Request.Cookies["XJAreaNameVar"];

            //取与用户关联的巡检区域
            var UserId = User.Identity.GetLoginUserId();
            var entity = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserId);

            //默认以账号关联区域为主
            if (entity.XJArea.IsNotBlank())
            {
                filters.xJAreaName = entity.XJArea; //账号若关联巡检区域则只显示该区域内车辆
            }

            //cookie巡检区域不为空时
            if (XJAreaNameVar.IsNotBlank())
            {
                if (XJAreaNameVar == "全部")
                {
                    filters.xJAreaName = null;
                }
                else
                {
                    filters.xJAreaName = XJAreaNameVar;
                }
            }

            var result = await _InstallService.SearchAsyncKB(filters);
            return Json(result);
        }

        /// <summary>
        /// 仓库列表
        /// </summary>
        /// <param name="id"></param>
        /// <param name="filters"></param>
        /// <param name="WhereValue">固定条件</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_StoreHouse(string id, InstallFilters filters, string WhereValue)
        {
            filters.isStock = WhereValue;

            var result = await _storeHouseService.SearchAsyncKB(filters);

            return Json(result);

        }


        /// <summary>
        /// 平台列表
        /// </summary>
        /// <param name="id"></param>
        /// <param name="filters"></param>
        /// <param name="WhereValue">固定条件</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_Platform(string id, CKSIMInfoFilters filters, string WhereValue)
        {
            if (WhereValue == "未上平台")
            {
                filters.ynPlatform = "否";
            }
            if (WhereValue == "未上货运")
            {
                filters.YNPlatformNameHYText = "未上货运";
            }

            var result = await _platformService.SearchAsyncKB(filters);

            return Json(result);

        }

    }
}
