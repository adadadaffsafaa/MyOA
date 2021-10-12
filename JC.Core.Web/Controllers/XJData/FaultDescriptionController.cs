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

namespace JC.Core.Web.XJData.Controllers
{
    /// <summary>
    /// FaultDescription
    /// </summary>
    [Authorize]
    [Description("巡检车辆的故障描述控制器")]
    public class FaultDescriptionController : Controller
    {
        private readonly IFaultDescriptionService _faultdescriptionService;
        private readonly IMapper _mapper;

        public FaultDescriptionController(IFaultDescriptionService faultdescriptionSvc, IMapper mapper)
        {
            _faultdescriptionService = faultdescriptionSvc;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("巡检车辆的故障描述-首页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("巡检车辆的故障描述-添加页面")]
        public IActionResult Add()
        {
            return View(new FaultDescriptionAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("巡检车辆的故障描述-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _faultdescriptionService.FindAsync(id);
            var model = _mapper.Map<FaultDescriptionDto, FaultDescriptionUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("巡检车辆的故障描述-添加操作")]
        public async Task<IActionResult> Add(FaultDescriptionAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _faultdescriptionService.AddAsync(dto);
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
        [Description("巡检车辆的故障描述-编辑操作")]
        public async Task<IActionResult> Edit(FaultDescriptionUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _faultdescriptionService.UpdateAsync(dto);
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
        [Description("巡检车辆的故障描述-删除操作")]
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _faultdescriptionService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(FaultDescriptionFilters filters)
        {
            var result = await _faultdescriptionService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 故障描述：根据关键字获取数据列表
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetFaultDescription(FaultDescriptionFilters filters)
        {
            filters.page = 1;
            filters.rows = 50;
            var result = await _faultdescriptionService.SearchAsync(filters);


            return Json(new { value = result.rows});
        }

    }
}