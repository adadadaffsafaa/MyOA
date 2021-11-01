using AutoMapper;
using JC.Core.Data;
using JC.Core.Interfaces.install;
using JC.Core.Models.Filters.CKSIMInfo;
using JC.Core.Models.Filters.Install;
using JC.Core.Models.Install;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        /// <summary>
        /// 根据id查询安装单中车辆列表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("根据id查询异常车辆列表")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetCarListWithPager(CKSIMInfoFilters filters, string id)
        {
            var result = await _installAbnormalrecordService.CarList_SearchAsync(filters, id);
            return Json(result);
        }

        /// <summary>
        /// 根据id查询车牌号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("根据id查询异常车辆车牌号")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetCarName(string id)
        {
            var dto = await _context.InstallAbnormalRecord.FirstOrDefaultAsync(m => m.CKSimInfoID == id);
            return Json(dto.CarNum);
        }

        /// <summary>
        /// 查看安装异常车辆信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("查看安装异常车辆信息")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> Select_AbnormalRecord(string id)
        {
            var dto = await _installAbnormalrecordService.FindAsync_AbnormalRecord(id);
            var model = _mapper.Map<InstallAbnormalRecordDto, InstallAbnormalRecordUpdateDto>(dto);
            model.NexTimeOfAppointmentString = Convert.ToDateTime(model.NexTimeOfAppointment).ToString("yyyy-MM-dd");
            return View(model);
        }
    }
}
