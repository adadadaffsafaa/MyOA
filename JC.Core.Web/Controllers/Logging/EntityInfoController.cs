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
    /// 实体信息日志
    /// </summary>
    [Authorize]
    public class EntityInfoController : Controller
    {
        private readonly IEntityInfoService _entityInfoService;
        private readonly IMapper _mapper;

        public EntityInfoController(IEntityInfoService _entityInfoSvc, IMapper mapper)
        {
            _entityInfoService = _entityInfoSvc;
            _mapper = mapper;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("实体信息日志-首页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("实体信息日志-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var model = await _entityInfoService.FindAsync(id);
            if (model.DataLogEnabled == "False") {
                ViewBag.selected = "selected";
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
        [Description("实体信息日志-编辑更新操作")]
        public async Task<IActionResult> Edit(EntityInfoDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _entityInfoService.UpdateAsync(dto);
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
        public async Task<IActionResult> GetListWithPager(EntityInfoFilters filters)
        {
            var result = await _entityInfoService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithKeywords(EntityInfoFilters filters)
        {
            filters.page = 1;
            filters.rows = 10;
            //filters.ExcludeType = MenuType.Action; 
            var result = await _entityInfoService.SearchAsync(filters);
            return Json(new {value = result.rows});
        }
    }
}