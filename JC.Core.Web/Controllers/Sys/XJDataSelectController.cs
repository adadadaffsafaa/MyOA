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
using System.ComponentModel;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 历史巡检数据
    /// </summary>
    [Authorize]
    public class XJDataSelectController : Controller
    {
        private readonly IXJDataSelectService _xjdataselectService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public XJDataSelectController(IXJDataSelectService xjdataselectService, IMapper mapper, IUserService userSvc)
        {
            _xjdataselectService = xjdataselectService;
            _mapper = mapper;
            _userService = userSvc;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            //2020-6-8权限：查看、处理、操作记录若没有权限，则不用显示此列
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "XJDataSelect", "Select");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;


            //操作记录
            var recordurl2 = string.Format("/{0}/{1}", "XJDataSelect", "XJDataSelect_DataLog");
            var DataLog = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.DataLog = DataLog;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(XJDataSelectFilters filters)
        {
            var result = await _xjdataselectService.SearchAsync(filters);           
            return Json(result);
        }

        /// <summary>
        /// 查看巡检车辆数据____________________________________
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("查看-巡检车辆数据")]
        public IActionResult SelectSum(string id)
        {
            ViewBag.XJDataID = id;
            return View();
        }

        /// <summary>
        /// 查看历史巡检数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _xjdataselectService.FindAsync(id);
            if (dto.AbnormalTime.Length != 0)
            {
                DateTime  aa = DateTime.Parse(dto.AbnormalTime);
                TimeSpan span = DateTime.Now.Subtract(aa);


                ViewBag.day = span.Days;//天
                ViewBag.hour = span.Hours;//时
                ViewBag.minutes = span.Minutes;//分
            }
            else
            {
                ViewBag.day = "0";//天
                ViewBag.hour = "0";//时
                ViewBag.minutes = "0";//分

            }

            return View(dto);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(XJDataSelectFilters filter)
        {
            var data = await _xjdataselectService.ImportExcel(filter);

            return Json(data);
        }

    }
}