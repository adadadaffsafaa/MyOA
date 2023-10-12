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
using JC.Core.Models.BasicData;
using JC.Core.Data.Entity;
using JC.Core.Data;
using System.ComponentModel;
using JC.Core.Interfaces.Sys;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 查询车辆
    /// </summary>
    [Authorize]
    public class CXCarController : Controller
    {
        private readonly ICXCarService _cxcarService;
        private readonly ISysService _sysService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;

        public CXCarController(ICXCarService cxcarService,ISysService sysService, IMapper mapper, MySQLContext context)
        {
            _cxcarService = cxcarService;
            _sysService = sysService;
            _mapper = mapper;
            _context = context;

        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("查询车辆-首页")]
        public IActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("客户分类-添加页面")]
        public IActionResult Add()
        {
            return View(new CostomerTypeAddDto());
        }


        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name = "id" ></ param >
        /// < returns ></ returns >
        [Description("客户分类-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _cxcarService.FindAsync(id);
            var model = _mapper.Map<CostomerTypeDto, CostomerTypeUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("客户分类-添加操作")]
        public async Task<IActionResult> Add(CostomerTypeAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _cxcarService.AddAsync(dto);
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(dto);
        }



        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name = "dto" ></ param >
        /// < returns ></ returns >
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("客户分类-编辑操作")]
        public async Task<IActionResult> Edit(CostomerTypeUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _cxcarService.UpdateAsync(dto);
                if (result)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name = "ids" ></ param >
        /// < returns ></ returns >
        [Description("客户分类-批量删除操作")]
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _cxcarService.DeleteAsync(ids);
            }
            return Json(result);
        }



        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("客户分类-删除操作")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> Deletepl(string ids)
        {
            var result = await _cxcarService.DeleteplAsync(ids);

            return Json(result);
        }
        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(CXCarFilter filters)
        {
            //var res = await _sysService.GetCarList();
            //var rs = await _sysService.GetTerminalsOilLinearAnalysis("013917072414", "2020-03-22 11:16:00", "2020-03-22 11:23:59");
            //JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);

            BatchQueryFilters batchQueryFilters = new()
            {
                Field = filters.Field,
                Separator = filters.Separator,
                Content = filters.Content
            };

            FiltersClassAssignment.BatchQueryFilters(batchQueryFilters);

            filters.CarNumArray = batchQueryFilters.CarNumArray;
            filters.TerminalIDArray = batchQueryFilters.TerminalIDArray;

            var result = await _sysService.GetCarInfo(filters);
            ViewBag.records = result.records;            
            return Json(result);
        }

        /// <summary>
        /// 根据关键字获取数据列表
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCostomerTypeListWithKeywords(CXCarFilter filters)
        {
            filters.page = 1;
            filters.rows = 10;
            var result = await _cxcarService.SearchAsync(filters);
            return Json(new { value = result.rows });
        }

        /// <summary>
        /// 获取客户级别
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCostomer(string id)
        {
            var dto = await _cxcarService.FindAsync(id);
            var model = _mapper.Map<CostomerTypeDto, CostomerTypeUpdateDto>(dto);
            return Json(model);
        }
    }
}