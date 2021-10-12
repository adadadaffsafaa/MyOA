using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces.FinanceExportRecord;
using JC.Core.Models.FinanceExportRecord;
using JC.Core.Models.Filters.FinanceExportRecord;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Models.Sys;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;

namespace JC.Core.Web.FinanceExportRecord.Controllers
{
    /// <summary>
    /// 导出财务导出记录功能
    /// </summary>
    [Authorize]
    public class FinanceExportRecordController : Controller
    {
        private readonly IFinanceExportRecordService _financeexportrecordService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public FinanceExportRecordController(IFinanceExportRecordService financeexportrecordSvc, IMapper mapper, IUserService userService)
        {
            _financeexportrecordService = financeexportrecordSvc;
            _mapper = mapper;
            _userService = userService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var ImportExcel = _userService.HasRightAsync(userid, "/FinanceExportRecord/ImportExcel").Result;

            @ViewBag.ImportExcel = ImportExcel;

            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        public IActionResult Add()
        {
            return View(new FinanceExportRecordAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _financeexportrecordService.FindAsync(id);
            var model = _mapper.Map<FinanceExportRecordDto, FinanceExportRecordUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(FinanceExportRecordAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _financeexportrecordService.AddAsync(dto);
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
        public async Task<IActionResult> Edit(FinanceExportRecordUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _financeexportrecordService.UpdateAsync(dto);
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
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _financeexportrecordService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(FinanceExportRecordFilters filters)
        {
            var result = await _financeexportrecordService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        //[IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(FinanceExportRecordFilters filter)
        {
            var data = await _financeexportrecordService.ImportExcel(filter);

            //添加记录
            FinanceExportRecordAddDto dto = new FinanceExportRecordAddDto()
            {
                Creator = User.Identity.Name,
                ExportNameType = "导出记录"
            };
            var result = await _financeexportrecordService.AddAsync(dto);

            return Json(data);
        }

    }
}