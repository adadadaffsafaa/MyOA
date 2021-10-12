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

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 客户分类
    /// </summary>
    [Authorize]
    public class CostomerTypeController : Controller
    {
        private readonly ICostomerTypeService _costomertypeService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;

        public CostomerTypeController(ICostomerTypeService costomertypeService, IMapper mapper, MySQLContext context)
        {
            _costomertypeService = costomertypeService;
            _mapper = mapper;
            _context = context;

        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("客户分类-首页")]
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
            var dto = await _costomertypeService.FindAsync(id);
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
                var result = await _costomertypeService.AddAsync(dto);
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
                var result = await _costomertypeService.UpdateAsync(dto);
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
                result.flag = await _costomertypeService.DeleteAsync(ids);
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
            var result = await _costomertypeService.DeleteplAsync(ids);

            return Json(result);
        }
        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(CostomerTypeFilters filters)
        {
            var result = await _costomertypeService.SearchAsync(filters);

            return Json(result);
        }

        /// <summary>
        /// 根据关键字获取数据列表
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCostomerTypeListWithKeywords(CostomerTypeFilters filters)
        {
            filters.page = 1;
            filters.rows = 10;
            var result = await _costomertypeService.SearchAsync(filters);
            return Json(new { value = result.rows });
        }
        /// <summary>
        /// 根据关键字获取数据列表
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetRegionTypeListWithKeywords(CostomerTypeFilters filters)
        {
            filters.page = 1;
            filters.rows = 10;
            var result = await _costomertypeService.RegionSearchAsync(filters);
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
            var dto = await _costomertypeService.FindAsync(id);
            var model = _mapper.Map<CostomerTypeDto, CostomerTypeUpdateDto>(dto);
            return Json(model);
        }
    }
}