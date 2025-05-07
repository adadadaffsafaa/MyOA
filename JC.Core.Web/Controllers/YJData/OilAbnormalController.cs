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
using System.Text;

namespace JC.Core.Web.YjCar.Controllers
{
    /// <summary>
    /// YjCar
    /// </summary>
    [Authorize]
    public class OilAbnormalController : Controller
    {
        private readonly IOilAbnormalService _oilabnService;
        private readonly IMapper _mapper;

        public OilAbnormalController(IOilAbnormalService oilabnSvc, IMapper mapper)
        {
            _oilabnService = oilabnSvc;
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
        /// 油量异常历史
        /// </summary>
        /// <returns></returns>
        public IActionResult History()
        {
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> Curve(string id,string carNum)
        {
            if (carNum!=null)
            {
                @ViewBag.CarNum = carNum;
                @ViewBag.SimId = id;

            }
            else
            {
                var dto = await _oilabnService.FindAsync(id);
                @ViewBag.CarNum = dto.CarNum;
                @ViewBag.SimId = dto.SimId;
                @ViewBag.StartTime = dto.StartTime.ToString("yyyy-MM-dd") + "T00:00:00";
                @ViewBag.EndTime = dto.EndTime.ToString("yyyy-MM-dd") + "T23:59:59";
                @ViewBag.YCStartTime = dto.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
                @ViewBag.YCEndTime = dto.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
                if (dto.Type == "1")
                {
                    @ViewBag.Type = "0Ω";
                } else if (dto.Type == "2")
                {
                    @ViewBag.Type = "车跑直线";
                }
                else if (dto.Type == "3")
                {
                    @ViewBag.Type = "油量异常下降";
                }
                else if (dto.Type == "5")
                {
                    @ViewBag.Type = "曲线凌乱";
                }
                @ViewBag.AbnormalDuration = (dto.EndTime - dto.StartTime).Days.ToString() + "天"
                    + (dto.EndTime - dto.StartTime).Hours.ToString() + "小时"
                    + (dto.EndTime - dto.StartTime).Minutes.ToString() + "分钟";
                
                @ViewBag.OilUnusual = dto.OilUnusual;
            }
           
            //@ViewBag.Startime = DateTime.Now.ToString("yyyy-MM-dd") + "T00:00:00";
            //@ViewBag.Endtime = DateTime.Now.ToString("yyyy-MM-dd") + "T23:59:59";
            return View();
        }


        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Handle(string id)
        {
            var dto = await _oilabnService.FindAsync(id);
            dto.Reply = "";
            var userid = User.Identity.GetLoginUserId();
            @ViewBag.Longitude = dto.Longitude;
            @ViewBag.Latitude = dto.Latitude;
            ViewBag.UserID = userid;
            ViewBag.EditID = dto.Id;//删除用的ID
            ViewBag.IscarAbnormal = dto.IscarAbnormal;
            return View(dto);
        }

        /// <summary>
        /// 添加油量异常历史
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> AddHistory(string id)
        {
            OilAbnormalDto dto = new OilAbnormalDto();
            return View(dto);
        }

        /// <summary>
        /// 查看油量异常历史信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _oilabnService.FindHistoryAsync(id);
            @ViewBag.Longitude = dto.Longitude;
            @ViewBag.Latitude = dto.Latitude;
            return View(dto);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(YjCarAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _oilabnService.AddAsync(dto);
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddHistory(OilAbnormalDto dto)
        {
            var userid = User.Identity.GetLoginUserId();
            var result = await _oilabnService.AddHistory(dto,userid);
            if (result.IsNotBlank())
                return RedirectToAction("Index");
            return View(dto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Handle(OilAbnormalDto dto)
        {
            if (ModelState.IsValid)
            {
                var userid = User.Identity.GetLoginUserId();
                var result = await _oilabnService.HandleAsync(dto, userid);
                if (result)
                    return RedirectToAction("Index", "CloseWindows");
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
            var result = await _oilabnService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 油量异常历史页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetHistoryListWithPager(YjCarFilters filters)
        {
            var result = await _oilabnService.SearchHistoryAsync(filters);
            return Json(result);
        }


        /// 获取油检车辆数       
        [IgnoreRightFilter]
        public async Task<IActionResult> GetOilcarnum()
        {
            var carnum = await _oilabnService.GetOilcarnum();
            return Json(carnum);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<string> GetOilCurve(string q)
        {
            var JsonString = new StringBuilder();
            var modeldata = await _oilabnService.Findoilvel(q);
            if (modeldata.Rows.Count > 0)
            {
                //{ "jinJian": [{ "AREA": "选址阶段", "LANDNUM": 190 }, { "AREA": "用地阶段", "LANDNUM": 200 }, { "AREA": "设计方案", "LANDNUM": 310 }, { "AREA": "工程规划", "LANDNUM": 290 }, { "AREA": "施工许可", "LANDNUM": 260 }, { "AREA": "销售许可", "LANDNUM": 300 }, { "AREA": "规划验收", "LANDNUM": 320 }, { "AREA": "综合验收", "LANDNUM": 290 }, { "AREA": "档案验收", "LANDNUM": 280 }],
                //"banJie": [{ "AREA": "选址阶段", "LANDNUM": 100 }, { "AREA": "用地阶段", "LANDNUM": 120 }, { "AREA": "设计方案", "LANDNUM": 140 }, { "AREA": "工程规划", "LANDNUM": 160 }, { "AREA": "施工许可", "LANDNUM": 180 }, { "AREA": "销售许可", "LANDNUM": 200 }, { "AREA": "规划验收", "LANDNUM": 220 }, { "AREA": "综合验收", "LANDNUM": 240 }, { "AREA": "档案验收", "LANDNUM": 250 }] }
                var velocity = "velocity";
                var oilquantity = "oilquantity";
                var AREA = "AREA";
                var LANDNUM = "LANDNUM";
                JsonString.AppendLine("{");
                JsonString.Append("\"");
                JsonString.Append(velocity);
                JsonString.Append("\":[");
                var data = new object();
                for (int i = 0; i < modeldata.Rows.Count; i++)
                {
                    JsonString.Append("{");
                    JsonString.Append("\"");
                    JsonString.Append(AREA);
                    JsonString.Append("\":\"");
                    JsonString.Append(modeldata.Rows[i]["Time"].ToString());
                    JsonString.Append("\",\"");
                    JsonString.Append(LANDNUM);
                    JsonString.Append("\":");
                    JsonString.Append(decimal.Parse(modeldata.Rows[i]["GVelocity"].ToString()) / 10);
                    if (i == modeldata.Rows.Count - 1)
                    {
                        JsonString.Append("}],");
                    }
                    else
                    {
                        JsonString.Append("},");
                    }
                }

                JsonString.Append("\"");
                JsonString.Append(oilquantity);
                JsonString.Append("\":[");
                for (int i = 0; i < modeldata.Rows.Count; i++)
                {
                    JsonString.Append("{");
                    JsonString.Append("\"");
                    JsonString.Append(AREA);
                    JsonString.Append("\":\"");
                    JsonString.Append(modeldata.Rows[i]["Time"].ToString());
                    JsonString.Append("\",\"");
                    JsonString.Append(LANDNUM);
                    JsonString.Append("\":");
                    JsonString.Append(decimal.Parse(modeldata.Rows[i]["Oil"].ToString()) / 10);
                    if (i == modeldata.Rows.Count - 1)
                    {
                        JsonString.Append("}]}");
                    }
                    else
                    {
                        JsonString.Append("},");
                    }
                }
            }

            return JsonString.ToString();
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(YjCarFilters filter)
        {
            var data = await _oilabnService.oilImportExcel(filter);

            return Json(data);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> oilAbnoemalImportExcel(YjCarFilters filter)
        {
            var result = await _oilabnService.oilAbnoemalImportExcel(filter);

            if (result.Contains("导出成功"))
            {
                var usl = result.Replace("导出成功", "");
                return Json(new { success = true, fileUrl = usl });
            }
            else
            {
                return Json(new { success = false, message = result });
            }
        }
    }
}