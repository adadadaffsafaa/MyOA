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

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 用户
    /// </summary>
    [Authorize]
    public class DistributionAreaController : Controller
    {
        private readonly IDistributionAreaService _distributionAreaService;
        private readonly ITypeService _typeService;
       

        public DistributionAreaController(IDistributionAreaService distributionAreaService, ITypeService typeService)
        {
            _distributionAreaService = distributionAreaService;
            _typeService = typeService;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 弹出选择页
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult SelectM()
        {
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        public IActionResult Add()
        {
            return View(new DistributionAreaAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _distributionAreaService.FindAsync(id);
            return View(dto);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(DistributionAreaAddDto dto)
        {
            if (ModelState.IsValid)
            {
                await _typeService.HaveType("XJArea",dto.XJAreaName);
                await _typeService.HaveType("JFArea",dto.JFAreaName);
                var result = await _distributionAreaService.AddAsync(dto);
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
                else
                    return View(dto);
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
        public async Task<IActionResult> Edit(DistributionAreaDto dto)
        {
            if (ModelState.IsValid)
            {
                await _typeService.HaveType("XJArea", dto.XJAreaName);
                await _typeService.HaveType("JFArea", dto.JFAreaName);
                var result = await _distributionAreaService.UpdateAsync(dto);
                if (result)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }


        /// <summary>
        /// 验证区域是否已经存在
        /// </summary>
        /// <param name="loginName">仓库代码</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> VerifyAreaName(string areaName)
        {
            var isExists = await _distributionAreaService.ExistsAreaNameAsync(areaName);
            return isExists ? Json("行政区域已经存在") : Json(data: true);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<IActionResult> DeleteAsync([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _distributionAreaService.DeleteAsync(ids);

            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(DistributionAreaFilters filters)
        {
            var result = await _distributionAreaService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 根据关键字获取数据列表
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetAreListWithKeywords(DistributionAreaFilters filters)
        {
            filters.page = 1;
            filters.rows = 50;
            var result = await _distributionAreaService.SearchAsync(filters);
            return Json(new { value = result.rows });
        }
    }
}