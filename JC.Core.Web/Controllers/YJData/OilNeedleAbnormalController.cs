using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Models.YjCar;
using JC.Core.Models.Filters.YjCar;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Web.Filters;
using JC.Core.Interfaces.YJData;
using JC.CoreInterfaces;

namespace JC.Core.Web.YjCar.Controllers
{
    /// <summary>
    /// 油针异常
    /// </summary>
    [Authorize]
    public class OilNeedleAbnormalController : Controller
    {
        private readonly IOilAbnormalService _oilabnService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public OilNeedleAbnormalController(IOilAbnormalService oilabnSvc, IMapper mapper, IUserService userSvc)
        {
            _oilabnService = oilabnSvc;
            _mapper = mapper;
            _userService = userSvc;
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
        /// 油针故障历史
        /// </summary>
        /// <returns></returns>
        public IActionResult History()
        {
            return View();
        }

        /// <summary>
        /// 油针坏
        /// </summary>
        /// <returns></returns>
        public IActionResult IndexBroken()
        {
            var userid = User.Identity.GetLoginUserId();
            //添加按钮
            var recordurl = string.Format("/{0}/{1}", "OilNeedleAbnormal", "btnAdd");
            var btnAdd = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.AddOilNeedleBrokenCar = btnAdd;

            return View();
        }

        /// <summary>
        /// 添加油针坏车辆信息
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult AddOilNeedleBrokenCar()
        {
            OilAbnormalDto dto = new OilAbnormalDto();
            return View(dto);
        }

        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [IgnoreRightFilter]
        public async Task<IActionResult> AddOilNeedleBrokenCar(OilAbnormalDto dto)
        {
            var userid = User.Identity.GetLoginUserId();
            var result = await _oilabnService.AddOilNeedleBrokenCar(dto, userid);
            if (result.IsNotBlank())
                return Json(result);
            return View(dto);
        }

        /// <summary>
        /// 油针故障历史
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _oilabnService.FindHistoryAsync(id);
            dto.Typestring = dto.Type=="1"?"0Ω":dto.Type=="2"?"车跑直线":"";
            @ViewBag.Longitude = dto.Longitude;
            @ViewBag.Latitude = dto.Latitude;
            return View(dto);
        }


        /// <summary>
        /// 油针故障处理
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Handle(string id)
        {
            var dto = await _oilabnService.FindAsyncAll(id);
            //当前登录人ID
            var userid = User.Identity.GetLoginUserId();
            ViewBag.UserID = userid;
            //var model = _mapper.Map<OilAbnormalDto, CarAbnormalUpdateDto>(dto);
            if (null != dto)
            {
                ViewBag.EditID = dto.Id;//删除用的ID
                ViewBag.IscarAbnormal = dto.IscarAbnormal;
                dto.Reply = "";
            }
            
            return View(dto);
        }

        /// <summary>
        /// 添加油针故障
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> AddHandle(/*string id*/)
        {
            //var dto = await _oilabnService.FindAsyncAll(id);
            ////var model = _mapper.Map<OilAbnormalDto, CarAbnormalUpdateDto>(dto);

            ////当前登录人ID
            //var userid = User.Identity.GetLoginUserId();
            //ViewBag.UserID = userid;
            //ViewBag.EditID = dto.Id;//删除用的ID
            //ViewBag.IscarAbnormal = dto.IscarAbnormal;
            //dto.Reply = "";
            OilAbnormalDto dto = new OilAbnormalDto();
            return View(dto);
        }


        /// <summary>
        /// 通过接口获取车辆信息
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> Getcarinfo(string val)
        {
            var dto = await _oilabnService.Getcarinfo(val);
            return Json(dto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _oilabnService.FindAsync(id);
            //var model = _mapper.Map<OilAbnormalEntity, OilAbnormalDto>(dto);
            return View(dto);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Handle(OilAbnormalDto dto)
        {
            if (ModelState.IsValid || dto.IsHandlestring == "否")
            {
                var userid = User.Identity.GetLoginUserId();
                //ViewBag.UserID = userid;
                if (dto != null) { dto.UserID = userid; }
                dto.IscarAbnormal = 1;
                
                var result = await _oilabnService.NeedleHandleAsync(dto);
                if (result)
                    return RedirectToAction("Index", "CloseWindows");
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
        public async Task<IActionResult> Edit(YjCarUpdateDto dto)
        {
            //if (ModelState.IsValid)
            //{
            //    var result = await _oilabnService.UpdateAsync(dto);
            //    if (result)
            //        return RedirectToAction("Index");
            //}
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
                result.flag = await _oilabnService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(YjCarFilters filters)
        {
            var result = await _oilabnService.SearchAsyncneedle(filters);
            return Json(result);
        }


        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> Export(YjCarFilters filters)
        {

            var result = await _oilabnService.ExportAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetHistoryListWithPager(YjCarFilters filters)
        {
            var result = await _oilabnService.SearchHistoryAsyncneedle(filters);
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetBrokenListWithPager(YjCarFilters filters)
        {
            var result = await _oilabnService.SearchBrokenAsyncneedle(filters);
            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(YjCarFilters filter)
        {
            var data = await _oilabnService.oilneedleImportExcel(filter);

            return Json(data);
        }

    }
}