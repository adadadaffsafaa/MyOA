using AutoMapper;
using JC.Core.Data.Entity.XJData;
using JC.Core.Interfaces.XJData;
using JC.Core.Models.Filters.XJData;
using JC.Core.Models.XJData;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Data;
using JC.Core.Infrastructure.Extentions;
using JC.CoreInterfaces;
using JC.Core.Web.Filters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Cors;

namespace JC.Core.Web.Controllers.XJData
{
    /// <summary>
    /// 车辆巡检设置异常时间-控制器
    /// </summary>
    [Description("车辆巡检设置异常间隔时间控制器")]

    //[EnableCors("any")]//启用跨域
    //[Route("api/[controller]")]
    //[ApiController]
    public class CarXJAbnormalTimeController : Controller
    {
        private readonly ICarXJAbnormalTimeService _CarXJAbnormalTimeService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private readonly MySQLContext _context;
        public CarXJAbnormalTimeController(ICarXJAbnormalTimeService _CarXJAbnormalTimeSvc, IMapper mapper, IUserService userSvc, MySQLContext context)
        {
            _CarXJAbnormalTimeService = _CarXJAbnormalTimeSvc;
            _mapper = mapper;
            _userService = userSvc;
            _context = context;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("车辆巡检设置异常时间-首页")]
        //[IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "CarXJAbnormalTime", "SelectCarXJAbnormalTime");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "CarXJAbnormalTime", "Edit");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Edit = Edit;

            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("车辆巡检设置异常时间-分页搜索列表")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetListWithPager(CarXJAbnormalTimeFilters filters)
        {
            var result = await _CarXJAbnormalTimeService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("车辆巡检设置异常时间-添加页面")]
        public IActionResult Add()
        {
            return View(new CarXJAbnormalTimeAddDto());
        }

        /// <summary>
        /// 添加:操作
        /// </summary>
        /// <returns></returns>
        [Description("车辆巡检设置异常时间-添加操作")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [HttpPost]
        public async Task<IActionResult> Add(CarXJAbnormalTimeAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _CarXJAbnormalTimeService.AddAsync(dto);

                return RedirectToAction("Index", "CloseWindows");

            }
            return View(dto);
        }

        /// <summary>
        /// 编辑-页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("车辆巡检设置异常时间-编辑页面")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> Edit(string id)
        {
            //查表数据
            var dto = await _CarXJAbnormalTimeService.FindAsync(id);
            var model = _mapper.Map<CarXJAbnormalTimeDto, CarXJAbnormalTimeUpdateDto>(dto);

            return View(model);
        }

        /// <summary>
        /// 编辑-实现更新
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Description("车辆巡检设置异常时间-更新操作")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CarXJAbnormalTimeUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _CarXJAbnormalTimeService.UpdateAsync(dto);
                //if (result)
                //{
                //    return RedirectToAction("Index");
                //}
                return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }

        /// <summary>
        /// 查询表中是否存在数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> verify()
        {
            var query = _context.CarXJAbnormalTime.Where(item => !item.IsDeleted).ToList();
            var query_Count = query.Count();
            return Json(query_Count);
        }


    }
}
