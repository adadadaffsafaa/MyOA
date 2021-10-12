using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Models.parts;
using JC.Core.Models.Filters.parts;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Models.Sys;
using JC.Core.Web.Filters;
using JC.Core.Interfaces.Install;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 新装单常规配件表
    /// </summary>
    [Authorize]
    public class partsController : Controller
    {
        private readonly IpartsService _partsService;
        private readonly IMapper _mapper;

        public partsController(IpartsService partsSvc, IMapper mapper)
        {
            _partsService = partsSvc;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        public IActionResult Add()
        {
            return View(new partsAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _partsService.FindAsync(id);
            var model = _mapper.Map<partsDto, partsUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加-操作
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(partsAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _partsService.AddAsync(dto);
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑-操作
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(partsUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _partsService.UpdateAsync(dto);
                if (result)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 删除-操作
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _partsService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(partsFilters filters)
        {
            var result = await _partsService.SearchAsync(filters);
            return Json(result);
        }

    }
}