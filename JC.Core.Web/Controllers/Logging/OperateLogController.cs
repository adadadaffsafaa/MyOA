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
using System.ComponentModel;
using JC.Core.Models.logging;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 操作日志
    /// </summary>
    [Authorize]
    [Description("操作日志")]
    public class OperateLogController : Controller
    {
        private readonly IOperateLogService _operatelogService;
        private readonly IMapper _mapper;
        private readonly IDataLogService _dataLogService;
        private readonly IDataLogItemService _dataLogItemService;
        private readonly IFunctionService _FunctionService;
        private readonly IUserService _userService;

        public OperateLogController(IOperateLogService _operateLogSvc, IDataLogService _dataLogSvc, IDataLogItemService _dataLogItemSvc, IFunctionService _FunctionSvc, IMapper mapper, IUserService userSvc)
        {
            _operatelogService = _operateLogSvc;
            _dataLogService = _dataLogSvc;
            _dataLogItemService = _dataLogItemSvc;
            _FunctionService = _FunctionSvc;
            _mapper = mapper;
            _userService = userSvc;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [DisplayName("操作日志-首页")]
        [Description("操作日志-首页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            //select
            var recordurl = string.Format("/{0}/{1}", "OperateLog", "Selectrecord");
            var Selectrecord = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Selectrecord = Selectrecord;
            //Edit_Administration
            var Administrationurl = string.Format("/{0}/{1}", "OperateLog", "Edit_Administration");
            var Edit_Administration = _userService.HasRightAsync(userid, Administrationurl).Result;
            @ViewBag.Administration = Edit_Administration;

            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(OperateLogFilters filters)
        {
            var result = await _operatelogService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithKeywords(OperateLogFilters filters)
        {
            filters.page = 1;
            filters.rows = 10;
            //filters.ExcludeType = MenuType.Action; 
            var result = await _operatelogService.SearchAsync(filters);
            return Json(new {value = result.rows});
        }

        /// <summary>
        /// 操作详情页
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [DisplayName("操作日志-详情")]
        [Description("操作日志-详情")]
        public async Task<IActionResult> details(string id)
        {
            //将id存view.bag，方便前台可以取
            ViewBag.detailsID = id;
            return View();
        }
        //操作详情页GET数据
        [IgnoreRightFilter]
        public async Task<IActionResult> GETdetails(string id, OperateLogFilters filters)
        {
            var model = await _dataLogService.FindAsyncKey(id, filters);

            return Json(model);
        }

        /// <summary>
        /// 操作详细页
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [DisplayName("操作日志-详情明细")]
        [Description("操作日志-详情明细")]
        public async Task<IActionResult> detailed(string id)
        {
            ViewBag.detailedID = id;
            return View();
        }
        //操作详细页GET数据/操作详细记录页GET数据
        [IgnoreRightFilter]
        [DisplayName("操作日志-详情明细")]
        [Description("操作日志-详情明细")]
        public async Task<IActionResult> GETdetailed(string id, OperateLogFilters filters)
        {
            var model = await _dataLogItemService.FindAsyncKey(id, filters);

            return Json(model);
        }

        //_________________________日志管理_________________________________
        /// <summary>
        /// 日志管理-首页
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [DisplayName("日志管理-首页")]
        [Description("日志管理-首页")]
        public IActionResult Log_Administration()
        {

            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [DisplayName("日志管理-首页")]
        [Description("日志管理-首页")]
        public async Task<IActionResult> GetListWithPager_Administration(FunctionFilters filters)
        {
            var result = await _FunctionService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 编辑-页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [DisplayName("日志管理-编辑")]
        [Description("日志管理-编辑")]
        public async Task<IActionResult> Edit_Administration(string id)
        {
            var dto = await _FunctionService.FindAsync(id);
            var model = _mapper.Map<FunctionDto, FunctionDto>(dto);
            return View(model);

        }
        /// <summary>
        /// 编辑-操作
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Description("日志管理-编辑")]
        public async Task<IActionResult> Edit(FunctionDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _FunctionService.UpdateAsync(dto);
                if (result)
                    return RedirectToAction("Log_Administration");
            }
            return View(dto);
        }


    }
}