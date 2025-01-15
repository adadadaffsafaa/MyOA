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
using JC.Core.Models.BasicData;
using JC.Core.Interfaces.Sys;
using JC.Core.Data;
using JC.Core.Interfaces.XJData;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using JC.Core.Models.XJData;
using JC.Core.Data.Entity;
using JC.Core.Models.Filters.XJData;
using JC.Core.Data.Entity.XJData;
using System.Net;
using System.IO;
using System.Text;
using Nancy.Json;
using System.Diagnostics;
using JC.Core.Services.AppServices.Sys;
using log4net;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Infrastructure.CBLApiModels;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 巡检数据
    /// </summary>
    [Description("巡检数据控制器")]
    [Authorize]
    public class XJDataController : Controller
    {
        private readonly IXJDataService _xjdataService;
        private readonly ICarAbnormalService _CarAbnormalService;
        private readonly ITypeService _TypeService;

        private readonly IMapper _mapper;
        private readonly ISysService _SysService;//车百路接口调用
        private readonly MySQLContext _context;
        private readonly ICarAbnormalService _CarAbnormal;
        private readonly IHistoryContactsService _HistoryContactsService;
        private readonly IUserService _userService;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(XJDataController).Name);
        public XJDataController(ITypeService _TypeSvc, ICarAbnormalService CarAbnormalService, IXJDataService xjdataService, IMapper mapper, ISysService SysService, MySQLContext context, ICarAbnormalService CarAbnormal, IHistoryContactsService HistoryContactsService, IUserService userService)
        {
            _TypeService = _TypeSvc;
            _xjdataService = xjdataService;
            _mapper = mapper;
            _SysService = SysService;
            _context = context;
            _CarAbnormal = CarAbnormal;
            _CarAbnormalService = CarAbnormalService;
            _HistoryContactsService = HistoryContactsService;
            _userService = userService;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("巡检数据-首页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var recordurl = string.Format("/{0}/{1}", "XJData", "btnInpor");
            var ImportExcel = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.ImportExcel = ImportExcel;

            return View();
        }

        /// <summary>
        /// 分组车队
        /// </summary>
        /// <returns></returns>
        [Description("根据巡检账号分组显示-首页")]
        public IActionResult Index_XJDataGroupBy(string id)
        {
            var userid = User.Identity.GetLoginUserId();
            //无异常登记
            var recordurl2 = string.Format("/{0}/{1}", "XJData", "normalRegister");
            var NormalRegister = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.NormalRegister = NormalRegister;

            ViewBag.XJDataID = id;
            return View();
        }


        public async Task<IActionResult> ChangeArea()
        {
            return View();
        }


        public async Task<IActionResult> ChangeAreaEdit(string Value)
        {
            // 使用 Cookie 存放前端传来的值 
            if (Value != null)
            {
                Response.Cookies.Append("XJAreaNameVar", Value);
            }
            else
            {
                Response.Cookies.Append("XJAreaNameVar", null);
            }

            return Json(Value);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        //public IActionResult Add()
        //{
        //    return View(new XJUserAddDto());
        //}


        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("巡检数据-处理异常车辆")]
        public async Task<IActionResult> Process(string id)
        {
            var dto = await _CarAbnormal.FindAsync(id);

            //_________处理巡检记录和维护记录显示优化_________
            //if (dto.FollowUp != null && dto.FollowUp != "")
            //{
            //    string[] strArr_FollowUp = dto.FollowUp.Split("\r\n");
            //    var strArray = strArr_FollowUp.Where(s => !string.IsNullOrEmpty(s)).ToArray();//去掉最后一个空元素
            //    int length = strArray.Length;
            //    string str = strArray[length - 1];//最新一条
            //    string str2 = strArray[length - 2];//最新第二条
            //    string str3 = strArray[length - 3];//最新第三条
            //    //将分割好的值赋值
            //    dto.QThreemaintainText = str + "\r\n" + str2 + "\r\n" + str3;
            //}
            //________________________________________________

            var model = _mapper.Map<CarAbnormalDto, CarAbnormalUpdateDto>(dto);
            //      var model = _mapper.Map<UserDto, UserUpdateDto>(dto);
            //var xjcardata = new XJCarDataDto
            //{
            //    Id = "00d5aa4ef36c4a06879851775cbe71df",
            //    LoginName = "hksstwl",
            //    Area = "洋浦",
            //    MotorCadeName = "海口速速通洋浦",
            //    MotorCadeTel = "董18876994560",
            //    BossTel = "陈总18876994560",
            //    Bussiness = "李小毛",
            //    CarNum = "琼A6J234",
            //    //       DriverTel = "董18876994560",
            //    NormalFlg = "是",
            //    AbnormalType = "不在线",
            //    AbnormalTime = "2019-10-05 12:00:00",
            //    AbnormalDate = "16天",
            //    FollowUp = "2019-06-05 10:12:00 车正常停-马静",
            //    Q3maintain = "1、2019-06-05 10:12:00 车正常停-马静；2、2019-06-05 10:12:00 车正常停-马静；3、2019-06-05 10:12:00 车正常停-马静",

            //    Remarks = "",
            //};

            //var model = _mapper.Map<XJCarDataDto, XJCarDataDto>(xjcardata);
            if (dto.AbnormalDate != null)
            {
                TimeSpan span = DateTime.Now.Subtract(dto.AbnormalDate.Value);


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

            //当前登录人ID
            var userid = User.Identity.GetLoginUserId();
            ViewBag.UserID = userid;
            ViewBag.EditID = model.Id;//删除用的ID
            model.Id = dto.IscarAbnormal == 1 ? model.Id : id;
            return View(model);
        }


        /// <summary>
        /// 查看处理处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("巡检数据-查看异常车辆处理")]
        public async Task<IActionResult> SelectProcess(string id)
        {
            var dto = await _CarAbnormal.FindAsync(id);

            if (dto.AbnormalDate != null)
            {
                TimeSpan span = DateTime.Now.Subtract(dto.AbnormalDate.Value);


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
            ViewBag.IscarAbnormal = dto.IscarAbnormal;

            ViewBag.EditID = dto.Id;//删除用的ID
            return View(dto);
        }



        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("巡检数据-处理异常车辆操作")]
        public async Task<IActionResult> Process(CarAbnormalUpdateDto dto)
        {

            var userid = User.Identity.GetLoginUserId();
            //ViewBag.UserID = userid;
            if (dto != null) { dto.UserID = userid; }

            if (ModelState.IsValid)
            {
                var result = await _CarAbnormal.UpdateAsync(dto);
                //if (result)
                //return RedirectToAction("Index");
                return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }


        /// <summary>
        /// 批量处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("巡检数据-批量处理异常车辆")]
        public async Task<IActionResult> AllProcess(string id)
        {
            var dto = await _CarAbnormal.FindAsyncAll(id);
            var model = _mapper.Map<CarAbnormalDto, CarAbnormalUpdateDto>(dto);

            //当前登录人ID
            var userid = User.Identity.GetLoginUserId();
            ViewBag.UserID = userid;
            ViewBag.EditID = model.Id;//删除用的ID
            return View(model);
        }

        /// <summary>
        /// 批量处理
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("巡检数据-批量处理异常车辆操作")]
        public async Task<IActionResult> AllProcess(CarAbnormalUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _CarAbnormal.UpdateAsyncAll(dto);
                if (result)
                    //return RedirectToAction("Index");
                    return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }

        /// <summary>
        /// 登记历史巡检正常车辆
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("巡检数据-登记历史巡检正常车辆")]
        public async Task<bool> GetIDAddToHistoryXJNormal_Account(string id)
        {
            var userid = User.Identity.GetLoginUserId();
            if (!string.IsNullOrEmpty(id))
            {
                var result = await _CarAbnormalService.AddToHistoryXJNormal_Account(id, userid);
                return result;
            }
            return false;
        }

        /// <summary>
        /// 查看位置-地图车辆位置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("巡检数据-查看车辆地图位置")]
        public async Task<IActionResult> Map(string TERMINALS_ID)
        {

            List<String> list = new List<string>();
            list.Add(TERMINALS_ID);
            //将集合转为Json格式
            String json = JsonConvert.SerializeObject(list);
            var rs_ZD = await _SysService.GetTerminalsInfo(TERMINALS_ID);
            JObject json_ZD = (JObject)JsonConvert.DeserializeObject(rs_ZD);
            var rs_ZDList = json_ZD["response"]["data"].ToList();
            foreach (var item in rs_ZDList)
            {
                var LONGITUDE = item["LONGITUDE"];//经度
                var LATITUDE = item["LATITUDE"];//纬度
                var DISPLAY_NAME = item["DISPLAY_NAME"];//车牌号
                var PLATE_COLOR = item["PLATE_COLOR"];//车牌颜色
                var SPEED_SATELLITE = item["SPEED_SATELLITE"];//卫星速度
                var SD = Convert.ToInt32(SPEED_SATELLITE);
                //var SPEED_SENSOR = item["SPEED_SENSOR"];//传感器速度
                //var CGQSD = Convert.ToInt32(SPEED_SATELLITE);

                var VOLTAGE = item["VOLTAGE"];//电压
                var MILEAGE = item["MILEAGE"];//里程
                var OIL = item["OIL"];//油量
                var LOCATION_TIME = item["LOCATION_TIME"];

                var IO_STATE = item["IO_STATE"];//正反转，if ((item.IO_STATE & 0x800) == 0x800) {sZhengFanZhuan = "反转";} else if ((item.IO_STATE & 0x1000) == 0x1000) {sZhengFanZhuan = "正转";}

                var ACC_CHANGE_TIME = item["ACC_CHANGE_TIME"];//ACC开时，点火续时：当前时间
                var ACCON_STATIC_FLAG = item["ACCON_STATIC_FLAG"];
                var ACCON_STATIC_TIME = item["ACCON_STATIC_TIME"];//静止续时：当前时间
                var STATE = item["STATE"];//不定位：STATE & 0x02 != 0x02 ，离线： STATE & 0x01 != 0x01

                var ACCState = "关";
                if ((Convert.ToInt64(STATE) & 1) == 1)
                {
                    ACCState = "开";
                }

                var GPSType = "定位";
                if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                {
                    GPSType = "不定位";
                }

                var CZState = "";
                if ((Convert.ToInt64(STATE) & 0x100) == 0x100)
                {
                    if ((Convert.ToInt64(STATE) & 0x200) == 0x200)
                        CZState = "满载";
                    else
                        CZState = "半载";
                }
                else
                {
                    if ((Convert.ToInt64(STATE) & 0x200) == 0x200)
                        CZState = "";
                    else
                        CZState = "空车";

                }

                var ZFZState = "停转";
                if ((Convert.ToInt32(IO_STATE) & 0x800) == 0x800)
                {
                    ZFZState = "正转";
                }
                else if ((Convert.ToInt32(IO_STATE) & 0x1000) == 0x1000)
                {
                    ZFZState = "反转";
                }

                //viewBag
                @ViewBag.Longitude = LONGITUDE;//.Substring(0,9);
                @ViewBag.Latitude = LATITUDE;//.Substring(0, 9);
                @ViewBag.Carnum = DISPLAY_NAME + "(" + PLATE_COLOR + ")";
                @ViewBag.GVelocity = SD;
                @ViewBag.VOLTAGE = VOLTAGE;
                @ViewBag.MILEAGE = MILEAGE;
                @ViewBag.OIL = OIL;
                @ViewBag.LOCATION_TIME = LOCATION_TIME;
                @ViewBag.GPSType = GPSType;
                @ViewBag.ZFZState = ZFZState;
                @ViewBag.ACCState = ACCState;
                @ViewBag.CZState = CZState;

            }
            return View();
        }

        /// <summary>
        /// 查看位置-地图车辆位置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("巡检数据-查看车辆地图位置")]
        public async Task<IActionResult> Track(string TERMINALS_ID)
        {
           
            @ViewBag.TERMINALS_ID = TERMINALS_ID;
            return View();
        }


        /// <summary>
        /// 获取经纬度数组
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [HttpPost]
        public async Task<IActionResult> GetTrackPoint(string terminalsid, string starttime, string endtime)
        {
            string rs_ZDXX = await _SysService.GetDataFrom(terminalsid);  //0304     ID=578不返回数据
            JObject json3 = (JObject)JsonConvert.DeserializeObject(rs_ZDXX);

            List<TrackDto> list = new List<TrackDto>();            
            //将集合转为Json格式
            String json = JsonConvert.SerializeObject(list);
            var rs_ZD = await _SysService.GetHistoryDataBySimID(json3["data"][0]["SIM_ID"].ToString(), starttime, endtime);
            JObject jObject = (JObject)JsonConvert.DeserializeObject(rs_ZD);

            var dataCount = Convert.ToInt32(jObject["dataCount"]);
            if (dataCount > 0)
            {

                var log = "";
                var lat = "";
                for (int i = 0; i < dataCount; i++)
                {
                    if (log != jObject["data"][i]["LONGITUDE"].ToString() || lat != jObject["data"][i]["LATITUDE"].ToString())
                    {
                        log = jObject["data"][i]["LONGITUDE"].ToString();
                        lat = jObject["data"][i]["LATITUDE"].ToString();
                        TrackDto dto = new TrackDto();
                        var translate = BMaptranslate(jObject["data"][i]["LATITUDE"].ToString(), jObject["data"][i]["LONGITUDE"].ToString());
                        if (translate != "获取失败") 
                        {
                            var arr = translate.ToString().Split(",");
                            dto.LONGITUDE = arr[0];
                            dto.LATITUDE = arr[1];
                            dto.DISPLAY_NAME = json3["data"][0]["DISPLAY_NAME"].ToString() + "(" + json3["data"][0]["PLATE_COLOR"].ToString() + ")";
                            dto.SPEED_SATELLITE = jObject["data"][i]["SPEED_SATELLITE"].ToString();
                            dto.VOLTAGE = jObject["data"][i]["VOLTAGE"].ToString();
                            dto.MILEAGE = jObject["data"][i]["MILEAGE"].ToString();
                            dto.LOCATION_TIME = jObject["data"][i]["LOCATION_TIME"].ToString();
                            dto.OIL = jObject["data"][i]["OIL"].ToString();
                            var STATE = jObject["data"][i]["STATE"].ToString();
                            dto.ACCState = "关";
                            if ((Convert.ToInt64(STATE) & 1) == 1)
                            {
                                dto.ACCState = "开";
                            }

                            dto.GPSType = "定位";
                            if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                            {
                                dto.GPSType = "不定位";
                            }

                            dto.CZState = "";
                            if ((Convert.ToInt64(STATE) & 0x100) == 0x100)
                            {
                                if ((Convert.ToInt64(STATE) & 0x200) == 0x200)
                                    dto.CZState = "满载";
                                else
                                    dto.CZState = "半载";
                            }
                            else
                            {
                                if ((Convert.ToInt64(STATE) & 0x200) == 0x200)
                                    dto.CZState = "";
                                else
                                    dto.CZState = "空车";

                            }
                            var IO_STATE = jObject["data"][i]["IO_STATE"].ToString();
                            dto.ZFZState = "停转";
                            if ((Convert.ToInt32(IO_STATE) & 0x800) == 0x800)
                            {
                                dto.ZFZState = "正转";
                            }
                            else if ((Convert.ToInt32(IO_STATE) & 0x1000) == 0x1000)
                            {
                                dto.ZFZState = "反转";
                            }
                            list.Add(dto);
                        }
                        
                    }
                    
                }                
            }
            return Json(list);
        }

        /// <summary>
        /// 变更车队联系人
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("车队-变更车队联系人页面")]
        public async Task<IActionResult> SetMotorCadeName(string id)
        {
            var queryt = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == id);
            var list = queryt.ToList();
            if (list.Count == 0)
            {
                var queryList_CarAbnormal = _context.CarAbnormal.Where(item => !item.IsDeleted && item.CarNum == id).ToList();
                queryt = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == queryList_CarAbnormal.FirstOrDefault().MotorCadeInfoId);
            }



            MotorCadeInfoDto dd = new MotorCadeInfoDto()
            {
                MotorCadeName = queryt.FirstOrDefault().MotorCadeName,
                MotorCadeTel = queryt.FirstOrDefault().MotorCadeTel,
                ReasonChange = "" /*queryt.FirstOrDefault().ReasonChange*/
            };
            var dto = _mapper.Map<MotorCadeInfoDto, MotorCadeInfoDto>(dd);
            return View(dto);
        }

        /// <summary>
        /// 变更车队联系人
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("车队-变更联系人操作")]
        public async Task<IActionResult> SetMotorCadeName(MotorCadeInfoDto dto)
        {
            //if (ModelState.IsValid)
            //{
            //    var result = await _CarAbnormal.UpdateAsync(dto);
            //    if (result)
            //        //return RedirectToAction("Index");
            //        return RedirectToAction("Index", "CloseWindows");
            //}
            //return View(dto);
            //var userid = User.Identity.GetLoginUserId();
            var username = User.Identity.GetLoginUserName();
            var Entity_MotorCadeInfo = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == dto.Id);
            var list = Entity_MotorCadeInfo.ToList();
            if (list.Count == 0)
            {
                var queryList_CarAbnormal = _context.CarAbnormal.Where(item => !item.IsDeleted && item.CarNum == dto.Id).ToList();
                Entity_MotorCadeInfo = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == queryList_CarAbnormal.FirstOrDefault().MotorCadeInfoId);
            }

            Entity_MotorCadeInfo.FirstOrDefault().MotorCadeName = dto.MotorCadeName;
            Entity_MotorCadeInfo.FirstOrDefault().MotorCadeTel = dto.MotorCadeTel;
            Entity_MotorCadeInfo.FirstOrDefault().ReasonChange = dto.ReasonChange;

            var result = await _context.SaveChangesAsync();
            if (result != 0)
            {
                dto.Id = Entity_MotorCadeInfo.FirstOrDefault().Id;
                //变更成功后再联系人历史表中加一条最新数据
                HistoryContactsAddDto HistoryContacts_MotorCadeInfo = new HistoryContactsAddDto()
                {
                    Name = dto.MotorCadeName,//车队名称
                    Tel = dto.MotorCadeTel,//车队车队联系人电话
                    NowTime = DateTime.Now,
                    ReasonChange = dto.ReasonChange,
                    AlteredPerson = username,//
                    IdentificationType = "车队",//标识类型
                    MOtorCadeInfoID = dto.Id,//车队ID


                };
                var result_MotorCadeInfo = await _HistoryContactsService.AddAsync(HistoryContacts_MotorCadeInfo);


                return RedirectToAction("Index", "CloseWindows");
            }
            else
            {
                return View(dto);
            }
        }

        /// <summary>
        /// 变更老板电话
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("老板-变更老板电话页面")]
        public async Task<IActionResult> SetXJUserTel(string id)
        {
            var queryt = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == id);
            var queryt_XJUser = _context.XJUser.Where(item => !item.IsDeleted && item.Id == queryt.FirstOrDefault().XJUserId);
            XJUserDto dd = new XJUserDto()
            {
                Id = queryt_XJUser.FirstOrDefault().Id,
                CBLAccount = queryt_XJUser.FirstOrDefault().CBLAccount,
                BossTel = queryt_XJUser.FirstOrDefault().BossTel,
                ReasonChange = ""     /*queryt_XJUser.FirstOrDefault().ReasonChange*/
            };
            var dto = _mapper.Map<XJUserDto, XJUserDto>(dd);
            return View(dto);
        }

        /// <summary>
        /// 变更老板电话
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("老板-变更老板电话操作")]
        public async Task<IActionResult> SetXJUserTel(XJUserDto dto)
        {
            var Entity_MotorCadeInfo = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == dto.Id);
            var Entity_XJUser = _context.XJUser.Where(item => !item.IsDeleted && item.Id == Entity_MotorCadeInfo.FirstOrDefault().XJUserId);
            Entity_XJUser.FirstOrDefault().CBLAccount = dto.CBLAccount;
            Entity_XJUser.FirstOrDefault().BossTel = dto.BossTel;
            Entity_XJUser.FirstOrDefault().ReasonChange = dto.ReasonChange;
            var username = User.Identity.GetLoginUserName();
            var result = await _context.SaveChangesAsync();
            if (result != 0)
            {
                //变更成功后再联系人历史表中加一条最新数据
                HistoryContactsAddDto HistoryContacts_XJUser = new HistoryContactsAddDto()
                {
                    Name = dto.CBLAccount,
                    Tel = dto.BossTel,
                    NowTime = DateTime.Now,
                    ReasonChange = dto.ReasonChange,
                    AlteredPerson = username,
                    IdentificationType = "老板",//标识类型
                    XJUserID = Entity_XJUser.FirstOrDefault().Id//巡检用户ID
                };
                var result_XJUser = await _HistoryContactsService.AddAsync(HistoryContacts_XJUser);


                return RedirectToAction("Index", "CloseWindows");
            }
            else
            {
                return View(dto);
            }
        }

        /// <summary>
        /// 变更司机电话
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("司机-变更司机电话页面")]
        public async Task<IActionResult> SetDriverTel(string id, string id1, string id2)
        {
            //var queryt = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == id);

            var queryt_CarInfo = _context.CarInfo.Where(item => !item.IsDeleted && item.MotorCadeInfoId == id && item.CarNum == id1);
            CarInfoDto dd = new CarInfoDto();
            var ccc = queryt_CarInfo.ToList();
            if (ccc.Count == 0)
            {



                dd.CarNum = id1;
                dd.DriverTel = "";
                dd.ReasonChange = "";

            }
            else
            {
                dd.CarNum = id1;
                dd.DriverTel = queryt_CarInfo.FirstOrDefault().DriverTel;
                dd.ReasonChange = ""   /* queryt_CarInfo.FirstOrDefault().ReasonChange*/;

            }

            var dto = _mapper.Map<CarInfoDto, CarInfoDto>(dd);
            dto.Id = id2;
            ViewBag.id = id2;
            return View(dto);
        }

        /// <summary>
        /// 变更司机电话
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("司机-变更司机电话操纵")]
        public async Task<IActionResult> SetDriverTel(CarInfoDto dto)
        {
            var Entity_CarAbnormal = _context.CarAbnormal.FirstOrDefault(item => !item.IsDeleted && item.Id == dto.Id);
            var Entity_CarInfo = _context.CarInfo.Where(item => !item.IsDeleted);
            if (Entity_CarAbnormal == null)
            {

                Entity_CarAbnormal = _context.CarAbnormal.FirstOrDefault(item => !item.IsDeleted && item.CarNum == dto.CarNum);
                Entity_CarInfo = _context.CarInfo.Where(item => !item.IsDeleted && item.MotorCadeInfoId == Entity_CarAbnormal.MotorCadeInfoId && item.CarNum == Entity_CarAbnormal.CarNum);
            }
            //else
            //{
            //    Entity_CarInfo = _context.CarInfo.Where(item => !item.IsDeleted && item.MotorCadeInfoId == Entity_CarAbnormal.MotorCadeInfoId && item.CarNum == Entity_CarAbnormal.CarNum);
            //}
            //var Entity_MotorCadeInfo = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == dto.Id);
            Entity_CarInfo = _context.CarInfo.Where(item => !item.IsDeleted && item.MotorCadeInfoId == Entity_CarAbnormal.MotorCadeInfoId && item.CarNum == Entity_CarAbnormal.CarNum);
            var aaa = Entity_CarInfo.ToList();


            var username = User.Identity.GetLoginUserName();
            var entity = _mapper.Map<CarInfoDto, CarInfoEntity>(dto);
            if (aaa.Count == 0)
            {
                //初始化实体
                entity.Init();
                entity.CarNum = dto.CarNum;

                entity.DriverTel = dto.DriverTel;
                entity.ReasonChange = dto.ReasonChange;
                entity.MotorCadeInfoId = Entity_CarAbnormal.MotorCadeInfoId;
                entity.TerminalID = Entity_CarAbnormal.TerminalID;
                entity.SimID = Entity_CarAbnormal.SimID;
                _context.CarInfo.Add(entity);
            }
            else
            {
                Entity_CarInfo.FirstOrDefault().CarNum = dto.CarNum;
                Entity_CarInfo.FirstOrDefault().DriverTel = dto.DriverTel;
                Entity_CarInfo.FirstOrDefault().ReasonChange = dto.ReasonChange;
                Entity_CarInfo.FirstOrDefault().MotorCadeInfoId = Entity_CarAbnormal.MotorCadeInfoId;


            }
            //var Entity_CarAbnormal = _context.CarAbnormal.FirstOrDefault(item => !item.IsDeleted && item.CarNum == dto.CarNum);

            Entity_CarAbnormal.DriverTel = dto.DriverTel;
            var result = await _context.SaveChangesAsync();
            if (result != 0)
            {
                //变更成功后再联系人历史表中加一条最新数据
                if (aaa.Count == 0)
                {
                    HistoryContactsAddDto HistoryContacts_CarInfo = new HistoryContactsAddDto()
                    {
                        Name = dto.CarNum,
                        Tel = dto.DriverTel,
                        NowTime = DateTime.Now,
                        ReasonChange = dto.ReasonChange,
                        AlteredPerson = username,
                        IdentificationType = "司机",      //标识类型
                        CarInfoID = entity.Id,
                        MOtorCadeInfoID = Entity_CarAbnormal.MotorCadeInfoId,

                    };
                    var result_CarInfo = await _HistoryContactsService.AddAsync(HistoryContacts_CarInfo);
                }
                else
                {
                    HistoryContactsAddDto HistoryContacts_CarInfo = new HistoryContactsAddDto()
                    {
                        Name = dto.CarNum,
                        Tel = dto.DriverTel,
                        NowTime = DateTime.Now,
                        ReasonChange = dto.ReasonChange,
                        AlteredPerson = username,
                        IdentificationType = "司机",      //标识类型
                        CarInfoID = Entity_CarInfo.FirstOrDefault().Id,   //车辆ID
                        MOtorCadeInfoID = Entity_CarAbnormal.MotorCadeInfoId,


                    };
                    var result_CarInfo = await _HistoryContactsService.AddAsync(HistoryContacts_CarInfo);

                }
                var result1 = await _context.SaveChangesAsync();
                return RedirectToAction("Index", "CloseWindows");
            }
            else
            {
                return View(dto);
            }
        }

        /// <summary>
        /// 刷新车队，老板，司机变更号码
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetTel(string id, string title, string CarNum)
        {
            var Tel = "";
            if (title == "车队")
            {
                var query_List = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == id).ToList();
                if (query_List.Count == 0)
                {
                    var queryList_CarAbnormal = _context.CarAbnormal.Where(item => !item.IsDeleted && item.CarNum == id).ToList();
                    query_List = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == queryList_CarAbnormal.FirstOrDefault().MotorCadeInfoId).ToList(); ;
                }


                Tel = query_List.FirstOrDefault().MotorCadeTel;
            }
            if (title == "老板")
            {
                var query_List = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == id).ToList();
                var query_List_XJUser = _context.XJUser.Where(item => !item.IsDeleted && item.Id == query_List.FirstOrDefault().XJUserId).ToList();
                Tel = query_List_XJUser.FirstOrDefault().BossTel;
            }
            if (title == "司机")
            {

                var query_List_CarInfo = _context.CarInfo.FirstOrDefault(item => !item.IsDeleted && item.MotorCadeInfoId == id && item.CarNum == CarNum);
                if (query_List_CarInfo != null) { Tel = query_List_CarInfo.DriverTel; }               
            }
            return Json(Tel);
        }


        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(XJDataFilters filters)
        {
            //取cookie中存放的区域
            var XJAreaNameVar = Request.Cookies["XJAreaNameVar"];

            //取与用户关联的巡检区域
            var UserId = User.Identity.GetLoginUserId();
            var entity = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserId);

            //默认以账号关联区域为主
            if (entity.XJArea.IsNotBlank())
            {
                filters.xJAreaName = entity.XJArea; //账号若关联巡检区域则只显示该区域内车辆
            }

            //cookie巡检区域不为空时
            if (XJAreaNameVar.IsNotBlank())
            {
                if (XJAreaNameVar == "全部")
                {
                    filters.xJAreaName = null;
                }
                else
                {
                    filters.xJAreaName = XJAreaNameVar;
                }
            }

            var xjdata = await _xjdataService.SearchAsync(filters);

            //移除cookie，如果不移除cookie列表就会一直以选中的区域为主
            //Response.Cookies.Delete("XJAreaNameVar");

            return Json(xjdata);
        }


        //显示以账号名称为主的列表
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_groupBy(XJDataFilters filters)
        {
            //取cookie中存放的区域
            var XJAreaNameVar = Request.Cookies["XJAreaNameVar"];

            //取与用户关联的巡检区域
            var UserId = User.Identity.GetLoginUserId();
            var entity = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserId);

            //默认以账号关联区域为主
            if (entity.XJArea.IsNotBlank())
            {
                filters.xJAreaName = entity.XJArea; //账号若关联巡检区域则只显示该区域内车辆
            }

            //cookie巡检区域不为空时
            if (XJAreaNameVar.IsNotBlank())
            {
                if (XJAreaNameVar == "全部")
                {
                    filters.xJAreaName = null;
                }
                else
                {
                    filters.xJAreaName = XJAreaNameVar;
                }
            }

            var xjdata = await _xjdataService.SearchAsync_GrounpBy(filters);

            //移除cookie,如果不移除cookie列表就会一直以选中的区域为主
            //Response.Cookies.Delete("XJAreaNameVar");

            return Json(xjdata);
        }

        //从巡检列表点击查看进入账号下车队列表
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_groupByData(CarAbnormalFilters filters, string id)
        {
            var xjdata_CostomerName = await _context.XJData.FirstOrDefaultAsync(u => u.Id == id);
            var CostomerName = xjdata_CostomerName.CostomerName;
            var XJDataCostomerName = _context.XJData.Where(item => !item.IsDeleted && item.CostomerName == CostomerName);
            List<string> XJdataID = new List<string>();
            string[] strArr;
            foreach (var item in XJDataCostomerName)
            {
                XJdataID.Add(item.Id);

            }
            strArr = XJdataID.ToArray();




            var xjdata = await _xjdataService.SearchAsync_GrounpByData(filters, strArr);

            foreach (var item in xjdata.rows)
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

            return Json(xjdata);
        }


        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(CarAbnormalFilters filter,string id)
        {
            var xjdata_CostomerName = await _context.XJData.FirstOrDefaultAsync(u => u.Id == id);
            var CostomerName = xjdata_CostomerName.CostomerName;
            var XJDataCostomerName = _context.XJData.Where(item => !item.IsDeleted && item.CostomerName == CostomerName);
            List<string> XJdataID = new List<string>();
            string[] strArr;
            foreach (var item in XJDataCostomerName)
            {
                XJdataID.Add(item.Id);

            }
            strArr = XJdataID.ToArray();
            var data = await _xjdataService.ImportExcel(filter, strArr);

            return Json(data);
        }



        //校验是否超期
        [IgnoreRightFilter]
        public async Task<IActionResult> GetTime_Overdue()
        {
            //功能说明：此超期是建立在有车辆异常的情况下

            //查询巡检数据
            var XJData = _context.XJData.Where(item => !item.IsDeleted).ToList();
            var UserId = User.Identity.GetLoginUserId();
            var entityUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserId);
            if (entityUser.XJArea.IsNotBlank())   //账号若关联巡检区域则只显示该区域内车辆
            {
                XJData = XJData.Where(item => item.XJAreaName == entityUser.XJArea).ToList();
            }

            var OverdueState = "";
            //循环巡检数据：取到沟通时间
            foreach (var item in XJData)
            {
                //异常车辆数，如果没有异常车辆，则为未超期
                var CountCarNmber = Convert.ToInt32(item.SumNum);
                var ZZarNmber = Convert.ToInt32(item.NormalNum);

                //获得沟通天数
                var CostomerType = _context.CostomerType.FirstOrDefault(u => !u.IsDeleted && u.CostomerType == item.CostomerLevel);

                //判断是否超期：当前时间 - 沟通时间 > 设定天数
                var NowTime = DateTime.Now.ToString("yyyy-MM-dd");//当前日期
                var GTTimr = Convert.ToDateTime(item.Gttime).ToString("yyyy-MM-dd");//沟通日期

                var Days = (DateTime.Parse(NowTime) - DateTime.Parse(GTTimr)).Days;//获得天数

                //基于车辆异常的情况下
                //【总车数】减去【正常的车辆】
                //if (CountCarNmber - ZZarNmber == 0)//无异常
                //{
                //    OverdueState = "未超期";
                //}
                //else
                //{//异常
                    if (CostomerType != null)
                    {
                        if (Days > CostomerType.XJDay && CostomerType != null)
                        {
                            OverdueState = "超期";
                        }
                        else
                        {
                            OverdueState = "未超期";
                        }
                    }

                    //当沟通时间为空时,给空值null
                    if (item.Gttime == null || item.Gttime == Convert.ToDateTime("0001-01-01"))
                    {
                        OverdueState = "超期";
                    }
                //}
                //将此字段更新到巡检数据表中
                var entity = await _context.XJData.FirstOrDefaultAsync(u => u.Id == item.Id);
                entity.OverdueState = OverdueState;
            }
            var x = await _context.SaveChangesAsync();

            return Json(x);
        }


        /// <summary>
        /// 查看车队联系人数据____________________________________
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("查看-车队联系人")]
        public IActionResult SelectMotorCadeName(string id)
        {
            ViewBag.MotorCadeInfo_id = id;
            return View();
        }

        /// <summary>
        /// 查看老板联系电话
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("查看-巡检用户老板联系电话")]
        public IActionResult SelectXJUser(string id)
        {
            ViewBag.MotorCadeInfo_id = id;
            return View();
        }

        /// <summary>
        /// 查看司机联系电话
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("查看-司机联系电话")]
        public IActionResult SelectDriver(string id, string CarNum)
        {
            ViewBag.MotorCadeInfo_id = id;
            ViewBag.CarNum = CarNum;
            return View();
        }

        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_MotorCadeName(string id, string simID, string Type, HistoryContactsFilters filters, string CarNum)
        {
            var xjdata = await _HistoryContactsService.SearchAsync(id, simID, Type, filters, CarNum);
            return Json(xjdata);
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

        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_CarData(string id, XJDataFilters filters)
        {

            //      var dto = await _xjdataService.FindAsync(id);
            var xjcardata = new PagedResult<XJCarDataDto>();

            //dto.Productiondatestring = dto.Productiondate.ToString("yyyy-MM-dd");
            //dto.Scrapdatestring = dto.Scrapdate != null ? Convert.ToDateTime(dto.Scrapdate).ToString("yyyy-MM-dd") : "";
            //dto.Testingdatestring = dto.Testingdate != null ? Convert.ToDateTime(dto.Testingdate).ToString("yyyy-MM-dd") : "";
            //dto.Nexttestingdatestring = dto.Nexttestingdate != null ? Convert.ToDateTime(dto.Nexttestingdate).ToString("yyyy-MM-dd") : "";
            //dto.Repairdatestring = dto.Repairdate != null ? Convert.ToDateTime(dto.Repairdate).ToString("yyyy-MM-dd") : "";
            //dto.Nextrepairdatestring = dto.Nextrepairdate != null ? Convert.ToDateTime(dto.Nextrepairdate).ToString("yyyy-MM-dd") : "";

            //ViewBag.Faceqname = dto.Faceqname;//车辆牌照
            //ViewBag.EditID = dto.Id;//删除用的ID
            //if (dto.Equipmentstatus == "报废")
            //{
            //    ViewBag.baofei = 1;
            //}
            //else
            //{
            //    ViewBag.baofei = 0;
            //}

            var testData = new XJCarDataDto
            {
                Id = "00d5aa4ef36c4a06879851775cbe71df",
                LoginName = "hksstwl",
                Area = "洋浦",
                MotorCadeName = "海口速速通洋浦",
                MotorCadeTel = "董18876994560",
                CarNum = "琼A6J234",
                DriverTel = "董18876994560",
                NormalFlg = "是",
                AbnormalType = "不在线",
                AbnormalTime = "2019-10-05 12:00:00",
                AbnormalDate = "16天",
                FollowUp = "车正常停",
                Q3maintain = "1、2019-06-05 10:12:00 车正常停-马静；2、2019-06-05 10:12:00 车正常停-马静；3、2019-06-05 10:12:00 车正常停-马静",

                Remarks = "测试",
            };
            var testData1 = new XJCarDataDto
            {
                Id = "00d5aa4ef36c4a06879851775cbe71dg",
                LoginName = "hksstwl",
                Area = "洋浦",
                MotorCadeName = "海口速速通洋浦",
                MotorCadeTel = "董18876994560",
                CarNum = "琼A6J235",
                DriverTel = "",
                NormalFlg = "否",
                AbnormalType = "",
                AbnormalTime = "",
                AbnormalDate = "",
                FollowUp = "",
                Q3maintain = "1、2019-06-05 10:12:00 车正常停-马静；2、2019-06-05 10:12:00 车正常停-马静；3、2019-06-05 10:12:00 车正常停-马静",

                Remarks = "测试",
            };
            xjcardata.rows.Add(testData);
            xjcardata.rows.Add(testData1);
            xjcardata.records = 2;
            xjcardata.page = 1;
            xjcardata.pagesize = 10;
            return Json(xjcardata);

        }


        //首页Home-校验是否超期
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCount_Overdue()
        {
            //功能说明：此超期是建立在有车辆异常的情况下

            //查询巡检数据
            var XJData = _context.XJData.Where(item => !item.IsDeleted).ToList();
            var UserId = User.Identity.GetLoginUserId();
            var entityUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserId);
            if (entityUser.XJArea.IsNotBlank())   //账号若关联巡检区域则只显示该区域内车辆
            {
                XJData = XJData.Where(item => item.XJAreaName == entityUser.XJArea).ToList();
            }

            var OverdueNum = 0;
            //循环巡检数据：取到沟通时间
            foreach (var item in XJData)
            {
                //超期
                if (item.OverdueState == "超期")
                {
                    //未沟通
                    if (item.Gttime == null || item.Gttime == Convert.ToDateTime("0001-01-01"))
                    {
                        OverdueNum += 1;
                    }
                    else
                    {
                        OverdueNum += 1;
                    }
                }
            }

            return Json(OverdueNum);
        }

        /// <summary>
        /// 获取巡检时间
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCountxj()
        {

            var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.Where(item => !item.IsDeleted).ToListAsync();
            DateTime aa = DateTime.Now;
            var ccc = aa.ToString("yyyy-MM-dd HH:mm");
            if (CarXJAbnormalTime_Data.Count != 0)
            {
                aa = CarXJAbnormalTime_Data.FirstOrDefault().XJTime.Value;   //巡检时间
                ccc = aa.ToString("yyyy-MM-dd HH:mm");
            }

            return Json(ccc);
        }

        //获取油检时间
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCountyj()
        {

            var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.Where(item => !item.IsDeleted).ToListAsync();
            DateTime aa = DateTime.Now;
            var ccc = aa.ToString("yyyy-MM-dd HH:mm");
            if (CarXJAbnormalTime_Data.Count != 0)
            {
                aa = CarXJAbnormalTime_Data.FirstOrDefault().YJTime.Value;   //油检时间
                ccc = aa.ToString("yyyy-MM-dd HH:mm");
            }

            return Json(ccc);
        }


        /// <summary>
        /// 获得用户的巡检区域
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetXjArea()
        {
            var UserId = User.Identity.GetLoginUserId();
            var entity = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserId);
            var XjArea = "";
            if (entity.XJArea.IsNotBlank())   //账号若关联巡检区域则只显示该区域内车辆
                XjArea = entity.XJArea;
            return Json(XjArea);
        }

        /// <summary>
        /// 获得所有所需的"总"数
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCount()
        {
            var query_List = _context.XJData.Where(item => !item.IsDeleted).ToList();

            var UserId = User.Identity.GetLoginUserId();
            var entity = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserId);
            if (entity.XJArea.IsNotBlank())   //账号若关联巡检区域则只显示该区域内车辆
                query_List = _context.XJData.Where(item => item.XJAreaName == entity.XJArea).ToList();

            List<int> CountList = new List<int>();
            var SumNum = 0;
            var NormalNum = 0;   //正常
            var AbnormalNum = 0;  //异常
            var ProcessNum = 0;  //未处理
            var NeedMaintainNum = 0; //需要维护 
            var NoMaintinaNum = 0;   //未安排维护

            foreach (var item in query_List)
            {
                var motoinfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == item.MotorCadeid);
                if (motoinfo.IsXJ == "是")
                {
                    SumNum += Convert.ToInt32(item.SumNum);
                    NormalNum += Convert.ToInt32(item.NormalNum);
                    AbnormalNum += Convert.ToInt32(item.AbnormalNum);
                    ProcessNum += Convert.ToInt32(item.ProcessNum);
                    NeedMaintainNum += Convert.ToInt32(item.CarNum);
                    NoMaintinaNum += Convert.ToInt32(item.NomaintainNum);
                }
                
            }
            CountList.Add(SumNum);
            CountList.Add(NormalNum);
            CountList.Add(AbnormalNum);
            CountList.Add(ProcessNum);
            CountList.Add(NeedMaintainNum);
            CountList.Add(NoMaintinaNum);

            return Json(CountList);
        }

        /// <summary>
        /// 根据id获得车队名称
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetMotorCadeName(string id)
        {
            var query_List = _context.XJData.Where(item => !item.IsDeleted && item.Id == id).ToList();

            return Json(query_List.FirstOrDefault().MotorCadeName);
        }
        /// <summary>
        /// 根据id获得巡检数据的客户名称
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCostomerName_GroupBy(string id)
        {
            var query_List = _context.XJData.Where(item => !item.IsDeleted && item.Id == id).ToList();

            return Json(query_List.FirstOrDefault().CostomerName);
        }

        /// <summary>
        /// 获取联系人电话
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [HttpPost]
        public async Task<IActionResult> GetTelNumber(string id, string value)
        {
            //var queryList_CarAbnormal = _context.CarAbnormal.Where(item => !item.IsDeleted && item.Id == id).ToList();
            var queryList_CarAbnormal = _context.CarAbnormal.Where(item => !item.IsDeleted && item.CarNum == id).ToList();

            //电话号码
            var TelNumber = "";
            if (queryList_CarAbnormal.Count == 0)
            {
                //当手机为空时，返回空字符串即可。
                //queryList_CarAbnormal = _context.CarAbnormal.Where(item => !item.IsDeleted && item.CarNum == id).ToList();
                TelNumber = "";
            }
            else
            {
                var queryList__MotorCadeInfo = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == queryList_CarAbnormal.FirstOrDefault().MotorCadeInfoId).ToList();
                var queryList__XJUser = _context.XJUser.Where(item => !item.IsDeleted && item.Id == queryList__MotorCadeInfo.FirstOrDefault().XJUserId).ToList();
                var queryList__CarInfo = _context.CarInfo.Where(item => !item.IsDeleted && item.CarNum == queryList_CarAbnormal.FirstOrDefault().CarNum).ToList();

                //进行标识判断
                if (value == "老板")
                {
                    if (queryList__XJUser.Count() > 0)
                    {
                        TelNumber = queryList__XJUser.FirstOrDefault().BossTel;
                    }
                }
                if (value == "车队")
                {
                    if (queryList__MotorCadeInfo.Count() > 0)
                    {
                        TelNumber = queryList__MotorCadeInfo.FirstOrDefault().MotorCadeTel;
                    }
                }
                if (value == "司机")
                {
                    if (queryList__CarInfo.Count() > 0)
                    {
                        TelNumber = queryList__CarInfo.FirstOrDefault().DriverTel;
                    }
                }
            }

            return Json(TelNumber);
        }

        /// <summary>
        /// 获取油检联系人电话
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [HttpPost]
        public async Task<IActionResult> GetOilTelNumber(string id, string value)
        {
            var TelNumber = "";
            //var queryList_CarAbnormal = _context.CarAbnormal.Where(item => !item.IsDeleted && item.Id == id).ToList();
            var queryList_CarAbnormal = _context.OilAbnormal.Where(item => !item.IsDeleted && item.Id == id).ToList();
            var yjcarentity = await _context.YjCar.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id );
            if (yjcarentity != null)
            {
                
                var queryList__XJUser = _context.XJUser.Where(item => !item.IsDeleted && item.Id == yjcarentity.UserId).ToList();
                var queryList__MotorCadeInfo = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.CBLId == yjcarentity.CBL_MotorcadeId && item.XJUserId == queryList__XJUser.FirstOrDefault().Id).ToList();


                //进行标识判断
                if (value == "老板")
                {
                    if (queryList__XJUser.Count() > 0)
                    {
                        TelNumber = queryList__XJUser.FirstOrDefault().BossTel;
                    }
                }
                if (value == "车队")
                {
                    if (queryList__MotorCadeInfo.Count() > 0)
                    {
                        TelNumber = queryList__MotorCadeInfo.FirstOrDefault().MotorCadeTel;
                    }
                }
                if (value == "司机")
                {
                    if (yjcarentity != null)
                    {
                        TelNumber = yjcarentity.DrivePhoneNum;
                    }
                }
                return Json(TelNumber);
            }
            //电话号码
            
            if (queryList_CarAbnormal.Count == 0)
            {
                //当手机为空时，返回空字符串即可。
                //queryList_CarAbnormal = _context.CarAbnormal.Where(item => !item.IsDeleted && item.CarNum == id).ToList();
                TelNumber = "";
            }
            else
            {
                var queryList__CarInfo = _context.YjCar.Where(item => !item.IsDeleted && item.CarNum == queryList_CarAbnormal.FirstOrDefault().CarNum && item.MotorcadeName == queryList_CarAbnormal.FirstOrDefault().MotorCadeName).ToList();
                var queryList__XJUser = _context.XJUser.Where(item => !item.IsDeleted && item.Id == queryList__CarInfo.FirstOrDefault().UserId).ToList();
                var queryList__MotorCadeInfo = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.CBLId == queryList__CarInfo.FirstOrDefault().CBL_MotorcadeId && item.XJUserId == queryList__XJUser.FirstOrDefault().Id).ToList();
                
                
                //进行标识判断
                if (value == "老板")
                {
                    if (queryList__XJUser.Count() > 0)
                    {
                        TelNumber = queryList__XJUser.FirstOrDefault().BossTel;
                    }
                }
                if (value == "车队")
                {
                    if (queryList__MotorCadeInfo.Count() > 0)
                    {
                        TelNumber = queryList__MotorCadeInfo.FirstOrDefault().MotorCadeTel;
                    }
                }
                if (value == "司机")
                {
                    if (queryList__CarInfo.Count() > 0)
                    {
                        TelNumber = queryList__CarInfo.FirstOrDefault().DrivePhoneNum;
                    }
                }
            }

            return Json(TelNumber);
        }


        //巡检更新每个用户下的所有车队下的所有车辆最新数据
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Update()
         {

            var result = await _xjdataService.UpdateAsync_XJData();

            return Json(result);
        }

        //根据车队的CBLID更新车队下所有车辆为最新数据
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Update_Motorcader_Car(string id)
        {
            //获得当前车队信息
            var query_XJData = await _context.XJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == id);

            var query_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => !u.IsDeleted && u.CBLAccount == query_XJData.LoginName && u.Typenum == 0);

            //车队
            var query_Motorcade = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == query_XJData.MotorCadeid);

            //根据车队ID获取车辆总数(根据车百路用户id与车队id查询车队下的车辆总数)
            //       var GetMotorCadeCarSum = await _SysService.GetMotorCadeCarSum(query_XJUser.CBLId, query_Motorcade.CBLId);

            //查询异常间隔时间表
            var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.Where(item_Time => !item_Time.IsDeleted).ToListAsync();
            var JGSJ = CarXJAbnormalTime_Data.FirstOrDefault().CarXJAbnormalTime;//异常时间
            var DW = CarXJAbnormalTime_Data.FirstOrDefault().Company;//单位

            //调用：根据用户与车队获取终端
            var GetDataByTerminalsForMotor = await _SysService.GetDataByTerminalsForMotor(query_XJUser.CBLId, query_XJData.CBLId);
            //JArray json4 = (JArray)JsonConvert.DeserializeObject(GetDataByTerminalsForMotor);
            JObject json4 = (JObject)JsonConvert.DeserializeObject(GetDataByTerminalsForMotor);
            var CarList = json4["response"]["data"].ToList();

            var NormalNum_Count = 0;//正常车辆数
            var AbnormalNum_Count = 0;//异常车辆数
            var ProcessNum_Count = 0;//异常未处理车辆数
            var NeedMaintainNum_Count = 0; //需要维护车辆数
            var NomaintainNum_Count = 0;//未安排维护车辆数

            //对比车百路与OA中的车辆，存在则更新，不存则从OA中删除-----------
            #region
            var CarAbnormal_List = _context.CarAbnormal.Where(u => !u.IsDeleted && u.XJDataID == query_XJData.Id).ToList();
            var ISNONULL_CarAbnormal_List = CarList.ToList();

            ////创建一个字典，作为容器
            //Dictionary<string, string> dic = new Dictionary<string, string>();
            ////循环往容器内加东西
            //foreach (var itemCBL in ISNONULL_CarAbnormal_List)
            //{
            //    dic.Add(itemCBL["TERMINALS_ID"].ToString(), itemCBL["TERMINALS_ID"].ToString());
            //}
            //foreach (var itemOA in CarAbnormal_List)
            //{
            //    //对比key后删除
            //    if (!dic.ContainsKey(itemOA.TerminalID))
            //    {
            //        //删除
            //        var entities = _context.CarAbnormal.Attach(itemOA);
            //        //Remove()起到了标记当前对象为删除状态，可以删除
            //        _context.CarAbnormal.Remove(itemOA);

            //    }
            //}

            // 创建一个HashSet来存储唯一的终端ID
            HashSet<string> terminalIds = new HashSet<string>();

            // 循环往容器内加东西
            foreach (var itemCBL in ISNONULL_CarAbnormal_List)
            {
                terminalIds.Add(itemCBL["TERMINALS_ID"].ToString());
            }

            // 对比key后删除
            foreach (var itemOA in CarAbnormal_List)
            {
                if (!terminalIds.Contains(itemOA.TerminalID))
                {
                    // 删除
                    var entities = _context.CarAbnormal.Attach(itemOA);
                    _context.CarAbnormal.Remove(itemOA);
                }
            }
            #endregion

            //优化代码
            string motorCarJson = await _SysService.GetTerminalsInfo(string.Join(",", terminalIds));  //一次性获取一个车队的终端最后定位数据
            JObject motorCarJsonObj = (JObject)JsonConvert.DeserializeObject(motorCarJson);
            var motorCarLocationList = motorCarJsonObj["response"]["data"].ToList();

            foreach (var carItem in motorCarLocationList)
            {
                string TerminalID = Convert.ToString(carItem["TERMINALS_ID"]);
                //根据TerminaID与巡检ID去查询
                var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.TerminalID == TerminalID && u.XJDataID == query_XJData.Id);
                if (!terminalIds.Contains(TerminalID))
                {
                    AbnormalNum_Count += 1;
                    if (entity_CarAbnormal == null)
                    {
                        ProcessNum_Count += 1;

                        CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
                        {
                            TerminalID = carItem["TERMINALS_ID"].ToString(),//终端ID
                            SimID = carItem["SIM_ID"].ToString(),//Sim卡号
                            CarNum = carItem["DISPLAY_NAME"].ToString(),//车牌号
                            CarNumber = carItem["SELF_MADE_NUMBER"].ToString(),//自编号
                            MotorCadeInfoId = query_XJData.CarAbnormal.FirstOrDefault().MotorCadeInfoId, //所属车队ID
                            CBLId = "",//车百路平台车辆ID                                     
                            YNAbnormal = "是",//是否异常
                            AbnormalType = "离线",//异常类型
                            AbnormalDate = Convert.ToDateTime("1900-01-01 00:00:00"),//异常时间
                            AbnormalDuration = 0,//异常时长
                            TimeUnit = DW,
                            FollowUp = "",//本次跟进情况
                            QThreemaintain = "",//前三次维护情况                           
                            XJDataID = query_XJData.Id,//巡检数据ID
                            Remarks = ""//备注

                        };
                        var CarAbnormalResult = await _CarAbnormalService.AddAsync(CarAbnormal);

                    }
                    else
                    {
                        if (entity_CarAbnormal.IsFollow == null)
                            ProcessNum_Count += 1;
                        else if (entity_CarAbnormal.IsFollow == "是")
                        {
                            NeedMaintainNum_Count += 1;
                            if (entity_CarAbnormal.IsMaintain != "已安排")
                                NomaintainNum_Count += 1;
                        }
                    }
                }
                else
                {
                    var DISPLAY_NAME = carItem["DISPLAY_NAME"];//车牌号
                    var LOCATION_TIME = carItem["LOCATION_TIME"];//位置
                    var IO_STATE = carItem["IO_STATE"];//正反转，if ((item.IO_STATE & 0x800) == 0x800) {sZhengFanZhuan = "反转";} else if ((item.IO_STATE & 0x1000) == 0x1000) {sZhengFanZhuan = "正转";}

                    var SPEED_SATELLITE = carItem["SPEED_SATELLITE"];//卫星速度
                    var SPEED_SENSOR = carItem["SPEED_SENSOR"];//传感器速度

                    var ACC_CHANGE_TIME = carItem["ACC_CHANGE_TIME"];//ACC开时，点火续时：当前时间
                    var ACCON_STATIC_FLAG = carItem["ACCON_STATIC_FLAG"];
                    var ACCON_STATIC_TIME = carItem["ACCON_STATIC_TIME"];//静止续时：当前时间
                    var VOLTAGE = carItem["VOLTAGE"];//电压

                    var STATE = carItem["STATE"];//不定位：STATE & 0x02 != 0x02 ，离线： STATE & 0x01 != 0x01

                    var LONGITUDE = carItem["LONGITUDE"];//经度
                    var LATITUDE = carItem["LATITUDE"];//纬度                        

                    //车百路终端最后一次传回的位置时间
                    var ssss = carItem["LOCATION_TIME"].ToString();//位置
                    var CBLLasTime = Convert.ToDateTime(ssss);
                    //当前时间
                    DateTime GetNowTime = DateTime.Now;
                    //目前已经离线的时长
                    System.TimeSpan T3 = GetNowTime - CBLLasTime;

                    //用车百路的TERMINALS_ID去查询OA,车队中有没有此车
                    //var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.TerminalID == item1["TERMINALS_ID"].ToString());
                    string AbnormalType = "";  //异常类型
                    string YNAbnormal = "";    //是否异常
                    DateTime? AbnormalDate = null;//异常时间
                    double getMinute = 0;
                    if (DW == "分钟")
                    {
                        getMinute = T3.TotalMinutes; //将这个天数转换成分钟, 返回值是double类型的
                        getMinute = Convert.ToInt32(getMinute);

                        //判断终端离线时间是否大于设置的异常间隔时间
                        if (getMinute > Convert.ToInt32(JGSJ))
                        {
                            //当为异常时，将异常车辆加入车辆异常表
                            AbnormalNum_Count += 1;
                            AbnormalType = "离线";//当间隔大于设定时间时，为离线
                            YNAbnormal = "是";
                            AbnormalDate = CBLLasTime;
                        }
                        else
                        {
                            //在不离线的基础之上，判断是否不定位                          
                            if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                            {
                                AbnormalNum_Count += 1;
                                AbnormalType = "不定位";
                                YNAbnormal = "是";
                                AbnormalDate = CBLLasTime;
                            }
                            else    //车辆正常时
                            {
                                NormalNum_Count += 1;
                                AbnormalType = "";//当为大于设定时间时，为离线
                                YNAbnormal = "否";
                                AbnormalDate = null;
                                getMinute = 0;
                            }
                        }
                    }
                    else if (DW == "小时")
                    {
                        getMinute = T3.TotalHours; //将这个天数转换成小时, 返回值是double类型的
                        getMinute = Convert.ToInt32(getMinute);

                        //判断终端离线时间是否大于设置的异常间隔时间
                        if (getMinute > Convert.ToInt32(JGSJ))
                        {
                            //当为异常时，将异常车辆加入车辆异常表
                            AbnormalNum_Count += 1;
                            YNAbnormal = "是";
                            AbnormalDate = CBLLasTime;
                            AbnormalType = "离线";//当间隔大于设定时间时，为离线                                
                        }
                        else
                        {
                            if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                            {
                                AbnormalNum_Count += 1;
                                AbnormalType = "不定位";
                                YNAbnormal = "是";
                                AbnormalDate = CBLLasTime;
                            }
                            else    //车辆正常时
                            {
                                NormalNum_Count += 1;
                                AbnormalType = "";//当为大于设定时间时，为离线
                                YNAbnormal = "否";
                                AbnormalDate = null;
                                getMinute = 0;
                            }
                        }
                    }
                    else if (DW == "天")
                    {
                        getMinute = T3.TotalDays; //将这个天数转换成天数, 返回值是double类型的（其实不必转换，因为t3默认就是天数） 得到：
                        getMinute = Convert.ToInt32(getMinute);

                        //判断终端离线时间是否大于设置的异常间隔时间
                        if (getMinute > Convert.ToInt32(JGSJ))
                        {
                            //当为异常时，将异常车辆加入车辆异常表
                            AbnormalNum_Count += 1;
                            AbnormalType = "离线";//当间隔大于设定时间时，为离线
                            YNAbnormal = "是";
                            AbnormalDate = CBLLasTime;
                        }
                        else
                        {
                            //在不离线的基础之上，判断是否不定位                            
                            if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                            {
                                AbnormalNum_Count += 1;
                                AbnormalType = "不定位";
                                YNAbnormal = "是";
                                AbnormalDate = CBLLasTime;
                            }
                            else  //车辆正常时
                            {
                                NormalNum_Count += 1;
                                AbnormalType = "";//当为大于设定时间时，为离线
                                YNAbnormal = "否";
                                AbnormalDate = null;
                                getMinute = 0;
                            }
                        }
                    }

                    //更新数据【异常车辆】
                    //先查询车百路中此车队下是否存在此车
                    if (entity_CarAbnormal != null)
                    {
                        if (YNAbnormal == "是")
                        {
                            if (entity_CarAbnormal.IsFollow == null)
                                ProcessNum_Count += 1;
                            else if (entity_CarAbnormal.IsFollow == "是")
                            {
                                NeedMaintainNum_Count += 1;
                                if (entity_CarAbnormal.IsMaintain != "已安排")
                                    NomaintainNum_Count += 1;
                            }
                        }
                        //如果此车存在则更新为车百路最新数据
                        entity_CarAbnormal.TerminalID = carItem["TERMINALS_ID"].ToString();//终端ID
                        entity_CarAbnormal.SimID = carItem["SIM_ID"].ToString();//Sim卡号
                        entity_CarAbnormal.CarNum = carItem["DISPLAY_NAME"].ToString();//车牌号
                        entity_CarAbnormal.CarNumber = carItem["SELF_MADE_NUMBER"].ToString();//自编号
                        entity_CarAbnormal.MotorCadeInfoId = query_XJData.CarAbnormal.FirstOrDefault().MotorCadeInfoId; //所属车队ID

                        entity_CarAbnormal.CBLId = "";//车百路平台车辆ID

                        //entity_CarAbnormal.DriverTel = "";//司机联系电话
                        entity_CarAbnormal.YNAbnormal = YNAbnormal;//是否异常
                        entity_CarAbnormal.AbnormalType = AbnormalType;//异常类型

                        entity_CarAbnormal.AbnormalDate = CBLLasTime;//异常时间
                        entity_CarAbnormal.AbnormalDuration = Convert.ToInt32(getMinute);//异常时长
                        entity_CarAbnormal.TimeUnit = DW;

                        //entity_CarAbnormal.FollowUp = "";//本次跟进情况
                        entity_CarAbnormal.QThreemaintain = "";//前三次维护情况
                        entity_CarAbnormal.XJDataID = query_XJData.Id;//巡检数据ID
                                                                      //entity_CarAbnormal.Remarks = "";//备注
                        entity_CarAbnormal.UpdateTime = DateTime.Now;

                    }
                    else
                    {
                        if (YNAbnormal == "是")
                        {
                            ProcessNum_Count += 1;
                        }
                        //车百路中无此终端，则添加此车
                        CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
                        {
                            TerminalID = carItem["TERMINALS_ID"].ToString(),//终端ID
                            SimID = carItem["SIM_ID"].ToString(),//Sim卡号
                            CarNum = carItem["DISPLAY_NAME"].ToString(),//车牌号
                            CarNumber = carItem["SELF_MADE_NUMBER"].ToString(),//自编号
                            MotorCadeInfoId = query_XJData.MotorCadeid, //所属车队ID
                            CBLId = "",//车百路平台车辆ID                                     
                            YNAbnormal = YNAbnormal,//是否异常
                            AbnormalType = AbnormalType,//异常类型
                            AbnormalDate = CBLLasTime,//异常时间
                            AbnormalDuration = Convert.ToInt32(getMinute),//异常时长
                            TimeUnit = DW,
                            XJDataID = query_XJData.Id,//巡检数据ID
                        };
                        var CarAbnormalResult = await _CarAbnormalService.AddAsync(CarAbnormal);
                    }
                }
            }

            ////终端巡检车辆
            //foreach (var item in CarList)
            //{
            //    //创建List集合，用于存放车辆终端的TERMINALS_ID
            //    List<String> list = new List<string>();  //0304
            //    string TerminalID = Convert.ToString(item["TERMINALS_ID"]);

            //    list.Add(TerminalID);  //0304
            //                           //转为Json格式
            //                           //         string json = JsonConvert.SerializeObject(TerminalID);  //0304
            //    string json = JsonConvert.SerializeObject(list);  //0304

            //    //根据TERMINALS_ID获取最后终端数据
            //    string rs_ZD = await _SysService.GetTerminalsInfo(TerminalID);  //0304     ID=578不返回数据
            //                                                              //        string rs_ZD = await _SysService.GetTerminalsInfo(TerminalID);
            //    JObject json5 = (JObject)JsonConvert.DeserializeObject(rs_ZD);
            //    var rs_ZDList = json5["response"]["data"].ToList();

            //    //根据TerminaID与巡检ID去查询
            //    var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.TerminalID == TerminalID && u.XJDataID == query_XJData.Id);

            //    if (rs_ZDList.Count == 0)
            //    {
            //        AbnormalNum_Count += 1;
            //        if (entity_CarAbnormal == null)
            //        {
            //            ProcessNum_Count += 1;
            //            string rs_ZDXX = await _SysService.GetDataFrom(TerminalID);  //0304     ID=578不返回数据
            //            JObject json6 = (JObject)JsonConvert.DeserializeObject(rs_ZDXX);
            //            var rs_ZDXXList = json6["data"].ToList();

            //            //循环终端
            //            foreach (var item1 in rs_ZDXXList)
            //            {
            //                CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
            //                {
            //                    TerminalID = item1["TERMINALS_ID"].ToString(),//终端ID
            //                    SimID = item1["SIM_ID"].ToString(),//Sim卡号
            //                    CarNum = item1["DISPLAY_NAME"].ToString(),//车牌号
            //                    CarNumber = item1["SELF_MADE_NUMBER"].ToString(),//自编号
            //                    MotorCadeInfoId = query_XJData.CarAbnormal.FirstOrDefault().MotorCadeInfoId, //所属车队ID
            //                    CBLId = "",//车百路平台车辆ID                                     
            //                    YNAbnormal = "是",//是否异常
            //                    AbnormalType = "离线",//异常类型
            //                    AbnormalDate = Convert.ToDateTime("1900-01-01 00:00:00"),//异常时间
            //                    AbnormalDuration = 0,//异常时长
            //                    TimeUnit = DW,
            //                    FollowUp = "",//本次跟进情况
            //                    QThreemaintain = "",//前三次维护情况                           
            //                    XJDataID = query_XJData.Id,//巡检数据ID
            //                    Remarks = ""//备注

            //                };
            //                var CarAbnormalResult = await _CarAbnormalService.AddAsync(CarAbnormal);
            //            }
            //        }
            //        else
            //        {
            //            if (entity_CarAbnormal.IsFollow == null)
            //                ProcessNum_Count += 1;
            //            else if (entity_CarAbnormal.IsFollow == "是")
            //            {
            //                NeedMaintainNum_Count += 1;
            //                if (entity_CarAbnormal.IsMaintain != "已安排")
            //                    NomaintainNum_Count += 1;
            //            }
            //        }
            //    }
            //    else
            //    {
            //        //循环终端
            //        foreach (var item1 in rs_ZDList)
            //        {
            //            var DISPLAY_NAME = item1["DISPLAY_NAME"];//车牌号
            //            var LOCATION_TIME = item1["LOCATION_TIME"];//位置
            //            var IO_STATE = item1["IO_STATE"];//正反转，if ((item.IO_STATE & 0x800) == 0x800) {sZhengFanZhuan = "反转";} else if ((item.IO_STATE & 0x1000) == 0x1000) {sZhengFanZhuan = "正转";}

            //            var SPEED_SATELLITE = item1["SPEED_SATELLITE"];//卫星速度
            //            var SPEED_SENSOR = item1["SPEED_SENSOR"];//传感器速度

            //            var ACC_CHANGE_TIME = item1["ACC_CHANGE_TIME"];//ACC开时，点火续时：当前时间
            //            var ACCON_STATIC_FLAG = item1["ACCON_STATIC_FLAG"];
            //            var ACCON_STATIC_TIME = item1["ACCON_STATIC_TIME"];//静止续时：当前时间
            //            var VOLTAGE = item1["VOLTAGE"];//电压

            //            var STATE = item1["STATE"];//不定位：STATE & 0x02 != 0x02 ，离线： STATE & 0x01 != 0x01

            //            var LONGITUDE = item1["LONGITUDE"];//经度
            //            var LATITUDE = item1["LATITUDE"];//纬度                        

            //            //车百路终端最后一次传回的位置时间
            //            var ssss = item1["LOCATION_TIME"].ToString();//位置
            //            var CBLLasTime = Convert.ToDateTime(ssss);
            //            //当前时间
            //            DateTime GetNowTime = DateTime.Now;
            //            //目前已经离线的时长
            //            System.TimeSpan T3 = GetNowTime - CBLLasTime;

            //            //用车百路的TERMINALS_ID去查询OA,车队中有没有此车
            //            //var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.TerminalID == item1["TERMINALS_ID"].ToString());
            //            string AbnormalType = "";  //异常类型
            //            string YNAbnormal = "";    //是否异常
            //            DateTime? AbnormalDate = null;//异常时间
            //            double getMinute = 0;
            //            if (DW == "分钟")
            //            {
            //                getMinute = T3.TotalMinutes; //将这个天数转换成分钟, 返回值是double类型的
            //                getMinute = Convert.ToInt32(getMinute);

            //                //判断终端离线时间是否大于设置的异常间隔时间
            //                if (getMinute > Convert.ToInt32(JGSJ))
            //                {
            //                    //当为异常时，将异常车辆加入车辆异常表
            //                    AbnormalNum_Count += 1;
            //                    AbnormalType = "离线";//当间隔大于设定时间时，为离线
            //                    YNAbnormal = "是";
            //                    AbnormalDate = CBLLasTime;
            //                }
            //                else
            //                {
            //                    //在不离线的基础之上，判断是否不定位                          
            //                    if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
            //                    {
            //                        AbnormalNum_Count += 1;
            //                        AbnormalType = "不定位";
            //                        YNAbnormal = "是";
            //                        AbnormalDate = CBLLasTime;
            //                    }
            //                    else    //车辆正常时
            //                    {
            //                        NormalNum_Count += 1;
            //                        AbnormalType = "";//当为大于设定时间时，为离线
            //                        YNAbnormal = "否";
            //                        AbnormalDate = null;
            //                        getMinute = 0;
            //                    }
            //                }
            //            }
            //            else if (DW == "小时")
            //            {
            //                getMinute = T3.TotalHours; //将这个天数转换成小时, 返回值是double类型的
            //                getMinute = Convert.ToInt32(getMinute);

            //                //判断终端离线时间是否大于设置的异常间隔时间
            //                if (getMinute > Convert.ToInt32(JGSJ))
            //                {
            //                    //当为异常时，将异常车辆加入车辆异常表
            //                    AbnormalNum_Count += 1;
            //                    YNAbnormal = "是";
            //                    AbnormalDate = CBLLasTime;
            //                    AbnormalType = "离线";//当间隔大于设定时间时，为离线                                
            //                }
            //                else
            //                {
            //                    if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
            //                    {
            //                        AbnormalNum_Count += 1;
            //                        AbnormalType = "不定位";
            //                        YNAbnormal = "是";
            //                        AbnormalDate = CBLLasTime;
            //                    }
            //                    else    //车辆正常时
            //                    {
            //                        NormalNum_Count += 1;
            //                        AbnormalType = "";//当为大于设定时间时，为离线
            //                        YNAbnormal = "否";
            //                        AbnormalDate = null;
            //                        getMinute = 0;
            //                    }
            //                }
            //            }
            //            else if (DW == "天")
            //            {
            //                getMinute = T3.TotalDays; //将这个天数转换成天数, 返回值是double类型的（其实不必转换，因为t3默认就是天数） 得到：
            //                getMinute = Convert.ToInt32(getMinute);

            //                //判断终端离线时间是否大于设置的异常间隔时间
            //                if (getMinute > Convert.ToInt32(JGSJ))
            //                {
            //                    //当为异常时，将异常车辆加入车辆异常表
            //                    AbnormalNum_Count += 1;
            //                    AbnormalType = "离线";//当间隔大于设定时间时，为离线
            //                    YNAbnormal = "是";
            //                    AbnormalDate = CBLLasTime;
            //                }
            //                else
            //                {
            //                    //在不离线的基础之上，判断是否不定位                            
            //                    if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
            //                    {
            //                        AbnormalNum_Count += 1;
            //                        AbnormalType = "不定位";
            //                        YNAbnormal = "是";
            //                        AbnormalDate = CBLLasTime;
            //                    }
            //                    else  //车辆正常时
            //                    {
            //                        NormalNum_Count += 1;
            //                        AbnormalType = "";//当为大于设定时间时，为离线
            //                        YNAbnormal = "否";
            //                        AbnormalDate = null;
            //                        getMinute = 0;
            //                    }
            //                }
            //            }

            //            //更新数据【异常车辆】
            //            //先查询车百路中此车队下是否存在此车
            //            if (entity_CarAbnormal != null)
            //            {
            //                if (YNAbnormal == "是")
            //                {
            //                    if (entity_CarAbnormal.IsFollow == null)
            //                        ProcessNum_Count += 1;
            //                    else if (entity_CarAbnormal.IsFollow == "是")
            //                    {
            //                        NeedMaintainNum_Count += 1;
            //                        if (entity_CarAbnormal.IsMaintain != "已安排")
            //                            NomaintainNum_Count += 1;
            //                    }
            //                }
            //                //如果此车存在则更新为车百路最新数据
            //                entity_CarAbnormal.TerminalID = item1["TERMINALS_ID"].ToString();//终端ID
            //                entity_CarAbnormal.SimID = item1["SIM_ID"].ToString();//Sim卡号
            //                entity_CarAbnormal.CarNum = item1["DISPLAY_NAME"].ToString();//车牌号
            //                entity_CarAbnormal.CarNumber = item1["SELF_MADE_NUMBER"].ToString();//自编号
            //                entity_CarAbnormal.MotorCadeInfoId = query_Motorcade.Id;//所属车队ID

            //                entity_CarAbnormal.CBLId = "";//车百路平台车辆ID

            //                //entity_CarAbnormal.DriverTel = "";//司机联系电话
            //                entity_CarAbnormal.YNAbnormal = YNAbnormal;//是否异常
            //                entity_CarAbnormal.AbnormalType = AbnormalType;//异常类型

            //                entity_CarAbnormal.AbnormalDate = CBLLasTime;//异常时间
            //                entity_CarAbnormal.AbnormalDuration = Convert.ToInt32(getMinute);//异常时长
            //                entity_CarAbnormal.TimeUnit = DW;

            //                //entity_CarAbnormal.FollowUp = "";//本次跟进情况
            //                entity_CarAbnormal.QThreemaintain = "";//前三次维护情况
            //                entity_CarAbnormal.XJDataID = query_XJData.Id;//巡检数据ID
            //                                                              //entity_CarAbnormal.Remarks = "";//备注
            //                entity_CarAbnormal.UpdateTime = DateTime.Now;

            //            }
            //            else
            //            {
            //                if (YNAbnormal == "是")
            //                {
            //                    ProcessNum_Count += 1;
            //                }
            //                //车百路中无此终端，则删除此车
            //                CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
            //                {
            //                    TerminalID = item1["TERMINALS_ID"].ToString(),//终端ID
            //                    SimID = item1["SIM_ID"].ToString(),//Sim卡号
            //                    CarNum = item1["DISPLAY_NAME"].ToString(),//车牌号
            //                    CarNumber = item1["SELF_MADE_NUMBER"].ToString(), //自编号
            //                    MotorCadeInfoId = query_Motorcade.Id, //所属车队ID
            //                    CBLId = "",//车百路平台车辆ID                                     
            //                    YNAbnormal = YNAbnormal,//是否异常
            //                    AbnormalType = AbnormalType,//异常类型
            //                    AbnormalDate = CBLLasTime,//异常时间
            //                    AbnormalDuration = Convert.ToInt32(getMinute),//异常时长
            //                    TimeUnit = DW,
            //                    XJDataID = query_XJData.Id,//巡检数据ID
            //                };
            //                var CarAbnormalResult = await _CarAbnormalService.AddAsync(CarAbnormal);
            //            }
            //        }
            //    }
            //}
            //更新 总车辆数, 正常车辆数, 异常车辆数, 未处理车辆数
            query_XJData.XJDate = DateTime.Now.ToString();//上次沟通时间
            query_XJData.UpdateTime = DateTime.Now;
            query_XJData.SumNum = CarList.Count.ToString();//总车辆数
            query_XJData.NormalNum = NormalNum_Count.ToString();//正常车辆数
            query_XJData.AbnormalNum = AbnormalNum_Count.ToString();//异常车辆数
            query_XJData.ProcessNum = ProcessNum_Count.ToString();//未处理车辆数
            query_XJData.CarNum = NeedMaintainNum_Count; //需要维护车辆数
            query_XJData.NomaintainNum = NomaintainNum_Count.ToString();//未安排维护车辆数

            int x = await _context.SaveChangesAsync();
            return Json(x);
        }

        //根据账号巡检更新账号下所有车辆
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [HttpPost]
        public async Task<IActionResult> Update_XJUser_Car(string id)
        {
            var xjdata = await _context.XJData.FirstOrDefaultAsync(u => u.Id == id);
            var MotorCodeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == xjdata.MotorCadeid);
            var XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == MotorCodeInfo.XJUserId && u.Typenum == 0);
            //获得用户车百路ID
            var XJUser_CBLID = XJUser.CBLId;

            //查询异常间隔时间表
            var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.Where(item_Time => !item_Time.IsDeleted).ToListAsync();
            var JGSJ = CarXJAbnormalTime_Data.FirstOrDefault().CarXJAbnormalTime;//异常时间
            var DW = CarXJAbnormalTime_Data.FirstOrDefault().Company;//单位

            //获得用户下的所有车队
            var MotorCodeInfo_List = await _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.XJUserId == XJUser.Id).ToListAsync();
            foreach (var item_MotorCode in MotorCodeInfo_List)
            {
                //获得XJData车队信息
                var query_XJData = await _context.XJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.MotorCadeid == item_MotorCode.Id);

                //调用：根据用户与车队获取终端
                var GetDataByTerminalsForMotor = await _SysService.GetDataByTerminalsForMotor(XJUser_CBLID, item_MotorCode.CBLId);
                //JArray json4 = (JArray)JsonConvert.DeserializeObject(GetDataByTerminalsForMotor);
                JObject json4 = (JObject)JsonConvert.DeserializeObject(GetDataByTerminalsForMotor);
                if (json4.Count == 0)
                {
                    continue;
                }
                var CarList = json4["response"]["data"].ToList();

                var NormalNum_Count = 0;//正常车辆数
                var AbnormalNum_Count = 0;//异常车辆数
                var ProcessNum_Count = 0;//异常未处理车辆数
                var NeedMaintainNum_Count = 0; //需要维护车辆数
                var NomaintainNum_Count = 0;//未安排维护车辆数


                //对比车百路与OA中的车辆，存在则更新，不存则从OA中删除-----------
                #region
                var CarAbnormal_List = _context.CarAbnormal.Where(u => !u.IsDeleted && u.XJDataID == query_XJData.Id).ToList();
                var ISNONULL_CarAbnormal_List = CarList.ToList();

                ////创建一个字典，作为容器
                //Dictionary<string, string> dic = new Dictionary<string, string>();
                ////循环往容器内加东西
                //foreach (var itemCBL in ISNONULL_CarAbnormal_List)
                //{
                //    dic.Add(itemCBL["TERMINALS_ID"].ToString(), itemCBL["TERMINALS_ID"].ToString());
                //}
                //foreach (var itemOA in CarAbnormal_List)
                //{
                //    //对比key后删除
                //    if (!dic.ContainsKey(itemOA.TerminalID))
                //    {
                //        //删除
                //        var entities = _context.CarAbnormal.Attach(itemOA);
                //        //Remove()起到了标记当前对象为删除状态，可以删除
                //        _context.CarAbnormal.Remove(itemOA);
                //    }
                //}

                // 创建一个HashSet来存储唯一的终端ID
                HashSet<string> terminalIds = new HashSet<string>();

                // 循环往容器内加东西
                foreach (var itemCBL in ISNONULL_CarAbnormal_List)
                {
                    terminalIds.Add(itemCBL["TERMINALS_ID"].ToString());
                }

                // 对比key后删除
                foreach (var itemOA in CarAbnormal_List)
                {
                    if (!terminalIds.Contains(itemOA.TerminalID))
                    {
                        // 删除
                        var entities = _context.CarAbnormal.Attach(itemOA);
                        _context.CarAbnormal.Remove(itemOA);
                    }
                }
                #endregion

                Stopwatch getLocation = new Stopwatch();
                getLocation.Start();

                List<string> terminalIdBatches = terminalIds
                                                .Select((id, index) => new { id, index })
                                                .GroupBy(x => x.index / 1000)
                                                .Select(g => string.Join(",", g.Select(x => x.id)))
                                                .ToList();

                List<JToken> motorCarLocationList = new List<JToken>();

                foreach (var batch in terminalIdBatches)
                {
                    string motorCarJson = await _SysService.GetTerminalsInfo(batch); // 按批次获取终端信息
                    JObject motorCarJsonObj = (JObject)JsonConvert.DeserializeObject(motorCarJson);

                    var responseData = motorCarJsonObj["response"]?["data"];
                    if (responseData != null)
                    {
                        motorCarLocationList.AddRange(responseData.ToList());
                    }
                }

                var TerminalIDs = motorCarLocationList
                .Select(carItem => Convert.ToString(carItem["TERMINALS_ID"]))
                .ToList();

                // 一次性查询满足条件的所有数据
                var carAbnormalEntities = await _context.CarAbnormal
                    .Where(u => TerminalIDs.Contains(u.TerminalID) && u.XJDataID == query_XJData.Id)
                    .ToListAsync();

                List<CarAbnormalAddDto> carAbnormalAddDtoList = new();

                foreach (var carItem in motorCarLocationList)
                {
                    string TerminalID = Convert.ToString(carItem["TERMINALS_ID"]);
                    //根据TerminaID与巡检ID去查询
                    var entity_CarAbnormal = carAbnormalEntities.FirstOrDefault(u => u.TerminalID == TerminalID);
                    if (!terminalIds.Contains(TerminalID))
                    {
                        AbnormalNum_Count += 1;
                        if (entity_CarAbnormal == null)
                        {
                            ProcessNum_Count += 1;

                            CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
                            {
                                TerminalID = carItem["TERMINALS_ID"].ToString(),//终端ID
                                SimID = carItem["SIM_ID"].ToString(),//Sim卡号
                                CarNum = carItem["DISPLAY_NAME"].ToString(),//车牌号
                                CarNumber = carItem["SELF_MADE_NUMBER"].ToString(),//自编号
                                MotorCadeInfoId = item_MotorCode.Id, //所属车队ID
                                CBLId = "",//车百路平台车辆ID                                     
                                YNAbnormal = "是",//是否异常
                                AbnormalType = "离线",//异常类型
                                AbnormalDate = Convert.ToDateTime("1900-01-01 00:00:00"),//异常时间
                                AbnormalDuration = 0,//异常时长
                                TimeUnit = DW,
                                FollowUp = "",//本次跟进情况
                                QThreemaintain = "",//前三次维护情况                           
                                XJDataID = query_XJData.Id,//巡检数据ID
                                Remarks = ""//备注

                            };
                            carAbnormalAddDtoList.Add(CarAbnormal);
                        }
                        else
                        {
                            if (entity_CarAbnormal.IsFollow == null)
                                ProcessNum_Count += 1;
                            else if (entity_CarAbnormal.IsFollow == "是")
                            {
                                NeedMaintainNum_Count += 1;
                                if (entity_CarAbnormal.IsMaintain != "已安排")
                                    NomaintainNum_Count += 1;
                            }
                        }
                    }
                    else
                    {
                        var DISPLAY_NAME = carItem["DISPLAY_NAME"];//车牌号
                        var LOCATION_TIME = carItem["LOCATION_TIME"];//位置
                        var IO_STATE = carItem["IO_STATE"];//正反转，if ((item.IO_STATE & 0x800) == 0x800) {sZhengFanZhuan = "反转";} else if ((item.IO_STATE & 0x1000) == 0x1000) {sZhengFanZhuan = "正转";}

                        var SPEED_SATELLITE = carItem["SPEED_SATELLITE"];//卫星速度
                        var SPEED_SENSOR = carItem["SPEED_SENSOR"];//传感器速度

                        var ACC_CHANGE_TIME = carItem["ACC_CHANGE_TIME"];//ACC开时，点火续时：当前时间
                        var ACCON_STATIC_FLAG = carItem["ACCON_STATIC_FLAG"];
                        var ACCON_STATIC_TIME = carItem["ACCON_STATIC_TIME"];//静止续时：当前时间
                        var VOLTAGE = carItem["VOLTAGE"];//电压

                        var STATE = carItem["STATE"];//不定位：STATE & 0x02 != 0x02 ，离线： STATE & 0x01 != 0x01

                        var LONGITUDE = carItem["LONGITUDE"];//经度
                        var LATITUDE = carItem["LATITUDE"];//纬度                        

                        //车百路终端最后一次传回的位置时间
                        var ssss = carItem["LOCATION_TIME"].ToString();//位置
                        var CBLLasTime = Convert.ToDateTime(ssss);
                        //当前时间
                        DateTime GetNowTime = DateTime.Now;
                        //目前已经离线的时长
                        System.TimeSpan T3 = GetNowTime - CBLLasTime;

                        //用车百路的TERMINALS_ID去查询OA,车队中有没有此车
                        //var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.TerminalID == item1["TERMINALS_ID"].ToString());
                        string AbnormalType = "";  //异常类型
                        string YNAbnormal = "";    //是否异常
                        DateTime? AbnormalDate = null;//异常时间
                        double getMinute = 0;
                        if (DW == "分钟")
                        {
                            getMinute = T3.TotalMinutes; //将这个天数转换成分钟, 返回值是double类型的
                            getMinute = Convert.ToInt32(getMinute);

                            //判断终端离线时间是否大于设置的异常间隔时间
                            if (getMinute > Convert.ToInt32(JGSJ))
                            {
                                //当为异常时，将异常车辆加入车辆异常表
                                AbnormalNum_Count += 1;
                                AbnormalType = "离线";//当间隔大于设定时间时，为离线
                                YNAbnormal = "是";
                                AbnormalDate = CBLLasTime;
                            }
                            else
                            {
                                //在不离线的基础之上，判断是否不定位                          
                                if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                                {
                                    AbnormalNum_Count += 1;
                                    AbnormalType = "不定位";
                                    YNAbnormal = "是";
                                    AbnormalDate = CBLLasTime;
                                }
                                else    //车辆正常时
                                {
                                    NormalNum_Count += 1;
                                    AbnormalType = "";//当为大于设定时间时，为离线
                                    YNAbnormal = "否";
                                    AbnormalDate = null;
                                    getMinute = 0;
                                }
                            }
                        }
                        else if (DW == "小时")
                        {
                            getMinute = T3.TotalHours; //将这个天数转换成小时, 返回值是double类型的
                            getMinute = Convert.ToInt32(getMinute);

                            //判断终端离线时间是否大于设置的异常间隔时间
                            if (getMinute > Convert.ToInt32(JGSJ))
                            {
                                //当为异常时，将异常车辆加入车辆异常表
                                AbnormalNum_Count += 1;
                                YNAbnormal = "是";
                                AbnormalDate = CBLLasTime;
                                AbnormalType = "离线";//当间隔大于设定时间时，为离线                                
                            }
                            else
                            {
                                if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                                {
                                    AbnormalNum_Count += 1;
                                    AbnormalType = "不定位";
                                    YNAbnormal = "是";
                                    AbnormalDate = CBLLasTime;
                                }
                                else    //车辆正常时
                                {
                                    NormalNum_Count += 1;
                                    AbnormalType = "";//当为大于设定时间时，为离线
                                    YNAbnormal = "否";
                                    AbnormalDate = null;
                                    getMinute = 0;
                                }
                            }
                        }
                        else if (DW == "天")
                        {
                            getMinute = T3.TotalDays; //将这个天数转换成天数, 返回值是double类型的（其实不必转换，因为t3默认就是天数） 得到：
                            getMinute = Convert.ToInt32(getMinute);

                            //判断终端离线时间是否大于设置的异常间隔时间
                            if (getMinute > Convert.ToInt32(JGSJ))
                            {
                                //当为异常时，将异常车辆加入车辆异常表
                                AbnormalNum_Count += 1;
                                AbnormalType = "离线";//当间隔大于设定时间时，为离线
                                YNAbnormal = "是";
                                AbnormalDate = CBLLasTime;
                            }
                            else
                            {
                                //在不离线的基础之上，判断是否不定位                            
                                if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                                {
                                    AbnormalNum_Count += 1;
                                    AbnormalType = "不定位";
                                    YNAbnormal = "是";
                                    AbnormalDate = CBLLasTime;
                                }
                                else  //车辆正常时
                                {
                                    NormalNum_Count += 1;
                                    AbnormalType = "";//当为大于设定时间时，为离线
                                    YNAbnormal = "否";
                                    AbnormalDate = null;
                                    getMinute = 0;
                                }
                            }
                        }

                        //更新数据【异常车辆】
                        //先查询车百路中此车队下是否存在此车
                        if (entity_CarAbnormal != null)
                        {
                            if (YNAbnormal == "是")
                            {
                                if (entity_CarAbnormal.IsFollow == null)
                                    ProcessNum_Count += 1;
                                else if (entity_CarAbnormal.IsFollow == "是")
                                {
                                    NeedMaintainNum_Count += 1;
                                    if (entity_CarAbnormal.IsMaintain != "已安排")
                                        NomaintainNum_Count += 1;
                                }
                            }
                            //如果此车存在则更新为车百路最新数据
                            entity_CarAbnormal.TerminalID = carItem["TERMINALS_ID"].ToString();//终端ID
                            entity_CarAbnormal.SimID = carItem["SIM_ID"].ToString();//Sim卡号
                            entity_CarAbnormal.CarNum = carItem["DISPLAY_NAME"].ToString();//车牌号
                            entity_CarAbnormal.CarNumber = carItem["SELF_MADE_NUMBER"].ToString();//自编号
                            entity_CarAbnormal.MotorCadeInfoId = item_MotorCode.Id;//所属车队ID

                            entity_CarAbnormal.CBLId = "";//车百路平台车辆ID

                            //entity_CarAbnormal.DriverTel = "";//司机联系电话
                            entity_CarAbnormal.YNAbnormal = YNAbnormal;//是否异常
                            entity_CarAbnormal.AbnormalType = AbnormalType;//异常类型

                            entity_CarAbnormal.AbnormalDate = CBLLasTime;//异常时间
                            entity_CarAbnormal.AbnormalDuration = Convert.ToInt32(getMinute);//异常时长
                            entity_CarAbnormal.TimeUnit = DW;

                            //entity_CarAbnormal.FollowUp = "";//本次跟进情况
                            entity_CarAbnormal.QThreemaintain = "";//前三次维护情况
                            entity_CarAbnormal.XJDataID = query_XJData.Id;//巡检数据ID
                                                                          //entity_CarAbnormal.Remarks = "";//备注
                            entity_CarAbnormal.UpdateTime = DateTime.Now;

                        }
                        else
                        {
                            if (YNAbnormal == "是")
                            {
                                ProcessNum_Count += 1;
                            }
                            //车百路中无此终端，则添加此车
                            CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
                            {
                                TerminalID = carItem["TERMINALS_ID"].ToString(),//终端ID
                                SimID = carItem["SIM_ID"].ToString(),//Sim卡号
                                CarNum = carItem["DISPLAY_NAME"].ToString(),//车牌号
                                CarNumber = carItem["SELF_MADE_NUMBER"].ToString(),//自编号
                                MotorCadeInfoId = query_XJData.MotorCadeid, //所属车队ID
                                CBLId = "",//车百路平台车辆ID                                     
                                YNAbnormal = YNAbnormal,//是否异常
                                AbnormalType = AbnormalType,//异常类型
                                AbnormalDate = CBLLasTime,//异常时间
                                AbnormalDuration = Convert.ToInt32(getMinute),//异常时长
                                TimeUnit = DW,
                                XJDataID = query_XJData.Id,//巡检数据ID
                            };
                            carAbnormalAddDtoList.Add(CarAbnormal);
                        }
                    }
                }

                await _CarAbnormalService.BatchAddAsync(carAbnormalAddDtoList);

                //优化后一次取所有终端数据



                //终端巡检车辆
                //foreach (var item in CarList)
                //{
                //    //创建List集合，用于存放车辆终端的TERMINALS_ID
                //    //List<String> list = new List<string>();  //0304
                //    string TerminalID = Convert.ToString(item["TERMINALS_ID"]);
                //    //list.Add(TerminalID);

                //    string json = JsonConvert.SerializeObject(TerminalID);//转为Json格式

                //    //根据TERMINALS_ID获取最后终端数据
                //    string rs_ZD = await _SysService.GetTerminalsInfo(TerminalID);  //0304     ID=578不返回数据
                //                                                              //        string rs_ZD = await _SysService.GetTerminalsInfo(TerminalID);
                //    JObject json5 = (JObject)JsonConvert.DeserializeObject(rs_ZD);
                //    var rs_ZDList = json5["response"]["data"].ToList();

                //    //根据TerminaID与巡检ID去查询
                //    var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.TerminalID == TerminalID && u.XJDataID == query_XJData.Id);

                //    if (rs_ZDList.Count == 0)
                //    {
                //        AbnormalNum_Count += 1;
                //        if (entity_CarAbnormal == null)
                //        {
                //            ProcessNum_Count += 1;
                //            string rs_ZDXX = await _SysService.GetDataFrom(TerminalID);  //0304     ID=578不返回数据
                //            JObject json6 = (JObject)JsonConvert.DeserializeObject(rs_ZDXX);
                //            var rs_ZDXXList = json6["data"].ToList();

                //            //循环终端
                //            foreach (var item1 in rs_ZDXXList)
                //            {
                //                CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
                //                {
                //                    TerminalID = item1["TERMINALS_ID"].ToString(),//终端ID
                //                    SimID = item1["SIM_ID"].ToString(),//Sim卡号
                //                    CarNum = item1["DISPLAY_NAME"].ToString(),//车牌号
                //                    CarNumber = item1["SELF_MADE_NUMBER"].ToString(),//自编号
                //                    MotorCadeInfoId = item_MotorCode.Id, //所属车队ID
                //                    CBLId = "",//车百路平台车辆ID                                     
                //                    YNAbnormal = "是",//是否异常
                //                    AbnormalType = "离线",//异常类型
                //                    AbnormalDate = Convert.ToDateTime("1900-01-01 00:00:00"),//异常时间
                //                    AbnormalDuration = 0,//异常时长
                //                    TimeUnit = DW,
                //                    FollowUp = "",//本次跟进情况
                //                    QThreemaintain = "",//前三次维护情况                           
                //                    XJDataID = query_XJData.Id,//巡检数据ID
                //                    Remarks = ""//备注

                //                };
                //                var CarAbnormalResult = await _CarAbnormalService.AddAsync(CarAbnormal);
                //            }
                //        }
                //        else
                //        {
                //            if (entity_CarAbnormal.IsFollow == null)
                //                ProcessNum_Count += 1;
                //            else if (entity_CarAbnormal.IsFollow == "是")
                //            {
                //                NeedMaintainNum_Count += 1;
                //                if (entity_CarAbnormal.IsMaintain != "已安排")
                //                    NomaintainNum_Count += 1;
                //            }
                //        }
                //    }
                //    else
                //    {
                //        //循环终端
                //        foreach (var item1 in rs_ZDList)
                //        {
                //            var DISPLAY_NAME = item1["DISPLAY_NAME"];//车牌号
                //            var LOCATION_TIME = item1["LOCATION_TIME"];//位置
                //            var IO_STATE = item1["IO_STATE"];//正反转，if ((item.IO_STATE & 0x800) == 0x800) {sZhengFanZhuan = "反转";} else if ((item.IO_STATE & 0x1000) == 0x1000) {sZhengFanZhuan = "正转";}

                //            var SPEED_SATELLITE = item1["SPEED_SATELLITE"];//卫星速度
                //            var SPEED_SENSOR = item1["SPEED_SENSOR"];//传感器速度

                //            var ACC_CHANGE_TIME = item1["ACC_CHANGE_TIME"];//ACC开时，点火续时：当前时间
                //            var ACCON_STATIC_FLAG = item1["ACCON_STATIC_FLAG"];
                //            var ACCON_STATIC_TIME = item1["ACCON_STATIC_TIME"];//静止续时：当前时间
                //            var VOLTAGE = item1["VOLTAGE"];//电压

                //            var STATE = item1["STATE"];//不定位：STATE & 0x02 != 0x02 ，离线： STATE & 0x01 != 0x01

                //            var LONGITUDE = item1["LONGITUDE"];//经度
                //            var LATITUDE = item1["LATITUDE"];//纬度                        

                //            //车百路终端最后一次传回的位置时间
                //            var ssss = item1["LOCATION_TIME"].ToString();//位置
                //            var CBLLasTime = Convert.ToDateTime(ssss);
                //            //当前时间
                //            DateTime GetNowTime = DateTime.Now;
                //            //目前已经离线的时长
                //            System.TimeSpan T3 = GetNowTime - CBLLasTime;

                //            //用车百路的TERMINALS_ID去查询OA,车队中有没有此车
                //            //var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.TerminalID == item1["TERMINALS_ID"].ToString());
                //            string AbnormalType = "";  //异常类型
                //            string YNAbnormal = "";    //是否异常
                //            DateTime? AbnormalDate = null;//异常时间
                //            double getMinute = 0;
                //            if (DW == "分钟")
                //            {
                //                getMinute = T3.TotalMinutes; //将这个天数转换成分钟, 返回值是double类型的
                //                getMinute = Convert.ToInt32(getMinute);

                //                //判断终端离线时间是否大于设置的异常间隔时间
                //                if (getMinute > Convert.ToInt32(JGSJ))
                //                {
                //                    //当为异常时，将异常车辆加入车辆异常表
                //                    AbnormalNum_Count += 1;
                //                    AbnormalType = "离线";//当间隔大于设定时间时，为离线
                //                    YNAbnormal = "是";
                //                    AbnormalDate = CBLLasTime;
                //                }
                //                else
                //                {
                //                    //在不离线的基础之上，判断是否不定位                          
                //                    if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                //                    {
                //                        AbnormalNum_Count += 1;
                //                        AbnormalType = "不定位";
                //                        YNAbnormal = "是";
                //                        AbnormalDate = CBLLasTime;
                //                    }
                //                    else    //车辆正常时
                //                    {
                //                        NormalNum_Count += 1;
                //                        AbnormalType = "";//当为大于设定时间时，为离线
                //                        YNAbnormal = "否";
                //                        AbnormalDate = null;
                //                        getMinute = 0;
                //                    }
                //                }
                //            }
                //            else if (DW == "小时")
                //            {
                //                getMinute = T3.TotalHours; //将这个天数转换成小时, 返回值是double类型的
                //                getMinute = Convert.ToInt32(getMinute);

                //                //判断终端离线时间是否大于设置的异常间隔时间
                //                if (getMinute > Convert.ToInt32(JGSJ))
                //                {
                //                    //当为异常时，将异常车辆加入车辆异常表
                //                    AbnormalNum_Count += 1;
                //                    YNAbnormal = "是";
                //                    AbnormalDate = CBLLasTime;
                //                    AbnormalType = "离线";//当间隔大于设定时间时，为离线                                
                //                }
                //                else
                //                {
                //                    if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                //                    {
                //                        AbnormalNum_Count += 1;
                //                        AbnormalType = "不定位";
                //                        YNAbnormal = "是";
                //                        AbnormalDate = CBLLasTime;
                //                    }
                //                    else    //车辆正常时
                //                    {
                //                        NormalNum_Count += 1;
                //                        AbnormalType = "";//当为大于设定时间时，为离线
                //                        YNAbnormal = "否";
                //                        AbnormalDate = null;
                //                        getMinute = 0;
                //                    }
                //                }
                //            }
                //            else if (DW == "天")
                //            {
                //                getMinute = T3.TotalDays; //将这个天数转换成天数, 返回值是double类型的（其实不必转换，因为t3默认就是天数） 得到：
                //                getMinute = Convert.ToInt32(getMinute);

                //                //判断终端离线时间是否大于设置的异常间隔时间
                //                if (getMinute > Convert.ToInt32(JGSJ))
                //                {
                //                    //当为异常时，将异常车辆加入车辆异常表
                //                    AbnormalNum_Count += 1;
                //                    AbnormalType = "离线";//当间隔大于设定时间时，为离线
                //                    YNAbnormal = "是";
                //                    AbnormalDate = CBLLasTime;
                //                }
                //                else
                //                {
                //                    //在不离线的基础之上，判断是否不定位                            
                //                    if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                //                    {
                //                        AbnormalNum_Count += 1;
                //                        AbnormalType = "不定位";
                //                        YNAbnormal = "是";
                //                        AbnormalDate = CBLLasTime;
                //                    }
                //                    else  //车辆正常时
                //                    {
                //                        NormalNum_Count += 1;
                //                        AbnormalType = "";//当为大于设定时间时，为离线
                //                        YNAbnormal = "否";
                //                        AbnormalDate = null;
                //                        getMinute = 0;
                //                    }
                //                }
                //            }

                //            //更新数据【异常车辆】
                //            //先查询车百路中此车队下是否存在此车
                //            if (entity_CarAbnormal != null)
                //            {
                //                if (YNAbnormal == "是")
                //                {
                //                    if (entity_CarAbnormal.IsFollow == null)
                //                        ProcessNum_Count += 1;
                //                    else if (entity_CarAbnormal.IsFollow == "是")
                //                    {
                //                        NeedMaintainNum_Count += 1;
                //                        if (entity_CarAbnormal.IsMaintain != "已安排")
                //                            NomaintainNum_Count += 1;
                //                    }
                //                }
                //                //如果此车存在则更新为车百路最新数据
                //                entity_CarAbnormal.TerminalID = item1["TERMINALS_ID"].ToString();//终端ID
                //                entity_CarAbnormal.SimID = item1["SIM_ID"].ToString();//Sim卡号
                //                entity_CarAbnormal.CarNum = item1["DISPLAY_NAME"].ToString();//车牌号
                //                entity_CarAbnormal.CarNumber = item1["SELF_MADE_NUMBER"].ToString();//自编号
                //                entity_CarAbnormal.MotorCadeInfoId = item_MotorCode.Id;//所属车队ID

                //                entity_CarAbnormal.CBLId = "";//车百路平台车辆ID

                //                //entity_CarAbnormal.DriverTel = "";//司机联系电话
                //                entity_CarAbnormal.YNAbnormal = YNAbnormal;//是否异常
                //                entity_CarAbnormal.AbnormalType = AbnormalType;//异常类型

                //                entity_CarAbnormal.AbnormalDate = CBLLasTime;//异常时间
                //                entity_CarAbnormal.AbnormalDuration = Convert.ToInt32(getMinute);//异常时长
                //                entity_CarAbnormal.TimeUnit = DW;

                //                //entity_CarAbnormal.FollowUp = "";//本次跟进情况
                //                entity_CarAbnormal.QThreemaintain = "";//前三次维护情况
                //                entity_CarAbnormal.XJDataID = query_XJData.Id;//巡检数据ID
                //                                                              //entity_CarAbnormal.Remarks = "";//备注
                //                entity_CarAbnormal.UpdateTime = DateTime.Now;

                //            }
                //            else
                //            {
                //                if (YNAbnormal == "是")
                //                {
                //                    ProcessNum_Count += 1;
                //                }
                //                //车百路中无此终端，则添加此车
                //                CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
                //                {
                //                    TerminalID = item1["TERMINALS_ID"].ToString(),//终端ID
                //                    SimID = item1["SIM_ID"].ToString(),//Sim卡号
                //                    CarNum = item1["DISPLAY_NAME"].ToString(),//车牌号
                //                    CarNumber = item1["SELF_MADE_NUMBER"].ToString(),//自编号
                //                    MotorCadeInfoId = query_XJData.MotorCadeid, //所属车队ID
                //                    CBLId = "",//车百路平台车辆ID                                     
                //                    YNAbnormal = YNAbnormal,//是否异常
                //                    AbnormalType = AbnormalType,//异常类型
                //                    AbnormalDate = CBLLasTime,//异常时间
                //                    AbnormalDuration = Convert.ToInt32(getMinute),//异常时长
                //                    TimeUnit = DW,
                //                    XJDataID = query_XJData.Id,//巡检数据ID
                //                };
                //                var CarAbnormalResult = await _CarAbnormalService.AddAsync(CarAbnormal);
                //            }
                //        }
                //    }
                //}
                getLocation.Stop();
                Double spantimeGetLocation = getLocation.ElapsedMilliseconds / 1000.00;
                log.Info("获取定位耗时===========》》》:" + spantimeGetLocation.ToString());

                //更新车队表【更新时间，车队车辆数】
                item_MotorCode.UpdateTime = DateTime.Now;
                item_MotorCode.CarNum = CarList.Count;

                //更新 总车辆数, 正常车辆数, 异常车辆数, 未处理车辆数
                query_XJData.XJDate = DateTime.Now.ToString();//上次沟通时间
                query_XJData.UpdateTime = DateTime.Now;
                query_XJData.SumNum = CarList.Count.ToString();//总车辆数
                query_XJData.NormalNum = NormalNum_Count.ToString();//正常车辆数
                query_XJData.AbnormalNum = AbnormalNum_Count.ToString();//异常车辆数
                query_XJData.ProcessNum = ProcessNum_Count.ToString();//未处理车辆数
                query_XJData.CarNum = NeedMaintainNum_Count; //需要维护车辆数
                query_XJData.NomaintainNum = NomaintainNum_Count.ToString();//未安排维护车辆数
            }
            Stopwatch sw = new Stopwatch();
            sw.Start();
            int x = await _context.SaveChangesAsync();
            sw.Stop();
            Double spantime1 = sw.ElapsedMilliseconds / 1000.00;
            log.Info("保存耗时===========》》》:" + spantime1.ToString());

            return Json(x);
        }

        /// <summary>
        /// 客户级别
        /// </summary>
        /// <param name="q"></param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetcostomerLevel(string q)
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };

            var result = await _xjdataService.SearchcostomerLevel(filter, q);
            var depts = new
            {
                results = result.Select(x => new { id = x.Id, text = x.CostomerType })
            };
            return Json(depts);
        }

        /// <summary>
        /// 异常类型
        /// </summary>
        /// <param name="q"></param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetAbnormalType()
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };

            string typegroupcode = "AbnormalType";
            var result = await _xjdataService.SearchAbnormalType(filter,typegroupcode);
            var depts = new
            {
                results = result.Select(x => new { id = x.Id, text = x.TypeName })
            };
            return Json(depts);
        }

        /// <summary>
        /// 区域
        /// </summary>
        /// <param name="q"></param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetareaName(string q)
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };

            var result = await _xjdataService.SearchareaName(filter, q);
            var depts = new
            {
                results = result.Select(x => new { id = x.Id, text = x.TypeName })
            };
            return Json(depts);
        }

        /// <summary>
        /// 巡检区域
        /// </summary>
        /// <param name="q"></param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetxJAreaName(string q)
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };

            var result = await _xjdataService.SearchxJAreaName(filter, q);
            var depts = new
            {
                results = result.Select(x => new { id = x.Id, text = x.XJAreaName })
            };
            return Json(depts);
        }


        /// <summary>
        /// 账号名称
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetloginName()
        {
            var result = await _xjdataService.SearchloginName();
            return Json(result);
        }

        /// <summary>
        /// 车队名称
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetmotorCadeName1()
        {
            var result = await _xjdataService.SearchmotorCadeName();
            return Json(result);
        }

        /// <summary>
        /// 客户名称
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetcostomerName()
        {
            var result = await _xjdataService.SearchcostomerName();
            return Json(result);
        }

        /// <summary>
        /// 车辆名称
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetcarNum(string ID)
        {
            var result = await _xjdataService.SearchcarNum(ID);
            return Json(result);
        }

        /// <summary>
        /// 车辆名称Y
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetcarNumY(string ID)
        {
            var result = await _xjdataService.SearchcarNumY(ID);
            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel1(XJDataFilters filter)
        {
            var data = await _xjdataService.xjdataImportExcel(filter);

            return Json(data);
        }


        public string BMaptranslate(string Latitude, string Longitude)
        {

           
            //百度坐标转换API
            string path = "http://api.map.baidu.com/ag/coord/convert?from=0&to=4&x=" + Longitude + "&y=" + Latitude + "";


            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(path);
            webRequest.Method = "GET";
            HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
            StreamReader sr = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8);

            string strJson = sr.ReadToEnd();

            JavaScriptSerializer js = new JavaScriptSerializer();
            JObject jObject = (JObject)JsonConvert.DeserializeObject(strJson);
            var error = jObject["error"].ToString();
            MapConvert mc = js.Deserialize<MapConvert>(strJson);
            if (error == "0")
            {
                string lon = mc.x;
                string lat = mc.y;

                //进行Base64解码
                byte[] xBuffer = Convert.FromBase64String(lon);
                string strX = Encoding.UTF8.GetString(xBuffer, 0, xBuffer.Length);

                byte[] yBuffer = Convert.FromBase64String(lat);
                string strY = Encoding.UTF8.GetString(yBuffer, 0, yBuffer.Length);

                string strB = strX + "," + strY;
                return strB;
            }
            else
            {
                string strB = "获取失败";
                return strB;
            }

        }

    }
    public class MapConvert
    {
        public string error { get; set; }
        public string x { get; set; }
        public string y { get; set; }
    }
}



