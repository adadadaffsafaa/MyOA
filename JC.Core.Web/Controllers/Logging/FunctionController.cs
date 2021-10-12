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
using JC.Core.Models.logging;
using System.ComponentModel;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 功能日志权限
    /// </summary>
    [Authorize]
    public class FunctionController : Controller
    {
        private readonly IFunctionService _functionService;
        private readonly IMapper _mapper;

        public FunctionController(IFunctionService _functionSvc, IMapper mapper)
        {
            _functionService = _functionSvc;
            _mapper = mapper;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("功能日志权限-首页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("功能日志权限-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var model = await _functionService.FindAsync(id);
            if (model.DataLogEnabled == "False")
            {
                ViewBag.selected = "selected";
            }
            if (model.OperateLogEnabled == "False")
            {
                ViewBag.selecteda = "selected";
            }
            return View(model);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("功能日志权限-编辑操作")]
        public async Task<IActionResult> Edit(FunctionDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _functionService.UpdateAsync(dto);
                if (result)
                    //return RedirectToAction("Index");
                    return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }


        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(FunctionFilters filters)
        {
            var result = await _functionService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithKeywords(FunctionFilters filters)
        {
            filters.page = 1;
            filters.rows = 10;
            //filters.ExcludeType = MenuType.Action; 
            var result = await _functionService.SearchAsync(filters);
            return Json(new {value = result.rows});
        }
    }
}