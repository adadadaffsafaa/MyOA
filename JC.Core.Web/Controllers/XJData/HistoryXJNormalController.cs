using AutoMapper;
using JC.Core.Interfaces.Sys;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.XJData
{
    public class HistoryXJNormalController : Controller
    {
        private readonly IHistoryXJNormalService _historyXJNormalService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public HistoryXJNormalController(IHistoryXJNormalService historyXJNormalService, IMapper mapper, IUserService userSvc)
        {
            _historyXJNormalService = historyXJNormalService;
            _mapper = mapper;
            _userService = userSvc;
        }
        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("维护单异常记录-首页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "HistoryXJNormal", "Select");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            var recordurl1 = string.Format("/{0}/{1}", "HistoryXJNormal", "Export");
            var Export = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Export = Export;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(HistoryXJNormalFilters filters)
        {
            var result = await _historyXJNormalService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ExportExcel(HistoryXJNormalFilters filter)
        {
            var data = await _historyXJNormalService.ExportExcel(filter);

            return Json(data);
        }
    }
}
