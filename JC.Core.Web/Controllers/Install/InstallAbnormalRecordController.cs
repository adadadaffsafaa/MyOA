using AutoMapper;
using JC.Core.Data;
using JC.Core.Interfaces.install;
using JC.Core.Models.Filters.Install;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Install
{
    public class InstallAbnormalRecordController:Controller
    {
        private readonly IInstallAbnormalRecordService _installAbnormalrecordService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;

        public InstallAbnormalRecordController(IInstallAbnormalRecordService installAbnormalrecordService, IMapper mapper, MySQLContext context)
        {
            _installAbnormalrecordService = installAbnormalrecordService;
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("异常车辆安装记录-首页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("异常车辆安装记录-列表数据")]
        public async Task<IActionResult> GetListWithPager(InstallAbnormalRecordFilters filters)
        {
            var result = await _installAbnormalrecordService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 查看车辆图片
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("查看车辆图片")]
        public IActionResult SelectCKSIMInfoImage(string Enclosure)
        {
            //图片路径
            ViewBag.Enclosure = Enclosure;
            return View();
        }
    }
}
