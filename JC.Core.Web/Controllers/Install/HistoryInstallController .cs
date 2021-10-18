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
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Interfaces.Install;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 历史安装数据
    /// </summary>
    [Authorize]
    public class HistoryInstallController : Controller
    {
       
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IUserService _userService;
        private readonly ISysService _sysService;
        private readonly IInstallCarService _installCarService;
        private readonly IInstallService _InstallService;

        public HistoryInstallController(IMapper mapper, MySQLContext context, IUserService userSvc, ISysService sysService, IInstallCarService installCarSvc, IInstallService _InstallSvc)
        {
           
            _mapper = mapper;
            _context = context;
            _userService = userSvc;
            _sysService = sysService;
            _InstallService = _InstallSvc;
            _installCarService = installCarSvc;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("历史安装数据-首页")]
        public IActionResult Index()
        {
            return View();
        }



        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("安装单跟进-查看页面")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _InstallService.FindAsync(id);

            return View(dto);
        }

        /// <summary>
        /// 计算计划/实际安装数量合计
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("安装管理控制器--计算计划/实际安装数量合计")]
        public async Task<IActionResult> CalculateSumByFilters([FromBody] InstallFilters filters)
        {
            var result = await _installCarService.CalculateSumByFilters(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_history(InstallFilters filters)
        {
            var result = await _installCarService.SearchAsynchistory(filters);
            return Json(result);
        }


        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(InstallFilters filter)
        {
            var data = await _installCarService.ImportExcel(filter);

            return Json(data);
        }


    }
}