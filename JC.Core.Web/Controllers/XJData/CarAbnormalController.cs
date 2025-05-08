using AutoMapper;
using JC.Core.Interfaces.XJData;
using JC.Core.Models.Filters.XJData;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Data;
using JC.CoreInterfaces;
using JC.Core.Web.Filters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Cors;
using Microsoft.EntityFrameworkCore;
using JC.Core.Interfaces.Sys;
using JC.Core.Web.Models;
using Newtonsoft.Json;

namespace JC.Core.Web.Controllers.XJData
{
    /// <summary>
    /// 账号下车队的异常车辆-控制器
    /// </summary>
    [Description("巡检正常异常车辆控制器")]

    //在Configure中是最全局配置，配置后所有的Controller都支持
    //[EnableCors("any")]//跨域
    //[Route("api/[controller]")]
    //[ApiController]

    public class CarAbnormalController : Controller
    {
        private readonly ICarAbnormalService _CarAbnormalService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private readonly MySQLContext _context;
        private readonly ISysService _sysService;
        public CarAbnormalController(ICarAbnormalService _CarAbnormalSvc, IMapper mapper, IUserService userSvc, MySQLContext context, ISysService sysService)
        {
            _CarAbnormalService = _CarAbnormalSvc;
            _mapper = mapper;
            _userService = userSvc;
            _context = context;
            _sysService = sysService;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("账号下车队的车辆-首页")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public IActionResult Index(string ID)
        {
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "CarAbnormal", "SelectCarAbnormal");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "CarAbnormal", "Edit");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Edit = Edit;

            //无异常登记
            var recordurl2 = string.Format("/{0}/{1}", "CarAbnormal", "normalRegister");
            var NormalRegister = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.NormalRegister = NormalRegister;

            ViewBag.XJDataID = ID;

            return View();
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("账号下车队的异常车辆-首页")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public IActionResult SelectCarAbnormal(string ID)
        {

            ViewBag.XJDataID = ID;

            return View();
        }

        /// <summary>
        /// 登记历史巡检正常车辆
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("巡检数据-登记历史巡检正常车辆")]
        public async Task<bool> GetIDAddToHistoryXJNormal(string id)
        {
            var userid = User.Identity.GetLoginUserId();
            if (!string.IsNullOrEmpty(id))
            {
                var result = await _CarAbnormalService.AddToHistoryXJNormal(id, userid);
                return result;
            }
            return false;
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("账号下车队的所有车辆-分页搜索列表")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetListWithPager(string id, CarAbnormalFilters filters)
        {

            var result = await _CarAbnormalService.SearchAsync(id, filters);
            foreach (var item in result.rows)
            {
                if (item.AbnormalDate != null)
                {
                    TimeSpan span = DateTime.Now.Subtract(item.AbnormalDate.Value);


                    item.AbnormalDurationString = span.Days + "天" + span.Hours + "时" + span.Minutes + "分";
                }
                else
                {
                    item.AbnormalDurationString = 0 + "天" + 0 + "时" + 0 + "分";

                }

                //优化界面只显示一条最新跟进_______________________
                if (item.FollowUp != null && item.FollowUp != "")
                {
                    string[] strArr_FollowUp = item.FollowUp.Split("\r\n");
                    var strArray = strArr_FollowUp.Where(s => !string.IsNullOrEmpty(s)).ToArray();//去掉最后一个空元素
                    int length = strArray.Length;
                    string str = strArray[length - 1];
                    //将分割好的值赋值
                    item.FollowUp = str;
                }
                //_________________________________________________

            }
            return Json(result);
        }

        /// <summary>
        /// 查询车队下的异常车辆
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("账号下车队的异常车辆-分页搜索列表")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetCarAbnormalListWithPager(string id, CarAbnormalFilters filters)
        {
            var result = await _CarAbnormalService.SearchAsync_CarAbnormal(id, filters);
            foreach (var item in result.rows)
            {
                if (item.AbnormalDate != null)
                {
                    TimeSpan span = DateTime.Now.Subtract(item.AbnormalDate.Value);


                    item.AbnormalDurationString = span.Days + "天" + span.Hours + "时" + span.Minutes + "分";
                }
                else
                {
                    item.AbnormalDurationString = 0 + "天" + 0 + "时" + 0 + "分";

                }

                if (item.FollowUp != null && item.FollowUp != "")
                {
                    string[] strArr_FollowUp = item.FollowUp.Split("\r\n");
                    var strArray = strArr_FollowUp.Where(s => !string.IsNullOrEmpty(s)).ToArray();//去掉最后一个空元素
                    int length = strArray.Length;
                    string str = strArray[length - 1];
                    //将分割好的值赋值
                    item.FollowUp = str;
                    //_________________________________________________

                }

            }


            return Json(result);
        }

        /// <summary>
        /// 异常车辆状态栏的数据来源
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCount(string id)
        {
            var query = _context.XJData.Where(item => !item.IsDeleted && item.Id == id);

            //通过账号去查巡检用户信息
            var query_XJUser = _context.XJUser.Where(item => !item.IsDeleted && item.CBLAccount == query.FirstOrDefault().LoginName);

            //通过车队名称查车队信息
            var query_MotorCadeInfo = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.MotorCadeName == query.FirstOrDefault().MotorCadeName);

            List<string> XJDataList = new List<string>();
            XJDataList.Add(Convert.ToDateTime(query.FirstOrDefault().XJDate).ToString("yyyy-MM-dd HH:mm:ss"));
            XJDataList.Add(query.FirstOrDefault().LoginName);
            XJDataList.Add(query.FirstOrDefault().CostomerName);
            XJDataList.Add(query.FirstOrDefault().MotorCadeName);
            XJDataList.Add(query.FirstOrDefault().Area);
            XJDataList.Add(query_MotorCadeInfo.FirstOrDefault().MotorCadeTel);
            XJDataList.Add(query_XJUser.FirstOrDefault().BossTel);//老板
            XJDataList.Add(query.FirstOrDefault().Business);//业务
            return Json(XJDataList);
        }

