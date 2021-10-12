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
using JC.CoreInterfaces;

namespace JC.Core.Web.XJData.Controllers
{
    /// <summary>
    /// 历史维护跟进
    /// </summary>
    [Description("历史维护跟进控制器")]
    [Authorize]
    public class HistoryMaintainDataController : Controller
    {
        private readonly IHistoryMaintainDataService _historymaintaindataService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public HistoryMaintainDataController(IHistoryMaintainDataService historymaintaindataSvc, IMapper mapper, IUserService userSvc)
        {
            _historymaintaindataService = historymaintaindataSvc;
            _mapper = mapper;
            _userService = userSvc;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("历史维护跟进-首页")]
        public IActionResult Index()
        {

            //2020-6-8权限：查看、处理、操作记录若没有权限，则不用显示此列
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "HistoryMaintainData", "Select");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "HistoryMaintainData", "Process");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Edit = Edit;

            //操作记录
            var recordurl2 = string.Format("/{0}/{1}", "HistoryMaintainData", "HistoryMaintainData_DataLog");
            var DataLog = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.DataLog = DataLog;

            return View();
           
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("历史维护跟进-添加页面")]
        public IActionResult Add()
        {
            return View(new HistoryMaintainDataAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("历史维护跟进-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _historymaintaindataService.FindAsync(id);
            var model = _mapper.Map<HistoryMaintainDataDto, HistoryMaintainDataUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("历史维护跟进-添加操作")]
        public async Task<IActionResult> Add(HistoryMaintainDataAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _historymaintaindataService.AddAsync(dto);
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
        [Description("历史维护跟进-编辑操作")]
        public async Task<IActionResult> Edit(HistoryMaintainDataUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _historymaintaindataService.UpdateAsync(dto);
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
        [Description("历史维护跟进-删除操作")]
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _historymaintaindataService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("历史维护跟进-列表数据")]
        public async Task<IActionResult> GetListWithPager(HistoryMaintainDataFilters filters)
        {
            var result = await _historymaintaindataService.SearchAsync(filters);
            return Json(result);
        }


        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("历史维护跟进-查看页面")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _historymaintaindataService.FindAsync(id);
            //var model = _mapper.Map<HistoryMaintainDataDto, HistoryMaintainDataUpdateDto>(dto);
            return View(dto);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(HistoryMaintainDataFilters filter)
        {
            var data = await _historymaintaindataService.ImportExcel(filter);

            return Json(data);
        }
    }
}