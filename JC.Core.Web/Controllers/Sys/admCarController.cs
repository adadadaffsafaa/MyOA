using AutoMapper;
using JC.Core.Interfaces.Sys;
using JC.Core.Models.Filters.Sys;
using JC.Core.Models.Sys;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using JC.CoreInterfaces;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using JC.Core.Data;

namespace JC.Core.Web.Controllers.Sys
{
    /// <summary>
    /// 微信车辆审核
    /// </summary>
    [IgnoreRightFilter]
    public class admCarController : Controller
    {
        private readonly IadmCarService _admCarService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private readonly MySQLContext _context;
        public admCarController(IadmCarService _admCarSvc, IMapper mapper, IUserService userSvc, MySQLContext context)
        {
            _admCarService = _admCarSvc;
            _mapper = mapper;
            _userService = userSvc;
            _context = context;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("车辆审核-首页")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public IActionResult Index()
        {

            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [EnableCors("any")]
        [Description("车辆审核-分页搜索列表")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetListWithPager(admCarFilters filters)
        {
            if (filters.page == 0)
            {
                filters.page = 1;
            }
            if (filters.rows == 0)
            {
                filters.rows = 300;
            }
            var result = await _admCarService.SearchAsync(filters);
            return Json(result);
        }

        

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        public IActionResult Add()
        {
            return View(new admCarAddDto());
        }


        /// <summary>
        /// 添加:操作
        /// </summary>
        /// <returns></returns>
        [EnableCors("any")]
        [Description("车辆审核-添加操作")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [HttpPost]
        public async Task<IActionResult> Add(admCarAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _admCarService.AddAsync(dto);

                return Json(new {result=true,info="增加成功",id=result});

            }
            return Json(new { result = false, info = "增加失败" });
        }

        /// <summary>
        /// 添加:操作
        /// </summary>
        /// <returns></returns>
        [EnableCors("any")]
        [Description("车辆审核-添加操作")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [HttpPost]
        public async Task<IActionResult> WXAdd(admCarAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _admCarService.AddAsync(dto).ConfigureAwait(true);

                return Json(new { result = true, info = "增加成功", id = result });

            }
            return Json(new { result = false, info = "增加失败" });
        }

        /// <summary>
        /// 编辑-页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("车辆审核-编辑页面")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> Edit(string id)
        {
            //查表数据
            var dto = await _admCarService.FindAsync(id);
            var model = _mapper.Map<admCarDto, admCarUpdateDto>(dto);

            return View(model);
        }

        /// <summary>
        /// 编辑-实现更新
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Description("车辆审核-更新操作")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(admCarUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _admCarService.UpdateAsync(dto);
                //if (result)
                //{
                //    return RedirectToAction("Index");
                //}
                return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑-根据id
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Description("车辆审核-根据id更新操作")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> GetIDUpdateEdit(string id)
        {

            var result = await _admCarService.UpdateAsync_UpdateId(id);

            return Json(result);
        }

        /// <summary>
        /// 根据id删除：车辆审核
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [EnableCors("any")]
        [Description("车辆审核-删除操作")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                //进入删除逻辑
                //进行删除操作
                result.flag = await _admCarService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 根据id删除：车辆审核
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [EnableCors("any")]
        [Description("车辆审核-删除操作")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [HttpPost]
        public async Task<IActionResult> WXDelete(string id)
        {
            var result = new JsonResultModel<bool>();
            var entities = _context.admCar.Where(item => item.Id==id);
            entities.ForEach(item => item.IsDeleted = true);
            result.flag= await _context.SaveChangesAsync().ConfigureAwait(true) > 0;

            return Json(result);
        }

        /// <summary>
        /// 根据关键字获取数据列表
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetWXNameTypeListWithKeywords(admCarFilters filters)
        {
            filters.page = 1;
            filters.rows = 10;
            var result = await _admCarService.SearchAsync_WXName(filters);
            return Json(new { value = result.rows });
        }

    }
}
