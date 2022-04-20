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
using JC.Core.Interfaces.Sys;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using JC.Core.Models.CBLModel;
using Newtonsoft.Json.Linq;
using HanSa.Core.Infrastructure.Utilities;
using JC.Core.Data.Entity;
using JC.Core.Models.BasicData;
using System.Collections;
using JC.Core.Data;
using Microsoft.EntityFrameworkCore;
using JC.Core.Models.XJData;
using JC.Core.Interfaces.XJData;
using System.ComponentModel;
using System.IO;
using JC.Core.Models.YjCar;
using static JC.Core.Data.Entity.YjCarEntity;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 油检用户
    /// </summary>
    [Description("油检用户控制器")]
    [Authorize]
    public class YJUserController : Controller
    {
        private readonly ISysService _sysService;
        private readonly ITypeService _typeService;
        private readonly IYJUserService _yjuserService;
        private readonly IMotorCadeInfoService _motorCadeInfoService;
        private readonly ICarInfoService _carInfoService;
        private readonly IXJDataService _XJDataService;
        private readonly ICarAbnormalService _CarAbnormalService;
        private readonly IHistoryContactsService _HistoryContactsService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        static readonly HttpClient Client = new HttpClient();
        private readonly IUserService _userService;

        public YJUserController(IYJUserService yjuserService,
            IMapper mapper, ISysService sysService,
            ITypeService typeService,
            IMotorCadeInfoService motorCadeInfoService,
            ICarInfoService carInfoService,
            IXJDataService XJDataService,
            ICarAbnormalService CarAbnormalService,
            IHistoryContactsService HistoryContactsService,
            MySQLContext contextSvc, IUserService userSvc)
        {
            _yjuserService = yjuserService;
            _mapper = mapper;
            _sysService = sysService;
            _typeService = typeService;
            _motorCadeInfoService = motorCadeInfoService;
            _carInfoService = carInfoService;
            _XJDataService = XJDataService;
            _CarAbnormalService = CarAbnormalService;
            _HistoryContactsService = HistoryContactsService;
            _context = contextSvc;
            _userService = userSvc;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("巡检用户-首页")]
        public IActionResult Index()
        {
            //2020-6-8权限：查看、处理、操作记录若没有权限，则不用显示此列
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "YJUser", "Select");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "YJUser", "Edit");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Edit = Edit;

            //操作记录
            var recordurl2 = string.Format("/{0}/{1}", "YJUser", "YJUser_DataLog");
            var DataLog = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.DataLog = DataLog;
            return View();
        }


        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("巡检用户-添加页面")]
        public IActionResult Add()
        {
            var dto = new XJUserAddDto();
            dto.AddId = Guid.NewGuid().ToString("N");
            return View(dto);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("油检车辆-添加页面")]
        public IActionResult AddCar()
        {
            return View(new YjCarDto());
        }

        /// <summary>
        /// 车百路车辆列表
        /// </summary>
        /// <returns></returns>
        [Description("油检用户-车百路车辆列表")]
        public IActionResult CarIndex(string cdid,string yhid,string userid)
        {
            @ViewBag.cdid = cdid;
            @ViewBag.yhid = yhid;
            @ViewBag.userid = userid;
            return View();
        }

        /// <summary>
        /// 批量修改油检车辆信息
        /// </summary>
        /// <returns></returns>
        [Description("油检用户-批量修改油检车辆信息")]
        public IActionResult Editcar()
        {
            return View(new YjCarDto());
        }

        /// <summary>
        /// 修改油检车辆信息
        /// </summary>
        /// <returns></returns>
        [Description("油检用户-修改油检车辆信息")]
        public IActionResult Editsinglecar()
        {
            return View(new YjCarDto());
        }

        /// <summary>
        /// 车百路车辆列表
        /// </summary>
        /// <returns></returns>
        [Description("油检用户-车百路车辆列表")]
        [IgnoreRightFilter]
        public IActionResult UserCarIndex(string id)
        {
            @ViewBag.id = id;
            return View();
        }

        /// <summary>
        /// 获取车百路用户列表
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCBLUsers(string userName)
        {
            var result = await _sysService.GetCBLUsers(userName);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(result);
            return Json(new { value = json1["response"]["data"] });
        }

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetUserInfo(string userId)
        {
            string rs = await _sysService.GetUserInfo(userId);
            //JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);
            //return Json(json1);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);
            return Json(new { value = json1["response"]["data"] });
        }

        /// <summary>
        /// 获取车队信息
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetMotorCade(string motorCadeId)
        {
            string rs = await _sysService.GetMotorCade(motorCadeId);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);
            return Json(json1);
        }

        /// <summary>
        /// 获取用户关联车辆
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetRelationByUserID(string userId)
        {
            string rs = await _sysService.GetRelationByUserID(userId);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);
            return Json(new { value = json1["response"]["data"] });
        }

        /// <summary>
        /// 根据用户与车队获取终端
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="motorCadeId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetDataByTerminalsForMotor(string userId, string motorCadeId)
        {
            string rs = await _sysService.GetRelationByUserID(userId);
            TerminalsList terminalsList = JsonConvert.DeserializeObject<TerminalsList>(rs);

            return Json(terminalsList.Rows);
        }


        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("巡检用户-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _yjuserService.FindAsync(id);

            var model = _mapper.Map<XJUserDto, XJUserUpdateDto>(dto);

            //获取车百路最新信息
            string rs = await _sysService.GetUserInfo(model.CBLId);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);
            //获取最新名称
            model.CostomerName = json1["response"]["data"][0]["USER_NICKNAME"].ToString();
            //Console.WriteLine(json1["rows"][0]["USER_NICKNAME"]);
            model.EndDatestring = model.EndDate != null ? Convert.ToDateTime(model.EndDate).ToString("yyyy-MM-dd") : "";

            return View(model);
        }

        /// <summary>
        /// 获取最新车队信息
        /// </summary>
        /// <param name="xjUserId"></param>
        /// <returns></returns>
        public async Task<IActionResult> EditMotorCode(string xjUserId, string cblId)
        {
            string rs = await _sysService.GetRelationByUserID(cblId);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);
            Hashtable ht = new Hashtable();
            List<MotorCadeInfoAddDto> returnlist = new List<MotorCadeInfoAddDto>();
            //更新最新车队信息
            for (int i = 0; i < json1["response"]["data"].Count(); i++)
            {
                if (ht.ContainsKey(json1["response"]["data"][i]["MOTORCADE_ID"]))
                {
                    continue;
                }
                else
                {
                    ht.Add(json1["response"]["data"][i]["MOTORCADE_ID"], i);
                    var motorCade = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == json1["response"]["data"][i]["MOTORCADE_ID"].ToString() && x.XJUserId == xjUserId);
                    //MotorCadeInfoDto motorCade = await _motorCadeInfoService.FindByCBLId(json1["rows"][i]["MOTORCADE_ID"].ToString());
                    //获取最新车队信息
                    string cblmotorCade = await _sysService.GetMotorCade(json1["response"]["data"][i]["MOTORCADE_ID"].ToString());
                    JObject cblMotorCadeJson = (JObject)JsonConvert.DeserializeObject(cblmotorCade);
                    var carSum = await _sysService.GetMotorCadeCarSum(cblId, json1["response"]["data"][i]["MOTORCADE_ID"].ToString());
                    
                    MotorCadeInfoAddDto motorCadeInfoAdd = new MotorCadeInfoAddDto();
                    motorCadeInfoAdd.XJUserId = xjUserId;
                    motorCadeInfoAdd.CarNum = carSum;
                    motorCadeInfoAdd.MotorCadeName = cblMotorCadeJson["data"][0]["MOTORCADE_NAME"].ToString();
                    motorCadeInfoAdd.CBLId = cblMotorCadeJson["data"][0]["MOTORCADE_ID"].ToString();
                    motorCadeInfoAdd.isneedle = "否";
                    motorCadeInfoAdd.yjcar = "点击选择";

                    if (motorCade != null )
                    {
                        if (motorCade.XJUserId == xjUserId)
                        {
                            motorCadeInfoAdd.MotorCadeArea = motorCade.MotorCadeArea;
                            motorCadeInfoAdd.MotorCadeName = cblMotorCadeJson["data"][0]["MOTORCADE_NAME"].ToString();
                            motorCadeInfoAdd.CarNum = carSum;
                            motorCadeInfoAdd.MotorCadeTel = motorCade.MotorCadeTel;
                            motorCadeInfoAdd.Remarks = motorCade.Remarks;
                            motorCade.MotorCadeName = cblMotorCadeJson["data"][0]["MOTORCADE_NAME"].ToString();
                            motorCade.CarNum = carSum;
                            var updatedto = _mapper.Map<MotorCadeInfoEntity, MotorCadeInfoUpdateDto>(motorCade);
                            motorCadeInfoAdd.isneedle = "是";
                            await _motorCadeInfoService.UpdateAsync(updatedto);

                            var yjclnum = await _context.YjCar.Where(x => !x.IsDeleted && x.CBL_MotorcadeId == motorCade.CBLId && x.IsNeedle && x.UserId == xjUserId).ToListAsync();
                            motorCadeInfoAdd.yjcar = "已选择" + yjclnum.Count.ToString() + "辆";
                        }                        
                    }
                    returnlist.Add(motorCadeInfoAdd);
                }

            }
            //获取最新车队
            MotorCadeInfoFilters filters = new MotorCadeInfoFilters();
            filters.page = 1;
            filters.rows = 100;

            PagedResult<MotorCadeInfoAddDto> pList = new PagedResult<MotorCadeInfoAddDto>();
            pList.rows = returnlist.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList();
            pList.pagesize = filters.rows;
            pList.page = filters.page;
            pList.records = returnlist.Count;
            return Json(pList);
        }

        /// <summary>
        /// 添加油检车辆
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCar(YjCarDto dto)
        {
            var username = User.Identity.GetLoginUserName();
            dto.Creator = username;
            var result = await _yjuserService.AddCarAsync(dto);
            if (!string.IsNullOrEmpty(result))
            {
                return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }
        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("巡检用户-添加操作")]
        public async Task<IActionResult> Add(XJUserAddDto dto, string postData)
        {
            var username = User.Identity.GetLoginUserName();
            if (ModelState.IsValid)
            {
                dto.Creator = username;
                var result = await _yjuserService.AddAsync(dto);
                var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == result);
                //添加老板历史联系人电话
                HistoryContactsAddDto HistoryContacts_XJUser = new HistoryContactsAddDto()
                {
                    Name = dto.CBLAccount,
                    Tel = dto.BossTel,
                    NowTime = null,
                    ReasonChange = null,
                    AlteredPerson = dto.Business,
                    IdentificationType = "老板",//标识类型
                    XJUserID = result//巡检用户ID
                };
                var result_XJUser = await _HistoryContactsService.AddAsync(HistoryContacts_XJUser);

                if (result.IsNotBlank())
                {
                    //添加车队
                    #region
                    List<MotorCadeInfoAddDto> motorCadeInfos = JsonHelper.DeserializeJsonToList<MotorCadeInfoAddDto>(postData);
                    for (int i = 0; i < motorCadeInfos.Count; i++)
                    {
                        if (motorCadeInfos[i].isneedle == "true")
                        {
                            //< span class=\"editable inline-edit-cell\"><div class=\"customelement\" id=\"1_isneedle\" name=\"isneedle\"><input id=\"check1\" class=\"input form-control\" type=\"checkbox\" checked=\"checked\"></div></span>
                            //< span class=\"editable inline-edit-cell\"><div class=\"customelement\" id=\"2_isneedle\" name=\"isneedle\"><input id=\"check2\" class=\"input form-control\" type=\"checkbox\" checked=\"checked\"></div></span>
                            motorCadeInfos[i].XJUserId = result;
                            motorCadeInfos[i].Creator = username;
                            var mResult = await _motorCadeInfoService.AddAsync(motorCadeInfos[i]);
                            if (motorCadeInfos[i].yjcar != "点击选择") //之前的判断逻辑:（=="点击选择"）
                            {
                                var cdcblid = await _motorCadeInfoService.FindAsync(mResult);

                                //添加油检车辆
                                List<YjCarDto> yjcar = JsonHelper.DeserializeJsonToList<YjCarDto>(motorCadeInfos[i].CheckedyjCar);
                                
                                for (int j = 0; j < yjcar.Count; j++)
                                {
                                    yjcar[j].UserId = result;
                                    yjcar[j].Creator = username;
                                    yjcar[j].Business = dto.Business;
                                    yjcar[j].CustomerType = dto.UserType;
                                    yjcar[j].CustomerLevel = dto.CostomerTypeName;
                                    yjcar[j].BoosPhoneNum = dto.BossTel;
                                    yjcar[j].Account = mResult;
                                    yjcar[j].MotorcadeContacts = motorCadeInfos[i].MotorCadeTel;
                                    var yjCarResult = await _yjuserService.AddcarsAsync(yjcar[j], motorCadeInfos[i].MotorCadeArea);
                                }

                                #region---lxw于2022/4/11注释，这里逻辑会把没有选择的车队下的车辆加入油检车辆，造成油检车辆过多，油检任务错误------
                                /*//车百路：获取车队信息
                                var GetMotorCade = await _sysService.GetMotorCade(cdcblid.CBLId);
                                JObject json_GetMotorCade = (JObject)JsonConvert.DeserializeObject(GetMotorCade);
                                var USER_ID = json_GetMotorCade["data"][0]["USER_ID"].ToString();
                                //获取车队下的车辆
                                string rs_GetUserAndCar = await _sysService.GetDataByTerminalsForMotor(userentity.CBLId, cdcblid.CBLId);
                                JObject json4 = (JObject)JsonConvert.DeserializeObject(rs_GetUserAndCar);
                                //JArray json4 = (JArray)JsonConvert.DeserializeObject(rs_GetUserAndCar);
                                var CarList = json4["response"]["data"].ToList();
                                List<YjCarDto> returnlist = new List<YjCarDto>();
                                var aaa = 0;
                                foreach (var item in CarList)
                                {
                                    string simid = item["SIM_ID"].ToString();
                                    string rs_ZDXX = await _sysService.GetDataFrom(item["TERMINALS_ID"].ToString());  //0304     ID=578不返回数据
                                    if (!rs_ZDXX.Contains("出现错误"))
                                    {
                                        JObject json3 = (JObject)JsonConvert.DeserializeObject(rs_ZDXX);
                                        YjCarDto yjcardto = new YjCarDto();
                                        yjcardto.Id = aaa.ToString();
                                        yjcardto.TerminalId = json3["data"][0]["TERMINALS_ID"].ToString();
                                        yjcardto.CarNum = json3["data"][0]["DISPLAY_NAME"].ToString();
                                        yjcardto.CustomerType = dto.UserType;
                                        yjcardto.CustomerLevel = dto.CostomerTypeName;
                                        yjcardto.MotorcadeContacts = motorCadeInfos[i].MotorCadeTel;
                                        yjcardto.Region = motorCadeInfos[i].MotorCadeArea;
                                        yjcardto.BoosPhoneNum = dto.BossTel;
                                        yjcardto.Business = dto.Business;
                                        yjcardto.CommunicateDays = dto.CommunicateDays;
                                        yjcardto.MaintainDays = dto.MaintainDays;
                                        yjcardto.SelfMadeNumber = json3["data"][0]["SELF_MADE_NUMBER"].ToString();
                                        yjcardto.DrivePhoneNum = "";
                                        yjcardto.MotorcadeName = json_GetMotorCade["data"][0]["MOTORCADE_NAME"].ToString();
                                        yjcardto.CBLMotorcadeId = cdcblid.CBLId;
                                        yjcardto.IsNeedle = true;
                                        yjcardto.IsNeedlestring = "是";
                                        yjcardto.IsPumpCar = false;
                                        yjcardto.IsPumpCarstring = "否";
                                        yjcardto.SimId = item["SIM_ID"].ToString();
                                        yjcardto.Account = mResult;
                                        yjcardto.Remarks = dto.Remarks;
                                        var yjcarid = await _yjuserService.AddcarsAsync(yjcardto, motorCadeInfos[i].MotorCadeArea);
                                    }
                                }*/
                                #endregion
                            }
                           /* else 不需要的逻辑 于2022/4/11注释
                            {
                                var carquery =  _context.YjCar.Where(x => !x.IsDeleted && x.UserId == userentity.Id && x.CBL_MotorcadeId == motorCadeInfos[i].CBLId);
                                foreach (var carentity in carquery) 
                                {
                                    carentity.CustomerType = dto.UserType;
                                    carentity.CustomerLevel = dto.CostomerTypeName;
                                    carentity.MotorcadeContacts = motorCadeInfos[i].MotorCadeTel;
                                    carentity.Region = motorCadeInfos[i].MotorCadeArea;
                                    carentity.BoosPhoneNum = dto.BossTel;
                                    carentity.Business = dto.Business;
                                    carentity.CommunicateDays = dto.CommunicateDays;
                                    carentity.MaintainDays = dto.MaintainDays;
                                    carentity.Remarks = dto.Remarks;
                                }
                            }*/

                            //添加车队历史联系人电话
                            HistoryContactsAddDto HistoryContacts_MotorCadeInfo = new HistoryContactsAddDto()
                            {
                                Name = motorCadeInfos[i].MotorCadeName,//车队名称
                                Tel = motorCadeInfos[i].MotorCadeTel,//车队车队联系人电话
                                NowTime = null,
                                ReasonChange = null,
                                AlteredPerson = dto.Business,//
                                IdentificationType = "车队",//标识类型
                                MOtorCadeInfoID = mResult//车队ID
                            };
                            var result_MotorCadeInfo = await _HistoryContactsService.AddAsync(HistoryContacts_MotorCadeInfo);
                            #endregion

                            //添加车辆
                            #region-----以前已注释的逻辑---------------------------

                            //string rs_Car = await _sysService.GetRelationByUserID(dto.CBLId);
                            //TerminalsList terminalsList = JsonConvert.DeserializeObject<TerminalsList>(rs_Car);
                            //foreach (Terminals t in terminalsList.Rows)
                            //{
                            //    if (t.MOTORCADE_ID.Equals(motorCadeInfos[i].CBLId))
                            //    {
                            //        CarInfoAddDto carInfo = new CarInfoAddDto
                            //        {
                            //            CBLId = t.TERMINALS_ID.ToString(),
                            //            TerminalID = t.TERMINALS_ID.ToString(),
                            //            SimID = t.SIM_ID,
                            //            CarNum = t.DISPLAY_NAME,
                            //            MotorCadeInfoId = mResult,
                            //            MotorCadeInfoName = motorCadeInfos[i].MotorCadeName
                            //        };
                            //        Terminals terminals = await _sysService.GetSingleTerminalInfo(carInfo.SimID);
                            //        carInfo.CarNumber = terminals.DEVICE_ID;
                            //        await _carInfoService.AddAsync(carInfo);
                            //    }
                            //}

                            //添加巡检数据

                            ////获取车队信息
                            //string rs = await _sysService.GetMotorCade(motorCadeInfos[i].CBLId);
                            //JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);
                            //var User_ID = json1["data"][0]["USER_ID"].ToString();
                            #endregion



                            var NormalNum_Count = 0;//正常车辆数
                            var AbnormalNum_Count = 0;//异常车辆数

                            //查询巡检用户表
                            //var XJUser_Data = await _context.XJUser.Where(item => !item.IsDeleted && item.Id == result).ToListAsync();
                            var type_xJAreaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.AreaName == motorCadeInfos[i].MotorCadeArea);

                            #region---------------------------下调用接口部分做抛出异常处理-----------------------------------
                            //try
                            //{
                            //    #region
                            //    //组装数据【巡检数据】
                            //    XJDataAddDto XJData = new XJDataAddDto()
                            //    {
                            //        CBLId = motorCadeInfos[i].CBLId,//车队车百路ID
                            //        Area = motorCadeInfos[i].MotorCadeArea,//区域
                            //        CostomerName = dto.CostomerName,//客户名称
                            //        CostomerLevel = dto.CostomerTypeName,//客户级别
                            //        CostomerType = dto.UserType,//客户类型
                            //        MotorCadeName = motorCadeInfos[i].MotorCadeName,//车队名称
                            //        MotorCadeid = mResult,//车队名称
                            //        LoginName = dto.CBLAccount,//车百路账号
                            //        XJDate = DateTime.Now.ToString(),

                            //        SumNum = motorCadeInfos[i].CarNum.ToString(),//总车辆数
                            //        NormalNum = NormalNum_Count.ToString(),//正常车辆数
                            //        AbnormalNum = AbnormalNum_Count.ToString(),//异常车辆数
                            //        ProcessNum = AbnormalNum_Count.ToString(),//未处理车辆数
                            //        NomaintainNum = "0",//未安排维护车辆数
                            //        CarNum = 0, //需要维护车辆数
                            //        Business = dto.Business,//业务负责人

                            //        XJAreaName = (type_xJAreaName == null) ? "" : type_xJAreaName.XJAreaName,//巡检区域
                            //        JFAreaName = (type_xJAreaName == null) ? "" : type_xJAreaName.JFAreaName,//巡检区域

                            //        //XJAreaName = motorCadeInfos[i].MotorCadeArea,//所属巡检区域
                            //        //JFAreaName = motorCadeInfos[i].MotorCadeArea,//所属技服区域
                            //        Remarks = motorCadeInfos[i].Remarks//备注
                            //    };
                            //    Console.WriteLine("我是try巡检数据：" + XJData);
                            //    var XJDataResult = await _XJDataService.AddAsync(XJData);
                            //    Console.WriteLine("我是try巡检数据提交返回：" + XJDataResult);

                            //    //创建List集合，用于存放车辆终端的TERMINALS_ID
                            //    List<String> list = new List<string>();

                            //    //根据用户与车队获取终端
                            //    string rs_GetUserAndCar = await _sysService.GetDataByTerminalsForMotor(dto.CBLId, motorCadeInfos[i].CBLId);
                            //    JArray json4 = (JArray)JsonConvert.DeserializeObject(rs_GetUserAndCar);
                            //    var CarList = json4.ToList();
                            //    foreach (var item in CarList)
                            //    {
                            //        var TERMINALS_ID = item["value"];
                            //        list.Add(TERMINALS_ID.ToString());
                            //    }
                            //    //将集合转为Json格式
                            //    String json = JsonConvert.SerializeObject(list);

                            //    //根据TERMINALS_ID获取最后终端数据
                            //    string rs_ZD = await _sysService.GetTerminalsInfo(json);
                            //    JObject json5 = (JObject)JsonConvert.DeserializeObject(rs_ZD);
                            //    var rs_ZDList = json5["rows"].ToList();


                            //    //查询异常间隔时间表
                            //    var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.Where(item => !item.IsDeleted).ToListAsync();
                            //    var JGSJ = CarXJAbnormalTime_Data.FirstOrDefault().CarXJAbnormalTime;//异常时间
                            //    var DW = CarXJAbnormalTime_Data.FirstOrDefault().Company;//单位

                            //    if (CarList.Count != rs_ZDList.Count)
                            //    {
                            //        foreach (var item in CarList)
                            //        {
                            //            int flg = 0;
                            //            foreach (var item1 in rs_ZDList)
                            //            {
                            //                if (item1["TERMINALS_ID"].ToString() == item["value"].ToString())
                            //                {
                            //                    flg = 1;
                            //                    break;
                            //                }
                            //            }
                            //            if (flg == 0)
                            //            {
                            //                AbnormalNum_Count += 1;
                            //                var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.TerminalID == item["value"].ToString());
                            //                if (entity_CarAbnormal == null)
                            //                {
                            //                    string rs_ZDXX = await _sysService.GetDataFrom(item["value"].ToString());  //0304     ID=578不返回数据
                            //                    JObject json6 = (JObject)JsonConvert.DeserializeObject(rs_ZDXX);
                            //                    var rs_ZDXXList = json6["data"].ToList();

                            //                    //循环终端
                            //                    foreach (var item1 in rs_ZDXXList)
                            //                    {
                            //                        CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
                            //                        {
                            //                            TerminalID = item1["TERMINALS_ID"].ToString(),//终端ID
                            //                            SimID = item1["SIM_ID"].ToString(),//Sim卡号
                            //                            CarNum = item1["DISPLAY_NAME"].ToString(),//车牌号
                            //                            CarNumber = "",//自编号
                            //                            MotorCadeInfoId = mResult, //所属车队ID
                            //                            CBLId = "",//车百路平台车辆ID                                     
                            //                            YNAbnormal = "是",//是否异常
                            //                            AbnormalType = "离线",//异常类型
                            //                            AbnormalDate = Convert.ToDateTime("1900-01-01 00:00:00"),//异常时间
                            //                            AbnormalDuration = 0,//异常时长
                            //                            TimeUnit = DW,
                            //                            FollowUp = "",//本次跟进情况
                            //                            QThreemaintain = "",//前三次维护情况                           
                            //                            XJDataID = XJDataResult,//巡检数据ID
                            //                            Remarks = ""//备注

                            //                        };
                            //                        var CarAbnormalResult = await _CarAbnormalService.AddAsync(CarAbnormal);
                            //                    }
                            //                }
                            //            }
                            //        }
                            //    }

                            //    //循环车队下的车辆终端
                            //    foreach (var item1 in rs_ZDList)
                            //    {
                            //        var DISPLAY_NAME = item1["DISPLAY_NAME"];//车牌号
                            //        var LOCATION_TIME = item1["LOCATION_TIME"];//位置
                            //        var IO_STATE = item1["IO_STATE"];//正反转，if ((item.IO_STATE & 0x800) == 0x800) {sZhengFanZhuan = "反转";} else if ((item.IO_STATE & 0x1000) == 0x1000) {sZhengFanZhuan = "正转";}

                            //        var SPEED_SATELLITE = item1["SPEED_SATELLITE"];//卫星速度
                            //        var SPEED_SENSOR = item1["SPEED_SENSOR"];//传感器速度

                            //        var ACC_CHANGE_TIME = item1["ACC_CHANGE_TIME"];//ACC开时，点火续时：当前时间
                            //        var ACCON_STATIC_FLAG = item1["ACCON_STATIC_FLAG"];
                            //        var ACCON_STATIC_TIME = item1["ACCON_STATIC_TIME"];//静止续时：当前时间
                            //        var VOLTAGE = item1["VOLTAGE"];//电压
                            //        var STATE = item1["STATE"];//不定位：STATE & 0x02 != 0x02 ，离线： STATE & 0x01 != 0x01

                            //        var LONGITUDE = item1["LONGITUDE"];//经度
                            //        var LATITUDE = item1["LATITUDE"];//纬度

                            //        var stateText = "";//异常类型

                            //        //车百路终端最后一次传回的位置时间
                            //        var ssss = LOCATION_TIME.ToString();
                            //        var CBLLasTime = Convert.ToDateTime(ssss);
                            //        //当前时间
                            //        DateTime GetNowTime = DateTime.Now;
                            //        //目前已经离线的时长
                            //        System.TimeSpan T3 = GetNowTime - CBLLasTime;

                            //        string AbnormalType = "";  //异常类型
                            //        string YNAbnormal = "";    //是否异常
                            //        DateTime? AbnormalDate = null;//异常时间
                            //        double getMinute = 0;

                            //        if (DW == "分钟")
                            //        {
                            //            getMinute = T3.TotalMinutes; //将这个天数转换成分钟, 返回值是double类型的
                            //            getMinute = Convert.ToInt32(getMinute);

                            //            //判断终端离线时间是否大于设置的异常间隔时间
                            //            if (getMinute > Convert.ToInt32(JGSJ))
                            //            {
                            //                //当为异常时，将异常车辆加入车辆异常表
                            //                AbnormalNum_Count += 1;
                            //                AbnormalType = "离线";//当间隔大于设定时间时，为离线
                            //                YNAbnormal = "是";
                            //                AbnormalDate = CBLLasTime;
                            //            }
                            //            else
                            //            {
                            //                //在不离线的基础之上，判断是否不定位                                    
                            //                if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
                            //                {
                            //                    AbnormalNum_Count += 1;
                            //                    AbnormalType = "不定位";
                            //                    YNAbnormal = "是";
                            //                    AbnormalDate = CBLLasTime;
                            //                }
                            //                else //车辆正常时
                            //                {
                            //                    NormalNum_Count += 1;
                            //                    AbnormalType = "";//当为大于设定时间时，为离线
                            //                    YNAbnormal = "否";
                            //                    AbnormalDate = null;
                            //                    getMinute = 0;
                            //                }
                            //            }
                            //        }
                            //        if (DW == "小时")
                            //        {
                            //            getMinute = T3.TotalHours; //将这个天数转换成小时, 返回值是double类型的
                            //            getMinute = Convert.ToInt32(getMinute);

                            //            //判断终端离线时间是否大于设置的异常间隔时间
                            //            if (getMinute > Convert.ToInt32(JGSJ))
                            //            {
                            //                //当为异常时，将异常车辆加入车辆异常表
                            //                AbnormalNum_Count += 1;
                            //                AbnormalType = "离线";//当间隔大于设定时间时，为离线
                            //                YNAbnormal = "是";
                            //                AbnormalDate = CBLLasTime;
                            //            }
                            //            else
                            //            {
                            //                //在不离线的基础之上，判断是否不定位                                    
                            //                if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
                            //                {
                            //                    AbnormalNum_Count += 1;
                            //                    AbnormalType = "不定位";
                            //                    YNAbnormal = "是";
                            //                    AbnormalDate = CBLLasTime;
                            //                }
                            //                else  //车辆正常时
                            //                {
                            //                    NormalNum_Count += 1;
                            //                    AbnormalType = "";//当为大于设定时间时，为离线
                            //                    YNAbnormal = "否";
                            //                    AbnormalDate = null;
                            //                    getMinute = 0;
                            //                }
                            //            }
                            //        }
                            //        if (DW == "天")
                            //        {
                            //            getMinute = T3.TotalDays; //将这个天数转换成天数, 返回值是double类型的（其实不必转换，因为t3默认就是天数） 得到：
                            //            getMinute = Convert.ToInt32(getMinute);

                            //            //判断终端离线时间是否大于设置的异常间隔时间
                            //            if (getMinute > Convert.ToInt32(JGSJ))
                            //            {
                            //                //当为异常时，将异常车辆加入车辆异常表
                            //                AbnormalNum_Count += 1;

                            //                AbnormalType = "离线";//当间隔大于设定时间时，为离线
                            //                YNAbnormal = "是";
                            //                AbnormalDate = CBLLasTime;
                            //            }
                            //            else
                            //            {
                            //                //在不离线的基础之上，判断是否不定位                                   
                            //                if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
                            //                {
                            //                    AbnormalNum_Count += 1;
                            //                    AbnormalType = "不定位";
                            //                    YNAbnormal = "是";
                            //                    AbnormalDate = CBLLasTime;
                            //                }
                            //                else  //车辆正常时
                            //                {
                            //                    NormalNum_Count += 1;
                            //                    AbnormalType = "";//当为大于设定时间时，为离线
                            //                    YNAbnormal = "否";
                            //                    AbnormalDate = null;
                            //                    getMinute = 0;
                            //                }
                            //            }
                            //        }

                            //        //组装数据【异常车辆】
                            //        CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
                            //        {
                            //            TerminalID = item1["TERMINALS_ID"].ToString(),//终端ID
                            //            SimID = item1["SIM_ID"].ToString(),//Sim卡号
                            //            CarNum = item1["DISPLAY_NAME"].ToString(),//车牌号
                            //            CarNumber = "",//自编号
                            //            MotorCadeInfoId = mResult,//所属车队ID
                            //            CBLId = "",//车百路平台车辆ID
                            //                       //DriverTel = "",//司机联系电话
                            //            YNAbnormal = YNAbnormal,//是否异常
                            //            AbnormalType = AbnormalType,//异常类型

                            //            AbnormalDate = CBLLasTime,//异常时间
                            //            AbnormalDuration = Convert.ToInt32(getMinute),//异常时长
                            //            TimeUnit = DW,

                            //            FollowUp = "",//本次跟进情况
                            //            QThreemaintain = "",//前三次维护情况
                            //            XJDataID = XJDataResult,//巡检数据ID
                            //            Remarks = ""//备注
                            //        };
                            //        var CarAbnormalResult = await _CarAbnormalService.AddAsync(CarAbnormal);
                            //    }

                            //    //上面做完巡检数据的添加后，将异常车辆数量更新到所属的车队中
                            //    //查询刚添加进去的巡检数据
                            //    var XJData_Data = await _context.XJData.Where(item => !item.IsDeleted && item.Id == XJDataResult).ToListAsync();
                            //    XJDataUpdateDto XJData_Update = new XJDataUpdateDto()
                            //    {
                            //        Id = XJData_Data.FirstOrDefault().Id,

                            //        CBLId = motorCadeInfos[i].CBLId,//车队车百路ID
                            //        Area = motorCadeInfos[i].MotorCadeArea,//区域
                            //        CostomerName = dto.CostomerName,//客户名称
                            //        CostomerLevel = dto.CostomerTypeName,//客户级别
                            //        CostomerType = dto.UserType,//客户类型
                            //        MotorCadeName = motorCadeInfos[i].MotorCadeName,//车队名称
                            //        LoginName = dto.CBLAccount,//车百路账号
                            //        XJDate = DateTime.Now.ToString(),

                            //        SumNum = motorCadeInfos[i].CarNum.ToString(),//总车辆数
                            //        NormalNum = NormalNum_Count.ToString(),//正常车辆数
                            //        AbnormalNum = AbnormalNum_Count.ToString(),//异常车辆数
                            //        ProcessNum = AbnormalNum_Count.ToString(),//未处理车辆数
                            //        CarNum = 0,//需要维护车辆数
                            //        NomaintainNum = "0",//未安排维护车辆数

                            //        Business = dto.Business,//业务负责人
                            //        XJAreaName = motorCadeInfos[i].MotorCadeArea,//所属巡检区域
                            //        JFAreaName = motorCadeInfos[i].MotorCadeArea,//所属技服区域
                            //        Remarks = motorCadeInfos[i].Remarks//备注
                            //    };

                            //    var XJDataResult_Update = await _XJDataService.UpdateAsync(XJData_Update);

                            //    #endregion
                            //}
                            //catch (Exception e)//----------------因为某个原因异常时，保证巡检数据正常添加--------------
                            //{
                            //    #region
                            //    //捕获异常并打印出来
                            //    Console.WriteLine("我是抛出异常：" + e);

                            //    //保证巡检数据正常添加
                            //    //组装数据【巡检数据】
                            //    XJDataAddDto XJData = new XJDataAddDto()
                            //    {
                            //        CBLId = motorCadeInfos[i].CBLId,//车队车百路ID
                            //        Area = motorCadeInfos[i].MotorCadeArea,//区域
                            //        CostomerName = dto.CostomerName,//客户名称
                            //        CostomerLevel = dto.CostomerTypeName,//客户级别
                            //        CostomerType = dto.UserType,//客户类型
                            //        MotorCadeName = motorCadeInfos[i].MotorCadeName,//车队名称
                            //        MotorCadeid = mResult,//车队名称
                            //        LoginName = dto.CBLAccount,//车百路账号
                            //        XJDate = DateTime.Now.ToString(),

                            //        SumNum = "0",//总车辆数
                            //        NormalNum = "0",//正常车辆数
                            //        AbnormalNum = "0",//异常车辆数
                            //        ProcessNum = "0",//未处理车辆数
                            //        NomaintainNum = "0",//未安排维护车辆数
                            //        CarNum = 0, //需要维护车辆数
                            //        Business = dto.Business,//业务负责人

                            //        //XJAreaName = type_xJAreaName.XJAreaName,//巡检区域
                            //        //JFAreaName = type_xJAreaName.JFAreaName,//巡检区域
                            //        XJAreaName = (type_xJAreaName == null) ? "" : type_xJAreaName.XJAreaName,//巡检区域
                            //        JFAreaName = (type_xJAreaName == null) ? "" : type_xJAreaName.JFAreaName,//巡检区域

                            //        //XJAreaName = motorCadeInfos[i].MotorCadeArea,//所属巡检区域
                            //        //JFAreaName = motorCadeInfos[i].MotorCadeArea,//所属技服区域
                            //        Remarks = motorCadeInfos[i].Remarks//备注
                            //    };
                            //    Console.WriteLine("我是catch巡检数据：" + XJData);
                            //    var XJDataResult = await _XJDataService.AddAsync(XJData);
                            //    Console.WriteLine("我是catch巡检数据提交返回：" + XJDataResult);

                            //    #endregion
                            //}
                            #endregion
                        }
                    }
                    return RedirectToAction("Index");
                }

            }
            return View(dto);
        }


        /// <summary>
        /// 添加油检车辆
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> Addcars(string jsonData,string userid,string motorCadeArea)
        {

            List<YjCarDto> yjcar = JsonHelper.DeserializeJsonToList<YjCarDto>(jsonData);
            for (int i = 0; i < yjcar.Count; i++)
            {
                yjcar[i].UserId = userid;
                var mResult = await _yjuserService.AddcarsAsync(yjcar[i], motorCadeArea);
                
               
            }
            if(yjcar.Count >0) 
            {
                var delete = await _yjuserService.DeleteCarsAsync(yjcar,userid);
            }
            
            return Json("成功");
        }



        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("巡检用户-编辑操作")]
        public async Task<IActionResult> Edit(XJUserUpdateDto dto, string postData)
        {
            var username = User.Identity.GetLoginUserName();
            if (ModelState.IsValid)
            {
                var result = await _yjuserService.UpdateAsync(dto);
                var xhuserentity = await _context.XJUser.FirstOrDefaultAsync(x => x.Id == dto.Id && x.Typenum ==1);
                //     if (result)
                //      {
                //更新车队
                //添加车队
                List<MotorCadeInfoAddDto> motorCadeInfos = JsonHelper.DeserializeJsonToList<MotorCadeInfoAddDto>(postData);
                for (int i = 0; i < motorCadeInfos.Count; i++)
                {
                    var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.XJUserId == dto.Id && x.CBLId == motorCadeInfos[i].CBLId);

                    if (motorCadeInfos[i].isneedle == "true")
                    {
                        motorCadeInfos[i].XJUserId = dto.Id;

                        /*这个判断用于处理历史遗留问题（之前新增油检用户时，
                        会把该车百路账号下所有“安装油针”的车队及车队下的车辆进行入库，
                        而实际这些车并没有装有油针，而车队的“安装油针”是默认为“true”的，
                        如果在新增的时候没有进行选择车队的“安装油针”为false的话，
                        会新增没有用的车队及该车队下默认有油针的所有车辆（实际这些车并没有装油针）
                        然后进行第一次编辑后，把这些车辆改为没有油针，则会出现，该车队默认“安装油针”，“已选择0辆”的油检车辆，
                        实则库中存在这些车辆）*/
                        if (motorCadeInfos[i].yjcar == "已选择0辆")
                        {
                            if (null != motoentity)
                            {
                                var yjcarList = await _context.YjCar.Where(x => !x.IsDeleted && x.Isfirst && x.UserId == xhuserentity.Id && x.CBL_MotorcadeId == motorCadeInfos[i].CBLId).ToListAsync();
                                if (yjcarList.Count > 0)
                                {
                                    foreach(var item in yjcarList)
                                    {
                                        var oilabnormalList = _context.OilAbnormal.Where(x => !x.IsDeleted && x.HandleType == 0 && x.CarNum == item.CarNum).ToList();
                                        if (oilabnormalList.Count > 0)
                                        {
                                            foreach (var oilabnentity in oilabnormalList)
                                            {
                                                _context.OilAbnormal.Remove(oilabnentity);
                                            }
                                        }
                                        _context.YjCar.Remove(item);
                                    }
                                }
                                _context.MotorCadeInfo.Remove(motoentity);
                            }
                            await _context.SaveChangesAsync();

                        }
                        else if (motorCadeInfos[i].yjcar != "点击选择")
                        {
                            if (null != motoentity)
                            {
                                _context.MotorCadeInfo.Remove(motoentity);
                                motorCadeInfos[i].Creator = username;
                                motorCadeInfos[i].Updater = username;
                                motorCadeInfos[i].UpdateTime = DateTime.Now;
                                var mResult = await _motorCadeInfoService.AddAsync(motorCadeInfos[i]);
                                IEnumerable<YjCarEntity> queryProcessed = null;
                                List<YjCarDto> yjcar = new List<YjCarDto>();
                                if (!string.IsNullOrEmpty(motorCadeInfos[i].CheckedyjCar))
                                {
                                    //获取油检车辆
                                    yjcar = JsonHelper.DeserializeJsonToList<YjCarDto>(motorCadeInfos[i].CheckedyjCar);
                                    var carNumas = yjcar.Select(x => x.CarNum).ToArray();

                                    //数据库中的油检车辆
                                    var list = await _context.YjCar.Where(x => !x.IsDeleted).ToListAsync();
                                    var query = list.Where(x => x.UserId == xhuserentity.Id && x.CBL_MotorcadeId == motorCadeInfos[i].CBLId);

                                    //根据传过来的油检车辆过滤数据库中的油检车辆
                                    var queryUntreated = query.Where(x => carNumas.Contains(x.CarNum));

                                    //取库中有而传过来没有的油检车辆（即这些车之前需要进行油检，而往后不需要油检了，则从油检车辆表中删除）
                                    queryProcessed = query.Except(queryUntreated, new YjcarComparer());
                                    var queryProcessedList = queryProcessed.ToList();

                                    if (queryProcessedList.Count > 0)
                                    {
                                        foreach (var item in queryProcessedList)
                                        {
                                            if (!item.Isfirst)
                                            {
                                                item.IsNeedle = false;
                                                _context.YjCar.Update(item);
                                            }
                                            else
                                            {
                                                _context.YjCar.Remove(item);
                                            }
                                           
                                        }
                                        await _context.SaveChangesAsync();//更新到库中
                                    }

                                    //库中剩余的油检车辆进行更新
                                    var yjcarList = await _context.YjCar.Where(x => !x.IsDeleted && x.UserId == xhuserentity.Id && x.CBL_MotorcadeId == motorCadeInfos[i].CBLId).ToListAsync();
                                    if (yjcarList.Count > 0)
                                    {
                                        foreach (var carentity in yjcarList)
                                        {
                                            carentity.Updater = username;
                                            carentity.CustomerType = dto.UserType;
                                            carentity.CustomerLevel = dto.CostomerTypeName;
                                            carentity.MotorcadeContacts = motorCadeInfos[i].MotorCadeTel;
                                            carentity.Region = motorCadeInfos[i].MotorCadeArea;
                                            carentity.BoosPhoneNum = dto.BossTel;
                                            carentity.Business = dto.Business;
                                            carentity.CommunicateDays = dto.CommunicateDays;
                                            carentity.MaintainDays = dto.MaintainDays;
                                            carentity.Remarks = dto.Remarks;
                                            carentity.Account = mResult;

                                            if (!string.IsNullOrEmpty(carentity.SimId) && string.IsNullOrEmpty(carentity.TerminalId))
                                            {
                                                var singleTerminalInfo = await _sysService.GetSingleTerminalInfo(carentity.SimId);
                                                JObject singleTerminalInfoJson = (JObject)JsonConvert.DeserializeObject(singleTerminalInfo);
                                                var dataCount = Convert.ToInt32(singleTerminalInfoJson["dataCount"]);
                                                if (dataCount > 0)
                                                {
                                                    carentity.TerminalId = singleTerminalInfoJson["data"][0]["TERMINALS_ID"].ToString();
                                                }
                                            }
                                            _context.YjCar.Update(carentity);
                                        }
                                    }
                                    await _context.SaveChangesAsync();//更新的油检车辆更新入库

                                    if (null != yjcar && yjcar.Count > 0)
                                    {
                                        for (int j = 0; j < yjcar.Count; j++)
                                        {
                                            var yjcarentity = await _context.YjCar.FirstOrDefaultAsync(x => !x.IsDeleted && x.UserId == xhuserentity.Id && x.CBL_MotorcadeId == motorCadeInfos[i].CBLId && x.CarNum == yjcar[j].CarNum);
                                            if (null == yjcarentity)//油检车辆没有该车，则该车属于该车队下新增的油检车辆
                                            {
                                                yjcar[j].UserId = dto.Id;
                                                yjcar[j].Creator = username;
                                                yjcar[j].Business = dto.Business;
                                                yjcar[j].CustomerType = dto.UserType;
                                                yjcar[j].CustomerLevel = dto.CostomerTypeName;
                                                yjcar[j].BoosPhoneNum = dto.BossTel;
                                                yjcar[j].Account = mResult;
                                                yjcar[j].MotorcadeContacts = motorCadeInfos[i].MotorCadeTel;
                                                await _yjuserService.AddcarsAsync(yjcar[j], motorCadeInfos[i].MotorCadeArea);
                                            }
                                            else
                                            {
                                                yjcarentity.UserId = dto.Id;
                                                yjcarentity.Creator = username;
                                                yjcarentity.Business = dto.Business;
                                                yjcarentity.CustomerType = dto.UserType;
                                                yjcarentity.CustomerLevel = dto.CostomerTypeName;
                                                yjcarentity.BoosPhoneNum = dto.BossTel;
                                                yjcarentity.Account = mResult;
                                                yjcarentity.MotorcadeContacts = motorCadeInfos[i].MotorCadeTel;
                                                yjcarentity.IsNeedle = true;
                                                await _context.SaveChangesAsync();
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    //这一步为了处理历史遗留问题，即之前新增的时候，把没有装油针的车辆也进行入库，处理完后，后面一般都不走以下逻辑
                                    #region--------删掉该车队下没有油针的油检车辆-----------------
                                    queryProcessed = _context.YjCar.Where(x => !x.IsDeleted && !x.IsNeedle && x.Isfirst && x.UserId == xhuserentity.Id && x.CBL_MotorcadeId == motorCadeInfos[i].CBLId).ToList();
                                    var queryProcessedList = queryProcessed.ToList();
                                    if (queryProcessedList.Count > 0)
                                    {
                                        foreach (var item in queryProcessedList)
                                        {
                                            var oilabnquery = _context.OilAbnormal.Where(x => !x.IsDeleted && x.HandleType == 0 && x.CarNum == item.CarNum).ToList();
                                            if (oilabnquery.Count > 0)
                                            {
                                                foreach (var oilabnentity in oilabnquery)
                                                {
                                                    _context.OilAbnormal.Remove(oilabnentity);
                                                }
                                            }
                                            _context.YjCar.Remove(item);
                                        }
                                        await _context.SaveChangesAsync();//以上的删除更新到库中
                                    }
                                    #endregion----------------------

                                    //库中剩余的油检车辆进行更新
                                    var yjcarList = await _context.YjCar.Where(x => !x.IsDeleted && x.UserId == xhuserentity.Id && x.CBL_MotorcadeId == motorCadeInfos[i].CBLId).ToListAsync();
                                    if (yjcarList.Count > 0)
                                    {
                                        foreach (var carentity in yjcarList)
                                        {
                                            carentity.Updater = username;
                                            carentity.CustomerType = dto.UserType;
                                            carentity.CustomerLevel = dto.CostomerTypeName;
                                            carentity.MotorcadeContacts = motorCadeInfos[i].MotorCadeTel;
                                            carentity.Region = motorCadeInfos[i].MotorCadeArea;
                                            carentity.BoosPhoneNum = dto.BossTel;
                                            carentity.Business = dto.Business;
                                            carentity.CommunicateDays = dto.CommunicateDays;
                                            carentity.MaintainDays = dto.MaintainDays;
                                            carentity.Remarks = dto.Remarks;
                                            carentity.Account = mResult;

                                            if (!string.IsNullOrEmpty(carentity.SimId) && string.IsNullOrEmpty(carentity.TerminalId))
                                            {
                                                var singleTerminalInfo = await _sysService.GetSingleTerminalInfo(carentity.SimId);
                                                JObject singleTerminalInfoJson = (JObject)JsonConvert.DeserializeObject(singleTerminalInfo);
                                                var dataCount = Convert.ToInt32(singleTerminalInfoJson["dataCount"]);
                                                if (dataCount > 0)
                                                {
                                                    carentity.TerminalId = singleTerminalInfoJson["data"][0]["TERMINALS_ID"].ToString();
                                                }
                                            }
                                            _context.YjCar.Update(carentity);
                                        }
                                    }
                                    await _context.SaveChangesAsync();//更新的油检车辆更新入库
                                }
                                
                            }
                            else
                            {
                                /*对于编辑操作中新增的油检车队及油检车辆，以有油针油检车辆为主，有油检车辆数据才进行新增车队及油检车辆，否则不新增
                                前端已经做了校验，及motorCadeInfos[i].CheckedyjCar有数据，motorCadeInfos[i].isneedle才为“true”，保险起见，这里也
                                会进行判断一下，没有油检车辆的数据，则不会新增车队及油检车辆*/
                                if (!string.IsNullOrEmpty(motorCadeInfos[i].CheckedyjCar))
                                {
                                    //库中没有该车队，进行新增
                                    motorCadeInfos[i].Creator = username;
                                    var mResult = await _motorCadeInfoService.AddAsync(motorCadeInfos[i]);

                                    //对该车队下现在的油检车辆进行新增
                                    List<YjCarDto> yjcar = JsonHelper.DeserializeJsonToList<YjCarDto>(motorCadeInfos[i].CheckedyjCar);

                                    for (int j = 0; j < yjcar.Count; j++)
                                    {
                                        yjcar[j].UserId = dto.Id;
                                        yjcar[j].Creator = username;
                                        yjcar[j].Business = dto.Business;
                                        yjcar[j].CustomerType = dto.UserType;
                                        yjcar[j].CustomerLevel = dto.CostomerTypeName;
                                        yjcar[j].BoosPhoneNum = dto.BossTel;
                                        yjcar[j].Account = mResult;
                                        yjcar[j].MotorcadeContacts = motorCadeInfos[i].MotorCadeTel;
                                        var yjCarResult = await _yjuserService.AddcarsAsync(yjcar[j], motorCadeInfos[i].MotorCadeArea);
                                    }
                                }
                            }
                        }
                        else //这里的逻辑为motorCadeInfos[i].isneedle == "true" && motorCadeInfos[i].yjcar == "点击选择"才会进来,但应该不会走该逻辑，保险起见加入该逻辑，假如走了，则进行以下操作
                        {
                            if (null != motoentity)
                            {
                                _context.MotorCadeInfo.Remove(motoentity);
                                var yjcarList = _context.YjCar.Where(x => !x.IsDeleted && x.UserId == xhuserentity.Id && x.CBL_MotorcadeId == motorCadeInfos[i].CBLId).ToList();
                                if (yjcarList.Count > 0)
                                {
                                    foreach (var entity in yjcarList)
                                    {
                                        var oilabnList = _context.OilAbnormal.Where(x => !x.IsDeleted && x.HandleType == 0 && x.CarNum == entity.CarNum).ToList();
                                        if (oilabnList.Count >0 )
                                        {
                                            foreach (var oilabnentity in oilabnList)
                                            {
                                                _context.OilAbnormal.Remove(oilabnentity);
                                            }
                                        }
                                        _context.YjCar.Remove(entity);
                                    }
                                }
                                await _context.SaveChangesAsync();
                            }
                        }

                        #region-------由于逻辑已更改，以下逻辑由lxw2022/4/12注释
                       /* if (motorCadeInfos[i].yjcar == "点击选择")
                        {
                            if (motoentity != null)
                            {
                                _context.MotorCadeInfo.Remove(motoentity);
                            }
                            var mResult = await _motorCadeInfoService.AddAsync(motorCadeInfos[i]);
                            await _context.SaveChangesAsync();
                            var cdcblid = await _motorCadeInfoService.FindAsync(mResult);

                            //车百路：获取车队信息
                            var GetMotorCade = await _sysService.GetMotorCade(cdcblid.CBLId);
                            JObject json_GetMotorCade = (JObject)JsonConvert.DeserializeObject(GetMotorCade);
                            var USER_ID = json_GetMotorCade["data"][0]["USER_ID"].ToString();
                            //获取车队下的车辆
                            string rs_GetUserAndCar = await _sysService.GetDataByTerminalsForMotor(xhuserentity.CBLId, cdcblid.CBLId);
                            //JArray json4 = (JArray)JsonConvert.DeserializeObject(rs_GetUserAndCar);
                            JObject json4 = (JObject)JsonConvert.DeserializeObject(rs_GetUserAndCar);
                            var CarList = json4["response"]["data"].ToList();
                            List<YjCarDto> returnlist = new List<YjCarDto>();
                            var aaa = 0;
                            var yjcarquer = _context.YjCar.Where(x => x.CBL_MotorcadeId == cdcblid.CBLId);
                            foreach (var entity in yjcarquer)
                            {
                                var oilabnquery = _context.OilAbnormal.Where(x => !x.IsDeleted && x.HandleType == 0 && x.CarNum == entity.CarNum);
                                foreach (var oilabnentity in oilabnquery)
                                {
                                    _context.OilAbnormal.Remove(oilabnentity);
                                }
                                _context.YjCar.Remove(entity);
                            }
                            await _context.SaveChangesAsync();
                            foreach (var item in CarList)
                            {
                                string terminalsId = item["TERMINALS_ID"].ToString();
                                string rs_ZDXX = await _sysService.GetDataFrom(terminalsId);  //0304     ID=578不返回数据
                                JObject json3 = (JObject)JsonConvert.DeserializeObject(rs_ZDXX);
                                YjCarDto yjcardto = new YjCarDto();
                                yjcardto.Id = aaa.ToString();
                                yjcardto.TerminalId = json3["data"][0]["TERMINALS_ID"].ToString();
                                yjcardto.CarNum = json3["data"][0]["DISPLAY_NAME"].ToString();
                                yjcardto.SelfMadeNumber = json3["data"][0]["SELF_MADE_NUMBER"].ToString();
                                yjcardto.DrivePhoneNum = "";
                                yjcardto.MotorcadeName = json_GetMotorCade["data"][0]["MOTORCADE_NAME"].ToString();
                                yjcardto.CBLMotorcadeId = cdcblid.CBLId;
                                yjcardto.IsNeedle = true;
                                yjcardto.IsNeedlestring = "是";
                                yjcardto.IsPumpCar = false;
                                yjcardto.IsPumpCarstring = "否";
                                yjcardto.SimId = item["SIM_ID"].ToString();
                                yjcardto.Account = mResult;
                                yjcardto.Region = motorCadeInfos[i].MotorCadeArea;
                                var yjcarid = await _yjuserService.AddcarsAsync(yjcardto, motorCadeInfos[i].MotorCadeArea);
                            }
                        }
                        else
                        {
                            if (motoentity != null)
                            {
                                _context.MotorCadeInfo.Remove(motoentity);
                            }
                            var mResult = await _motorCadeInfoService.AddAsync(motorCadeInfos[i]);
                            //await _context.SaveChangesAsync();

                            var carquery = _context.YjCar.Where(x => !x.IsDeleted && x.UserId == xhuserentity.Id && x.CBL_MotorcadeId == motorCadeInfos[i].CBLId);
                            foreach (var carentity in carquery)
                            {
                                carentity.CustomerType = dto.UserType;
                                carentity.CustomerLevel = dto.CostomerTypeName;
                                carentity.MotorcadeContacts = motorCadeInfos[i].MotorCadeTel;
                                carentity.Region = motorCadeInfos[i].MotorCadeArea;
                                carentity.BoosPhoneNum = dto.BossTel;
                                carentity.Business = dto.Business;
                                carentity.CommunicateDays = dto.CommunicateDays;
                                carentity.MaintainDays = dto.MaintainDays;
                                carentity.Remarks = dto.Remarks;
                                carentity.Region = motorCadeInfos[i].MotorCadeArea;
                                carentity.Account = mResult;

                                if (!string.IsNullOrEmpty(carentity.SimId) && string.IsNullOrEmpty(carentity.TerminalId))
                                {
                                    var singleTerminalInfo = await _sysService.GetSingleTerminalInfo(carentity.SimId);
                                    JObject singleTerminalInfoJson = (JObject)JsonConvert.DeserializeObject(singleTerminalInfo);
                                    var dataCount = Convert.ToInt32(singleTerminalInfoJson["dataCount"]);
                                    if (dataCount > 0)
                                    {
                                        carentity.TerminalId = singleTerminalInfoJson["data"][0]["TERMINALS_ID"].ToString();
                                    }
                                }
                            }
                            await _context.SaveChangesAsync();
                        }*/
                        #endregion
                    }
                    else
                    {
                        if (motoentity != null)
                        {
                            _context.MotorCadeInfo.Remove(motoentity);
                            var yjcarList = _context.YjCar.Where(x => !x.IsDeleted && x.UserId == xhuserentity.Id && x.CBL_MotorcadeId == motorCadeInfos[i].CBLId).ToList();
                            if (yjcarList.Count > 0)
                            {
                                foreach (var entity in yjcarList)
                                {
                                    var oilabnList = _context.OilAbnormal.Where(x => !x.IsDeleted && x.HandleType == 0 && x.CarNum == entity.CarNum).ToList();
                                    if (oilabnList.Count > 0)
                                    {
                                        foreach (var oilabnentity in oilabnList)
                                        {
                                            _context.OilAbnormal.Remove(oilabnentity);
                                        }
                                    }
                                    _context.YjCar.Remove(entity);
                                }
                            }
                            await _context.SaveChangesAsync();
                        }
                    }
                    //var mResult = await _motorCadeInfoService.UpdateAsync(motorCadeInfos[i]);
                    //var XJData_Data = await _context.XJData.FirstOrDefaultAsync(item => !item.IsDeleted && item.MotorCadeid == motorCadeInfos[i].Id);
                    //MotorCadeInfoAddDto XJData_Update = new MotorCadeInfoAddDto()
                    //{
                    //    Id = XJData_Data.Id,
                    //    Area = motorCadeInfos[i].MotorCadeArea,//区域
                    //    CostomerName = dto.CostomerName,//客户名称
                    //    CostomerLevel = dto.CostomerTypeName,//客户级别
                    //    CostomerType = dto.UserType,//客户类型
                    //    MotorCadeName = motorCadeInfos[i].MotorCadeName,//车队名称                     
                    //    Business = dto.Business,//业务负责人
                    //    Remarks = motorCadeInfos[i].Remarks//备注
                    //};
                    //var xjdata = await _XJDataService.UpdateAsync(XJData_Update);
                }
                return RedirectToAction("Index");
                //      }
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name = "ids" ></ param >
        /// < returns ></ returns >
        [Description("巡检用户-删除操作")]
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _yjuserService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(XJUserFilters filters)
        {
            //var UserId = User.Identity.GetLoginUserId();
            //var entity = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserId);
            //if (entity.XJArea.IsNotBlank())   //账号若关联巡检区域则只显示该区域内车辆
            //    filters.XJAreaName = entity.XJArea;
            var result = await _yjuserService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPagercar(string cdid,string yhid)
        {
            //filters.page = 1;
            //filters.rows = 2000;
            //车百路：获取车队信息
            var GetMotorCade = await _sysService.GetMotorCade(cdid);
            JObject json_GetMotorCade = (JObject)JsonConvert.DeserializeObject(GetMotorCade);
            var USER_ID = json_GetMotorCade["data"][0]["USER_ID"].ToString();
            //获取车队下的车辆
            string rs_GetUserAndCar = await _sysService.GetDataByTerminalsForMotor(yhid, cdid);
            JObject json4 = (JObject)JsonConvert.DeserializeObject(rs_GetUserAndCar);
            var CarList = json4["response"]["data"].ToList();
            List<YjCarDto> returnlist = new List<YjCarDto>();
            var aaa = 0;
            foreach (var item in CarList)
            {                
                string simid = item["SIM_ID"].ToString()  ;

                string rs_ZDXX = await _sysService.GetSingleTerminalInfo(simid);  //0304     ID=578不返回数据
                JObject json3 = (JObject)JsonConvert.DeserializeObject(rs_ZDXX);
                YjCarDto dto = new YjCarDto();
                dto.Id = aaa.ToString();
                dto.TerminalId = json3["data"][0]["TERMINALS_ID"].ToString();
                dto.CarNum = json3["data"][0]["DISPLAY_NAME"].ToString();
                dto.SelfMadeNumber = json3["data"][0]["SELF_MADE_NUMBER"].ToString();
                dto.DrivePhoneNum = "";
                dto.MotorcadeName = json_GetMotorCade["data"][0]["MOTORCADE_NAME"].ToString();
                dto.CBLMotorcadeId = cdid;
                dto.SimId = simid;
                var cdentity = await _context.YjCar.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBL_MotorcadeId == cdid && x.CarNum == json3["data"][0]["DISPLAY_NAME"].ToString());
                if (cdentity == null)
                {
                    dto.IsNeedlestring = "否";
                    dto.IsPumpCarstring = "否";
                    dto.DrivePhoneNum = "";
                }
                else
                {
                    dto.IsNeedlestring = cdentity.IsNeedle?"是":"否";
                    dto.IsPumpCarstring = cdentity.IsPumpCar ? "是" : "否"; ;
                    dto.DrivePhoneNum = cdentity.DrivePhoneNum;
                    dto.OilNeedleHigh = cdentity.OilNeedleHigh;
                    dto.TankLong = cdentity.TankLong;
                    dto.TankHigh = cdentity.TankHigh;
                    dto.TankWide = cdentity.TankWide;
                }
                
                returnlist.Add(dto);
                aaa++;
            }
            @ViewBag.MotorcadeName = json_GetMotorCade["data"][0]["MOTORCADE_NAME"].ToString();
            
            //PagedResult<YjCarDto> pList = new PagedResult<YjCarDto>();
            //pList.rows = returnlist.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList();
            //pList.pagesize = filters.rows;
            //pList.page = filters.page;
            //pList.records = returnlist.Count;
            return Json(returnlist);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPagerusercar(string id, XJUserFilters filters)
        {
            filters.page = 1;
            filters.rows = 2000;
            var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id).ConfigureAwait(false);
            var motoquery = _context.MotorCadeInfo.Where(x => !x.IsDeleted && x.XJUserId == userentity.Id);
            List<YjCarDto> returnlist = new List<YjCarDto>();
            foreach (var motoentity in motoquery)
            {
                var yjCars = await _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle && x.CBL_MotorcadeId == motoentity.CBLId).ToListAsync().ConfigureAwait(false);
                //var yjCars = await _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle && x.UserId == userentity.Id).ToListAsync();
                var yjCarsSimIdArray = yjCars.Select(x => x.SimId).ToArray();
                if (null != yjCarsSimIdArray && !yjCarsSimIdArray.Any(x => string.IsNullOrEmpty(x)))
                {
                    //获取车队下的车辆
                    string rs_GetUserAndCar = await _sysService.GetDataByTerminalsForMotor(userentity.CBLId, motoentity.CBLId).ConfigureAwait(false);
                    JObject jObject0 = (JObject)JsonConvert.DeserializeObject(rs_GetUserAndCar);
                    var CarList = jObject0["response"]["data"].ToList();
                    var yjCarEntityId = "";
                    foreach (var item in CarList)
                    {
                        var SIM_ID = item["SIM_ID"].ToString();
                        if (yjCarsSimIdArray.Contains(SIM_ID))
                        {
                            string terminalsId = item["TERMINALS_ID"].ToString();
                            string rs_ZDXX = await _sysService.GetDataFrom(terminalsId).ConfigureAwait(false);  //0304     ID=578不返回数据
                            JObject jObject1 = (JObject)JsonConvert.DeserializeObject(rs_ZDXX);
                            YjCarDto dto = new YjCarDto();
                            YjCarEntity ent = yjCars.Where(a => a.SimId == SIM_ID).FirstOrDefault();
                            if (null != ent)
                                yjCarEntityId = ent.Id;
                            dto.Id = yjCarEntityId;
                            dto.TerminalId = jObject1["data"][0]["TERMINALS_ID"].ToString();
                            dto.CarNum = jObject1["data"][0]["DISPLAY_NAME"].ToString();
                            dto.SelfMadeNumber = jObject1["data"][0]["SELF_MADE_NUMBER"].ToString();
                            dto.DrivePhoneNum = "";
                            dto.MotorcadeName = motoentity.MotorCadeName;
                            dto.CBLMotorcadeId = motoentity.CBLId;
                            dto.SimId = item["SIM_ID"].ToString();
                            var carNum = jObject1["data"][0]["DISPLAY_NAME"].ToString();
                            YjCarEntity cdentity = yjCars.Where(a => a.CarNum == carNum).FirstOrDefault();
                            if (null == cdentity)
                            {
                                dto.IsNeedlestring = "是";
                                dto.IsPumpCarstring = "否";
                                dto.DrivePhoneNum = "";
                            }
                            else
                            {
                                dto.IsNeedlestring = cdentity.IsNeedle ? "是" : "否";
                                dto.IsPumpCarstring = cdentity.IsPumpCar ? "是" : "否";
                                dto.DrivePhoneNum = cdentity.DrivePhoneNum;
                                dto.TankLong = cdentity.TankLong;
                                dto.TankHigh = cdentity.TankHigh;
                                dto.TankWide = cdentity.TankWide;
                            }
                            if (filters.keywords == null)
                            {
                                returnlist.Add(dto);
                            }
                            else
                            {
                                if (dto.CarNum.Contains(filters.keywords) || dto.SimId.Contains(filters.keywords))
                                {
                                    returnlist.Add(dto);
                                }
                            }
                        }
                    }
                }
            }

            PagedResult<YjCarDto> pList = new PagedResult<YjCarDto>();
            pList.rows = returnlist.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList();
            pList.pagesize = filters.rows;
            pList.page = filters.page;
            pList.records = returnlist.Count;
            return Json(pList);
        }

        /// <summary>
        /// 验证账号是否已经存在
        /// </summary>
        /// <param name="loginName">仓库代码</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> VerifyAccount(string account)
        {
            var isExists = await _yjuserService.ExistsAccountAsync(account);
            return isExists ? Json("用户已经存在") : Json(data: true);
        }

        /// <summary>
        /// 根据区域获取客户
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetAreUserSum()
        {
            var result = await _yjuserService.GetAreUser();
            return Json(result);
        }

        /// <summary>
        /// 通过接口获取车辆信息
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> Getcarinfo(string val)
        {
            var str = "";
            var data1 = await _sysService.GetSingleTerminalInfo(val);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(data1);
            if (json1["data"].ToString() != "[]")
            {
                var data3 = await _sysService.GetMotorCade(json1["data"][0]["MOTORCADE_ID"].ToString());
                JObject json3 = (JObject)JsonConvert.DeserializeObject(data3);
                str = json1["data"][0]["TERMINALS_ID"].ToString() +"|"+ json1["data"][0]["DISPLAY_NAME"].ToString() +"|"+
                    json1["data"][0]["SELF_MADE_NUMBER"].ToString() +"|"+ json1["data"][0]["MOTORCADE_ID"].ToString();
                if (json3["data"].ToString() != "[]")
                {
                    str = str + "|" + json3["data"][0]["MOTORCADE_NAME"];
                }
            }
            
            //var data2 = await _sysService.GetPageList(val);
            //JObject json2 = (JObject)JsonConvert.DeserializeObject(data2);
            //var result = await _yjuserService.Getcarinfo(val);
            return Json(str);
        }

        /// <summary>
        /// 通过接口获取车辆信息
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> Getcarinfocarnum(string val)
        {
            var str = "";
            var data1 = await _sysService.GetPageList(val);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(data1);
            if (json1["data"].ToString() != "[]")
            {
                var data3 = await _sysService.GetMotorCade(json1["data"][0]["MOTORCADE_ID"].ToString());
                JObject json3 = (JObject)JsonConvert.DeserializeObject(data3);
                str = json1["data"][0]["TERMINALS_ID"].ToString() + "|" + json1["data"][0]["SIM_ID"].ToString() + "|" +
                    json1["data"][0]["SELF_MADE_NUMBER"].ToString() + "|" + json1["data"][0]["MOTORCADE_ID"].ToString();
                if (json3["data"].ToString() != "[]")
                {
                    str = str + "|" + json3["data"][0]["MOTORCADE_NAME"];
                }
            }

            //var data2 = await _sysService.GetPageList(val);
            //JObject json2 = (JObject)JsonConvert.DeserializeObject(data2);
            //var result = await _yjuserService.Getcarinfo(val);
            return Json(str);
        }

        /// <summary>
        /// 根据用户与车队获取车辆总数
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="motorCadeId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCarSumByMotorCade(string userId, string motorCadeId)
        {
            var result = await _sysService.GetMotorCadeCarSum(userId, motorCadeId);
            return Json(result);
        }

        /// <summary>
        /// 查看巡检用户
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("巡检用户-查看巡检用户")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _yjuserService.FindAsync(id);


            return View(dto);
        }

        /// <summary>
        /// 批量编辑车队信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("巡检用户-批量编辑巡检用户下的车队信息")]
        public async Task<IActionResult> EditAllMotorCadeInfo()
        {
            return View();
        }

        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> Removecar(string id)
        {
            var isExists = await _yjuserService.Removecars(id);
            return Json(isExists);
        }

        [Description("油检用户-处理历史数据（油检车辆及车队）冗余的问题")]
        [IgnoreRightFilter]
        public async Task<IActionResult> Processed()
        {
            var yjUserList = await _context.XJUser.Where(x => !x.IsDeleted && x.Typenum == 1).ToListAsync();
            var yjUserIds = yjUserList.Select(x => x.Id).ToArray();
            var yjCarList = await _context.YjCar.Where(x => !x.IsDeleted).ToListAsync();
            var motorCadeInfoList = _context.MotorCadeInfo.Where(x => !x.IsDeleted).ToList(); //读取全部车队数据

            #region-------第一步-------------
            //不需要处理的车辆
            var queryUntreated = yjCarList.Where(x => yjUserIds.Contains(x.UserId));
            var queryUntreatedList = queryUntreated.ToList();
            var sum = queryUntreatedList.Count;

            //所有的车辆
            var query = yjCarList.Where(x => !x.IsDeleted);
            var count = query.ToList().Count;

            var queruProcessed = query.Except(queryUntreated,new YjcarComparer());
            var yjCarProcessed = queruProcessed.ToList();//需要处理的车辆

            //需要处理的车辆关联的车队
            var motorCadeInfoProcessed = from a in motorCadeInfoList join b in yjCarProcessed.ToList() on a.CBLId equals b.CBL_MotorcadeId where a.XJUserId == b.UserId select new MotorCadeInfoEntity();
            var motorCadeInfoProcessedList = motorCadeInfoProcessed.ToList();
            if (motorCadeInfoProcessedList.Count > 0)
            {
                foreach (var item in motorCadeInfoProcessedList)
                {
                    _context.MotorCadeInfo.Remove(item);
                }
            }

            if (yjCarProcessed.Count > 0)
            {
                foreach (var item in yjCarProcessed)
                {
                    _context.YjCar.Remove(item);
                }
            }

            string str = "第一步处理" + yjCarProcessed.Count + "辆车及" + motorCadeInfoProcessedList.Count + "车队";
            await _context.SaveChangesAsync();
            #endregion-----------------------------------

            #region-------------第二步，在不需要处理的车辆中处理掉没有车队的车辆-------------------
            List<YjCarEntity> yjCarEntities = new List<YjCarEntity>();
            if (queryUntreatedList.Count > 0)
            {
                //在不需要处理的车辆中找出没有车队的车辆并处理掉
                foreach (var item in queryUntreatedList)
                {
                    var motorCadeInfoEntity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == item.CBL_MotorcadeId && x.XJUserId == item.UserId);
                    if (null == motorCadeInfoEntity)
                    {
                        yjCarEntities.Add(item);
                    }
                }
            }

            if (yjCarEntities.Count > 0)
            {
                foreach (var item in yjCarEntities)
                {
                    _context.YjCar.Remove(item);
                }
                await _context.SaveChangesAsync();
            }
            #endregion----------------------------------------------------------------------------

            str = str + "第二步处理" + yjCarEntities.Count + "辆车";

            return Json("处理完成"+ str);
        }

    }
}