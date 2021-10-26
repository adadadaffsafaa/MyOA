using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces.XJData;
using JC.Core.Models.XJData;
using JC.Core.Models.Filters.XJData;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Models.Sys;
using JC.Core.Web.Filters;
using System.ComponentModel;
using JC.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace JC.Core.Web.XJData.Controllers
{
    /// <summary>
    /// 维护单表异常记录
    /// </summary>
    [Authorize]
    public class AbnormalRecordController : Controller
    {
        private readonly IAbnormalRecordService _abnormalrecordService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;

        public AbnormalRecordController(IAbnormalRecordService abnormalrecordSvc, IMapper mapper, MySQLContext context)
        {
            _abnormalrecordService = abnormalrecordSvc;
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("维护单异常记录-首页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("维护单异常记录-添加页面")]
        public IActionResult Add()
        {
            return View(new AbnormalRecordAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("维护单异常记录-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _abnormalrecordService.FindAsync(id);
            var model = _mapper.Map<AbnormalRecordDto, AbnormalRecordUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("维护单异常记录-添加操作")]
        public async Task<IActionResult> Add(AbnormalRecordAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _abnormalrecordService.AddAsync(dto);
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
        [Description("维护单异常记录-编辑操作")]
        public async Task<IActionResult> Edit(AbnormalRecordUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _abnormalrecordService.UpdateAsync(dto);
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
        [Description("维护单异常记录-删除操作")]
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _abnormalrecordService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("维护单异常记录-列表数据")]
        public async Task<IActionResult> GetListWithPager(AbnormalRecordFilters filters)
        {
            var result = await _abnormalrecordService.SearchAsync(filters);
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
            var dto = await _context.AbnormalRecord.FirstOrDefaultAsync(m => m.MaintainDataID == id);


            return Json(dto.CarNum);
        }

        /// <summary>
        /// 维护跟进界面查看异常信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("维护单异常记录-查看异常记录")]
        public async Task<IActionResult> Select_AbnormalRecord(string id)
        {
            var dto = await _abnormalrecordService.FindAsync_AbnormalRecord(id);
            var model = _mapper.Map<AbnormalRecordDto, AbnormalRecordUpdateDto>(dto);
            model.NexTimeOfAppointmentString = Convert.ToDateTime(model.NexTimeOfAppointment).ToString("yyyy-MM-dd");
            return View(model);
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