        /// <summary>
        /// 取到异常间隔时间表的“单位”
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [HttpGet]
        public async Task<IActionResult> GetTimeUnit()
        {
            var query = _context.CarXJAbnormalTime.Where(item => !item.IsDeleted);

            return Json(query.FirstOrDefault().Company);
        }

        /// <summary>
        /// 同步报警统计
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [HttpPost]
        public async Task<IActionResult> UpdateTerminalsAlarmTypeCount()
        {
            var result = new JsonResultModel<bool>();
            try
            {
                var cars = await _context.CarAbnormal.ToListAsync();

                foreach (var item in cars)
                {
                    // 初始化计数器
                    item.csNum = 0;
                    item.plNum = 0;
                    // 获取报警统计
                    // 获取报警统计（返回的是JSON字符串）
                    var jsonResponse = await _sysService.GetTerminalsAlarmTypeCount(item.SimID);

                    AlarmResponse alarmData = new AlarmResponse();
                    // 在反序列化时增加错误处理
                    try
                    {
                        alarmData = JsonConvert.DeserializeObject<AlarmResponse>(jsonResponse);
                    }
                    catch (JsonException jex)
                    {
                        continue; // 跳过当前车辆处理
                    }

                    // 验证数据结构
                    if (alarmData?.response?.data != null)
                    {
                        foreach (var alarm in alarmData.response.data)
                        {
                            switch (alarm.ALARM)
                            {
                                case "2":  // 超速报警
                                    item.csNum = alarm.Total;
                                    break;
                                case "15": // 疲劳预警
                                    item.plNum = alarm.Total;
                                    break;
                            }
                        }
                    }
                }

                var updateCount = await _context.SaveChangesAsync();
                result.flag = updateCount > 0;
                result.msg = result.flag ? "同步成功" : "无数据更新";
            }
            catch (Exception ex)
            {
                result.flag = false;
                result.msg = $"同步失败：{ex.Message}";
            }
            return Json(result);
        }
    }

    /// <summary>
    /// 报警响应数据结构
    /// </summary>
    public class AlarmResponse
    {
        public ResponseData response { get; set; }
    }

    public class ResponseData
    {
        public List<AlarmItem> data { get; set; }
    }

    public class AlarmItem
    {
        public string ALARM { get; set; }
        public int Total { get; set; }
    }
}
