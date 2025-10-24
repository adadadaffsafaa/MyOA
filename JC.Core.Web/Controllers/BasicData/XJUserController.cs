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

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 巡检用户
    /// </summary>
    [Description("巡检用户控制器")]
    [Authorize]
    public class XJUserController : Controller
    {
        private readonly ISysService _sysService;
        private readonly ITypeService _typeService;
        private readonly IXJUserService _xjuserService;
        private readonly IMotorCadeInfoService _motorCadeInfoService;
        private readonly ICarInfoService _carInfoService;
        private readonly IXJDataService _XJDataService;
        private readonly ICarAbnormalService _CarAbnormalService;
        private readonly IHistoryContactsService _HistoryContactsService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        static readonly HttpClient Client = new HttpClient();
        private readonly IUserService _userService;

        public XJUserController(IXJUserService xjuserService,
            IMapper mapper, ISysService sysService,
            ITypeService typeService,
            IMotorCadeInfoService motorCadeInfoService,
            ICarInfoService carInfoService,
            IXJDataService XJDataService,
            ICarAbnormalService CarAbnormalService,
            IHistoryContactsService HistoryContactsService,
            MySQLContext contextSvc, IUserService userSvc)
        {
            _xjuserService = xjuserService;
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
            var recordurl = string.Format("/{0}/{1}", "XJUser", "Select");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "XJUser", "Edit");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Edit = Edit;

            //操作记录
            var recordurl2 = string.Format("/{0}/{1}", "XJUser", "XJUser_DataLog");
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
            return View(new XJUserAddDto());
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
            var dto = await _xjuserService.FindAsync(id);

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
            string rs = await _sysService.GetRelationByUserID(cblId);//根据车百路ID获取与用户关联的车辆
            JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);

            //获得车队CBLID
            List<string> ddddd = new List<string>();
            var cctv = json1["response"]["data"].ToList();
            foreach (var item in cctv)
            {
                ddddd.Add(item["MOTORCADE_ID"].ToString());
            }

            Hashtable ht = new Hashtable();
            List<string> MotorCadeList = new List<string>();//用于字典互斥删除

            //去重
            HashSet<string> hs = new HashSet<string>(ddddd);
            foreach (var item in hs)
            {
                //查询本地车队数据
                //MotorCadeInfoDto motorCade = await _motorCadeInfoService.FindByCBLId(item);//根据车百路车队ID查找车
                var motorCade_ = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.XJUserId == xjUserId && x.CBLId == item); ;//根据车百路车队ID查找车
                var motorCade = _mapper.Map<MotorCadeInfoEntity, MotorCadeInfoDto>(motorCade_);
                

                //获取最新车队信息  
                string cblmotorCade = await _sysService.GetMotorCade(item);
                JObject cblMotorCadeJson = (JObject)JsonConvert.DeserializeObject(cblmotorCade);

                for (int j = 0; j < cblMotorCadeJson["data"].Count(); j++)
                {
                    MotorCadeList.Add(cblMotorCadeJson["data"][j]["MOTORCADE_ID"].ToString());
                }

                //MotorCadeList.Add();

                //根据车队ID获取车辆总数(获得车队车辆数)
                var carSum = await _sysService.GetMotorCadeCarSum(cblId, item);

                //如果本地数据车队数据中【不存在此车队】，车队为车百路中新增的，则为本地数据新增此车队，【存在此车队】则更新车队内最新的车数量
                if (motorCade == null)
                {
                    MotorCadeInfoAddDto motorCadeInfoAdd = new MotorCadeInfoAddDto();
                    motorCadeInfoAdd.XJUserId = xjUserId;
                    motorCadeInfoAdd.CarNum = carSum;
                    motorCadeInfoAdd.MotorCadeName = cblMotorCadeJson["data"][0]["MOTORCADE_NAME"].ToString();
                    motorCadeInfoAdd.CBLId = cblMotorCadeJson["data"][0]["MOTORCADE_ID"].ToString();
                    motorCadeInfoAdd.IsXJ = "是";
                    //新增改动的车队
                    await _motorCadeInfoService.AddAsync(motorCadeInfoAdd);

                    //新增JXData数据
                }
                else
                {
                    motorCade.MotorCadeName = cblMotorCadeJson["data"][0]["MOTORCADE_NAME"].ToString();
                    motorCade.CarNum = carSum;
                    var updatedto = _mapper.Map<MotorCadeInfoDto, MotorCadeInfoUpdateDto>(motorCade);
                    updatedto.UserName = User.Identity.GetLoginUserName();
                    updatedto.OperateMethodName = "巡检用户-获取最新车队信息";
                    //更新变动车队
                    var ddr = await _motorCadeInfoService.UpdateAsync(updatedto);


                    //更新JXData数据
                }
            }

            //__________________________【对比车百路增删车队为最新车百路车队】_________________________________________
            //得到本地OA车队
            var MotorCade_List = _context.MotorCadeInfo.Where(u => !u.IsDeleted && u.XJUserId == xjUserId).ToList();
            //创建一个字典，作为容器
            Dictionary<string, string> dic = new Dictionary<string, string>();
            foreach (var itemCBL in MotorCadeList)
            {
                dic.Add(itemCBL, itemCBL);
            }
            foreach (var itemOA in MotorCade_List)
            {
                //对比key后删除（删除车百路中已经不存在的车队）
                if (!dic.ContainsKey(itemOA.CBLId))
                {
                    //----【删除车队】----
                    itemOA.IsDeleted = true;
                    _context.MotorCadeInfo.Update(itemOA);

                    //----【同时删掉xjdata中的车队数据】-----
                    var Delete_XJData = _context.XJData.Where(u => !u.IsDeleted && u.MotorCadeid == itemOA.Id).ToList();
                    foreach (var item_XJData in Delete_XJData)
                    {
                        item_XJData.IsDeleted = true;
                        _context.XJData.Update(item_XJData);
                    }


                    //同时删掉车队下的车辆


                    //提交删除
                    var x = await _context.SaveChangesAsync() > 0;
                }

            }

            //________________________________________________________________________

            //获取最新车队
            MotorCadeInfoFilters motorCadeInfoFilters = new MotorCadeInfoFilters();
            motorCadeInfoFilters.page = 1;
            motorCadeInfoFilters.rows = 100;
            motorCadeInfoFilters.XJUserId = xjUserId;
            var result = await _motorCadeInfoService.SearchAsync(motorCadeInfoFilters);
            return Json(result);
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
            if (ModelState.IsValid)
            {
                var result = await _xjuserService.AddAsync(dto);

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
                        motorCadeInfos[i].XJUserId = result;

                        var mResult = await _motorCadeInfoService.AddAsync(motorCadeInfos[i]);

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
                        #region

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




                        //---------------------------下调用接口部分做抛出异常处理-----------------------------------
                        try
                        {
                            #region
                            //组装数据【巡检数据】
                            XJDataAddDto XJData = new XJDataAddDto()
                            {
                                CBLId = motorCadeInfos[i].CBLId,//车队车百路ID
                                Area = motorCadeInfos[i].MotorCadeArea,//区域
                                CostomerName = dto.CostomerName,//客户名称
                                CostomerLevel = dto.CostomerTypeName,//客户级别
                                CostomerType = dto.UserType,//客户类型
                                MotorCadeName = motorCadeInfos[i].MotorCadeName,//车队名称
                                MotorCadeid = mResult,//车队名称
                                LoginName = dto.CBLAccount,//车百路账号
                                XJDate = DateTime.Now.ToString(),

                                SumNum = motorCadeInfos[i].CarNum.ToString(),//总车辆数
                                NormalNum = NormalNum_Count.ToString(),//正常车辆数
                                AbnormalNum = AbnormalNum_Count.ToString(),//异常车辆数
                                ProcessNum = AbnormalNum_Count.ToString(),//未处理车辆数
                                NomaintainNum = "0",//未安排维护车辆数
                                CarNum = 0, //需要维护车辆数
                                Business = dto.Business,//业务负责人

                                XJAreaName = (type_xJAreaName == null) ? "" : type_xJAreaName.XJAreaName,//巡检区域
                                JFAreaName = (type_xJAreaName == null) ? "" : type_xJAreaName.JFAreaName,//巡检区域

                                //XJAreaName = motorCadeInfos[i].MotorCadeArea,//所属巡检区域
                                //JFAreaName = motorCadeInfos[i].MotorCadeArea,//所属技服区域
                                Remarks = motorCadeInfos[i].Remarks//备注
                            };
                            var XJDataResult = await _XJDataService.AddAsync(XJData);


                            //创建List集合，用于存放车辆终端的TERMINALS_ID
                            List<String> list = new List<string>();

                            //根据用户与车队获取终端
                            string rs_GetUserAndCar = await _sysService.GetDataByTerminalsForMotor(dto.CBLId, motorCadeInfos[i].CBLId);
                            JObject json4 = (JObject)JsonConvert.DeserializeObject(rs_GetUserAndCar);
                            //JArray json4 = (JArray)JsonConvert.DeserializeObject(rs_GetUserAndCar);
                            var CarList = json4["response"]["data"].ToList();
                            var terminastring = "";
                            foreach (var item in CarList)
                            {
                                var TERMINALS_ID = item["TERMINALS_ID"];
                                list.Add(TERMINALS_ID.ToString());
                                if (terminastring == "")
                                {
                                    terminastring = TERMINALS_ID.ToString();
                                }
                                else 
                                {
                                    terminastring = terminastring + "," + TERMINALS_ID.ToString();
                                }
                            }


                            //【特殊情况】为一次性查询后终端数据超过164辆车时，将车进行分割为小于或等于 <= 164以下
                            #region
                            List<JToken> rs_ZDList = new List<JToken>();//定义一个JToken集合用来存放最后的终端数据
                            //当一次性查询终端数超过164时，需要将其分组操作
                            if (list.Count() > 164)
                            {
                                List<List<string>> listGroup = new List<List<string>>();//得到分割的组数
                                //以164为一组分割
                                int j = 164;
                                for (int x = 0; x < list.Count; x += 164)
                                {
                                    List<string> cList = new List<string>();
                                    cList = list.Take(j).Skip(x).ToList();
                                    j += 164;
                                    listGroup.Add(cList);
                                }

                                List<JToken> Z_List = new List<JToken>();
                                //将分好的组进行循环
                                foreach (var item_listGroup in listGroup)
                                {

                                    var aaa = "";
                                    //将集合转为Json格式
                                    foreach (var TERMINALS_ID in item_listGroup)
                                    {

                                        if (aaa == "")
                                        {
                                            aaa = TERMINALS_ID.ToString();
                                        }
                                        else
                                        {
                                            aaa = aaa + "," + TERMINALS_ID.ToString();
                                        }
                                    }
                                    //将集合转为Json格式
                                    String json_ = JsonConvert.SerializeObject(item_listGroup);
                                    //根据TERMINALS_ID获取最后终端数据
                                    string Get_ = await _sysService.GetTerminalsInfo(aaa);
                                    JObject JK_Json = (JObject)JsonConvert.DeserializeObject(Get_);

                                    //Z_List = JK_Json["rows"].ToList();
                                    Z_List.AddRange(JK_Json["response"]["data"].ToList());
                                }
                                rs_ZDList = Z_List;
                            }
                            else
                            {//将集合转为Json格式
                                String json = JsonConvert.SerializeObject(list);
                                //根据TERMINALS_ID获取最后终端数据
                                string rs_ZD = await _sysService.GetTerminalsInfo(terminastring);
                                JObject json5 = (JObject)JsonConvert.DeserializeObject(rs_ZD);
                                rs_ZDList = json5["response"]["data"].ToList();
                            }
                            #endregion


                            //查询异常间隔时间表
                            var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.Where(item => !item.IsDeleted).ToListAsync();
                            var JGSJ = CarXJAbnormalTime_Data.FirstOrDefault().CarXJAbnormalTime;//异常时间
                            var DW = CarXJAbnormalTime_Data.FirstOrDefault().Company;//单位

                            //循环车队下的车辆终端
                            foreach (var item1 in rs_ZDList)
                            {
                                var DISPLAY_NAME = item1["DISPLAY_NAME"];//车牌号
                                var LOCATION_TIME = item1["LOCATION_TIME"];//位置
                                var IO_STATE = item1["IO_STATE"];//正反转，if ((item.IO_STATE & 0x800) == 0x800) {sZhengFanZhuan = "反转";} else if ((item.IO_STATE & 0x1000) == 0x1000) {sZhengFanZhuan = "正转";}

                                var SPEED_SATELLITE = item1["SPEED_SATELLITE"];//卫星速度
                                var SPEED_SENSOR = item1["SPEED_SENSOR"];//传感器速度

                                var ACC_CHANGE_TIME = item1["ACC_CHANGE_TIME"];//ACC开时，点火续时：当前时间
                                var ACCON_STATIC_FLAG = item1["ACCON_STATIC_FLAG"];
                                var ACCON_STATIC_TIME = item1["ACCON_STATIC_TIME"];//静止续时：当前时间
                                var VOLTAGE = item1["VOLTAGE"];//电压
                                var STATE = item1["STATE"];//不定位：STATE & 0x02 != 0x02 ，离线： STATE & 0x01 != 0x01

                                var LONGITUDE = item1["LONGITUDE"];//经度
                                var LATITUDE = item1["LATITUDE"];//纬度

                                var stateText = "";//异常类型

                                //车百路终端最后一次传回的位置时间
                                var ssss = LOCATION_TIME.ToString();
                                var CBLLasTime = Convert.ToDateTime(ssss);
                                //当前时间
                                DateTime GetNowTime = DateTime.Now;
                                //目前已经离线的时长
                                System.TimeSpan T3 = GetNowTime - CBLLasTime;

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
                                        if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
                                        {
                                            AbnormalNum_Count += 1;
                                            AbnormalType = "不定位";
                                            YNAbnormal = "是";
                                            AbnormalDate = CBLLasTime;
                                        }
                                        else //车辆正常时
                                        {
                                            NormalNum_Count += 1;
                                            AbnormalType = "";//当为大于设定时间时，为离线
                                            YNAbnormal = "否";
                                            AbnormalDate = null;
                                            getMinute = 0;
                                        }
                                    }
                                }
                                if (DW == "小时")
                                {
                                    getMinute = T3.TotalHours; //将这个天数转换成小时, 返回值是double类型的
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
                                        if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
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
                                if (DW == "天")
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
                                        if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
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


                                //组装数据【异常车辆】
                                CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
                                {
                                    TerminalID = item1["TERMINALS_ID"].ToString(),//终端ID
                                    SimID = item1["SIM_ID"].ToString(),//Sim卡号
                                    CarNum = item1["DISPLAY_NAME"].ToString(),//车牌号
                                    CarNumber = "",//自编号
                                    MotorCadeInfoId = mResult,//所属车队ID
                                    CBLId = "",//车百路平台车辆ID
                                               //DriverTel = "",//司机联系电话
                                    YNAbnormal = YNAbnormal,//是否异常
                                    AbnormalType = AbnormalType,//异常类型

                                    AbnormalDate = CBLLasTime,//异常时间
                                    AbnormalDuration = Convert.ToInt32(getMinute),//异常时长
                                    TimeUnit = DW,

                                    FollowUp = "",//本次跟进情况
                                    QThreemaintain = "",//前三次维护情况
                                    XJDataID = XJDataResult,//巡检数据ID
                                    Remarks = ""//备注
                                };
                                var CarAbnormalResult = await _CarAbnormalService.AddAsync(CarAbnormal);


                            }

                            //上面做完巡检数据的添加后，将异常车辆数量更新到所属的车队中
                            //查询刚添加进去的巡检数据
                            var XJData_Data = await _context.XJData.Where(item => !item.IsDeleted && item.Id == XJDataResult).ToListAsync();
                            XJDataUpdateDto XJData_Update = new XJDataUpdateDto()
                            {
                                Id = XJData_Data.FirstOrDefault().Id,

                                CBLId = motorCadeInfos[i].CBLId,//车队车百路ID
                                Area = motorCadeInfos[i].MotorCadeArea,//区域
                                CostomerName = dto.CostomerName,//客户名称
                                CostomerLevel = dto.CostomerTypeName,//客户级别
                                CostomerType = dto.UserType,//客户类型
                                MotorCadeName = motorCadeInfos[i].MotorCadeName,//车队名称
                                LoginName = dto.CBLAccount,//车百路账号
                                XJDate = DateTime.Now.ToString(),

                                SumNum = motorCadeInfos[i].CarNum.ToString(),//总车辆数
                                NormalNum = NormalNum_Count.ToString(),//正常车辆数
                                AbnormalNum = AbnormalNum_Count.ToString(),//异常车辆数
                                ProcessNum = AbnormalNum_Count.ToString(),//未处理车辆数
                                CarNum = 0,//需要维护车辆数
                                NomaintainNum = "0",//未安排维护车辆数

                                Business = dto.Business,//业务负责人
                                XJAreaName = motorCadeInfos[i].MotorCadeArea,//所属巡检区域
                                JFAreaName = motorCadeInfos[i].MotorCadeArea,//所属技服区域
                                Remarks = motorCadeInfos[i].Remarks//备注
                            };

                            var XJDataResult_Update = await _XJDataService.UpdateAsync(XJData_Update);

                            #endregion
                        }
                        catch (Exception e)//----------------因为某个原因异常时，保证巡检数据正常添加--------------
                        {
                            #region
                            //捕获异常并打印出来
                            Console.WriteLine("我是抛出异常：" + e);

                            //保证巡检数据正常添加
                            //组装数据【巡检数据】
                            XJDataAddDto XJData = new XJDataAddDto()
                            {
                                CBLId = motorCadeInfos[i].CBLId,//车队车百路ID
                                Area = motorCadeInfos[i].MotorCadeArea,//区域
                                CostomerName = dto.CostomerName,//客户名称
                                CostomerLevel = dto.CostomerTypeName,//客户级别
                                CostomerType = dto.UserType,//客户类型
                                MotorCadeName = motorCadeInfos[i].MotorCadeName,//车队名称
                                MotorCadeid = mResult,//车队名称
                                LoginName = dto.CBLAccount,//车百路账号
                                XJDate = DateTime.Now.ToString(),

                                SumNum = "0",//总车辆数
                                NormalNum = "0",//正常车辆数
                                AbnormalNum = "0",//异常车辆数
                                ProcessNum = "0",//未处理车辆数
                                NomaintainNum = "0",//未安排维护车辆数
                                CarNum = 0, //需要维护车辆数
                                Business = dto.Business,//业务负责人

                                //XJAreaName = type_xJAreaName.XJAreaName,//巡检区域
                                //JFAreaName = type_xJAreaName.JFAreaName,//巡检区域
                                XJAreaName = (type_xJAreaName == null) ? "" : type_xJAreaName.XJAreaName,//巡检区域
                                JFAreaName = (type_xJAreaName == null) ? "" : type_xJAreaName.JFAreaName,//巡检区域

                                //XJAreaName = motorCadeInfos[i].MotorCadeArea,//所属巡检区域
                                //JFAreaName = motorCadeInfos[i].MotorCadeArea,//所属技服区域
                                Remarks = motorCadeInfos[i].Remarks//备注
                            };
                            Console.WriteLine("我是catch巡检数据：" + XJData);
                            var XJDataResult = await _XJDataService.AddAsync(XJData);
                            Console.WriteLine("我是catch巡检数据提交返回：" + XJDataResult);

                            #endregion
                        }



                    }
                    return RedirectToAction("Index");
                }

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
        [Description("巡检用户-编辑操作")]
        public async Task<IActionResult> Edit(XJUserUpdateDto dto, string postData)
        {
            if (ModelState.IsValid)
            {
                var result = await _xjuserService.UpdateAsync(dto);
                //     if (result)
                //      {
                //更新车队
                //添加车队
                List<MotorCadeInfoUpdateDto> motorCadeInfos = JsonHelper.DeserializeJsonToList<MotorCadeInfoUpdateDto>(postData);
                for (int i = 0; i < motorCadeInfos.Count; i++)
                {
                    motorCadeInfos[i].UserName = User.Identity.GetLoginUserName();
                    motorCadeInfos[i].OperateMethodName = "巡检用户-编辑操作";
                    var mResult = await _motorCadeInfoService.UpdateAsync(motorCadeInfos[i]);

                    var XJData_Data = await _context.XJData.FirstOrDefaultAsync(item => !item.IsDeleted && item.MotorCadeid == motorCadeInfos[i].Id);
                    //进行判断，【不存在】的车队就新增进去，【存在的车队】就更新数据
                    if (XJData_Data == null)
                    {
                        //获得车队车百路id
                        var GetMotorCadeCBLID = _context.MotorCadeInfo.Where(x => x.Id == motorCadeInfos[i].Id);

                        var type_xJAreaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.AreaName == motorCadeInfos[i].MotorCadeArea);

                        var NormalNum_Count = 0;//正常车辆数
                        var AbnormalNum_Count = 0;//异常车辆数
                        #region
                        //组装数据【巡检数据】
                        XJDataAddDto XJData_Add = new XJDataAddDto()
                        {
                            CBLId = GetMotorCadeCBLID.FirstOrDefault().CBLId,//车队车百路ID
                            Area = motorCadeInfos[i].MotorCadeArea,//区域
                            CostomerName = dto.CostomerName,//客户名称
                            CostomerLevel = dto.CostomerTypeName,//客户级别
                            CostomerType = dto.UserType,//客户类型
                            MotorCadeName = motorCadeInfos[i].MotorCadeName,//车队名称
                            MotorCadeid = motorCadeInfos[i].Id,//车队id
                            LoginName = dto.CBLAccount,//车百路账号
                            XJDate = DateTime.Now.ToString(),

                            SumNum = motorCadeInfos[i].CarNum.ToString(),//总车辆数
                            NormalNum = "0",//正常车辆数
                            AbnormalNum = "0",//异常车辆数
                            ProcessNum = "0",//未处理车辆数
                            NomaintainNum = "0",//未安排维护车辆数
                            CarNum = 0, //需要维护车辆数
                            Business = dto.Business,//业务负责人

                            //XJAreaName = type_xJAreaName.XJAreaName,//巡检区域
                            //JFAreaName = type_xJAreaName.JFAreaName,//巡检区域
                            XJAreaName = (type_xJAreaName == null) ? "" : type_xJAreaName.XJAreaName,//巡检区域
                            JFAreaName = (type_xJAreaName == null) ? "" : type_xJAreaName.JFAreaName,//巡检区域

                            //XJAreaName = motorCadeInfos[i].MotorCadeArea,//所属巡检区域
                            //JFAreaName = motorCadeInfos[i].MotorCadeArea,//所属技服区域
                            Remarks = motorCadeInfos[i].Remarks//备注
                        };
                        var XJDataResult = await _XJDataService.AddAsync(XJData_Add);

                        //创建List集合，用于存放车辆终端的TERMINALS_ID
                        List<String> list = new List<string>();

                        //根据用户与车队获取终端
                        string rs_GetUserAndCar = await _sysService.GetDataByTerminalsForMotor(dto.CBLId, GetMotorCadeCBLID.FirstOrDefault().CBLId);
                        JObject json4 = (JObject)JsonConvert.DeserializeObject(rs_GetUserAndCar);
                        //JArray json4 = (JArray)JsonConvert.DeserializeObject(rs_GetUserAndCar);
                        var CarList = json4["response"]["data"].ToList();
                        var terminastring = "";
                        foreach (var item in CarList)
                        {                            
                            var TERMINALS_ID = item["TERMINALS_ID"];
                            if (terminastring == "")
                            {
                                terminastring = TERMINALS_ID.ToString();
                            }
                            else
                            {
                                terminastring = terminastring + "," + TERMINALS_ID.ToString();
                            }
                            list.Add(TERMINALS_ID.ToString());
                        }

                        //【特殊情况】为一次性查询后终端数据超过164辆车时，将车进行分割为小于或等于 <= 164以下
                        #region
                        List<JToken> rs_ZDList = new List<JToken>();//定义一个JToken集合用来存放最后的终端数据
                                                                    //当一次性查询终端数超过164时，需要将其分组操作
                        if (list.Count() > 164)
                        {
                            List<List<string>> listGroup = new List<List<string>>();//得到分割的组数
                                                                                    //以164为一组分割
                            int j = 164;
                            for (int x = 0; x < list.Count; x += 164)
                            {
                                List<string> cList = new List<string>();
                                cList = list.Take(j).Skip(x).ToList();
                                j += 164;
                                listGroup.Add(cList);
                            }

                            List<JToken> Z_List = new List<JToken>();
                            //将分好的组进行循环
                            foreach (var item_listGroup in listGroup)
                            {
                                var aaa = "";
                                foreach (var item in item_listGroup)
                                {
                                    if (aaa == "")
                                    {
                                        aaa = item.ToString();
                                    }
                                    else
                                    {
                                        aaa = aaa + "," + item.ToString();
                                    }
                                }
                                //将集合转为Json格式
                                String json_ = JsonConvert.SerializeObject(item_listGroup.ToString());
                                //根据TERMINALS_ID获取最后终端数据
                                string Get_ = await _sysService.GetTerminalsInfo(aaa);
                                JObject JK_Json = (JObject)JsonConvert.DeserializeObject(Get_);

                                //Z_List = JK_Json["rows"].ToList();
                                Z_List.AddRange(JK_Json["response"]["data"].ToList());
                            }
                            rs_ZDList = Z_List;
                        }
                        else
                        {
                            //将集合转为Json格式
                            String json = JsonConvert.SerializeObject(list);
                            //根据TERMINALS_ID获取最后终端数据
                            string rs_ZD = await _sysService.GetTerminalsInfo(terminastring);
                            JObject json5 = (JObject)JsonConvert.DeserializeObject(rs_ZD);
                            rs_ZDList = json5["response"]["data"].ToList();
                        }
                        #endregion

                        //查询异常间隔时间表
                        var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.Where(item => !item.IsDeleted).ToListAsync();
                        var JGSJ = CarXJAbnormalTime_Data.FirstOrDefault().CarXJAbnormalTime;//异常时间
                        var DW = CarXJAbnormalTime_Data.FirstOrDefault().Company;//单位

                        //循环车队下的车辆终端
                        foreach (var item1 in rs_ZDList)
                        {
                            var DISPLAY_NAME = item1["DISPLAY_NAME"];//车牌号
                            var LOCATION_TIME = item1["LOCATION_TIME"];//位置
                            var IO_STATE = item1["IO_STATE"];//正反转，if ((item.IO_STATE & 0x800) == 0x800) {sZhengFanZhuan = "反转";} else if ((item.IO_STATE & 0x1000) == 0x1000) {sZhengFanZhuan = "正转";}

                            var SPEED_SATELLITE = item1["SPEED_SATELLITE"];//卫星速度
                            var SPEED_SENSOR = item1["SPEED_SENSOR"];//传感器速度

                            var ACC_CHANGE_TIME = item1["ACC_CHANGE_TIME"];//ACC开时，点火续时：当前时间
                            var ACCON_STATIC_FLAG = item1["ACCON_STATIC_FLAG"];
                            var ACCON_STATIC_TIME = item1["ACCON_STATIC_TIME"];//静止续时：当前时间
                            var VOLTAGE = item1["VOLTAGE"];//电压
                            var STATE = item1["STATE"];//不定位：STATE & 0x02 != 0x02 ，离线： STATE & 0x01 != 0x01

                            var LONGITUDE = item1["LONGITUDE"];//经度
                            var LATITUDE = item1["LATITUDE"];//纬度

                            var stateText = "";//异常类型

                            //车百路终端最后一次传回的位置时间
                            var ssss = LOCATION_TIME.ToString();
                            var CBLLasTime = Convert.ToDateTime(ssss);
                            //当前时间
                            DateTime GetNowTime = DateTime.Now;
                            //目前已经离线的时长
                            System.TimeSpan T3 = GetNowTime - CBLLasTime;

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
                                    if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
                                    {
                                        AbnormalNum_Count += 1;
                                        AbnormalType = "不定位";
                                        YNAbnormal = "是";
                                        AbnormalDate = CBLLasTime;
                                    }
                                    else //车辆正常时
                                    {
                                        NormalNum_Count += 1;
                                        AbnormalType = "";//当为大于设定时间时，为离线
                                        YNAbnormal = "否";
                                        AbnormalDate = null;
                                        getMinute = 0;
                                    }
                                }
                            }
                            if (DW == "小时")
                            {
                                getMinute = T3.TotalHours; //将这个天数转换成小时, 返回值是double类型的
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
                                    if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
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
                            if (DW == "天")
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
                                    if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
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




                        }

                        //上面做完巡检数据的添加后，将异常车辆数量更新到所属的车队中
                        //查询刚添加进去的巡检数据
                        var XJData_Data_ = await _context.XJData.Where(item => !item.IsDeleted && item.Id == XJDataResult).ToListAsync();
                        XJDataUpdateDto XJData_Update = new XJDataUpdateDto()
                        {
                            Id = XJData_Data_.FirstOrDefault().Id,

                            CBLId = GetMotorCadeCBLID.FirstOrDefault().CBLId,//车队车百路ID
                            Area = motorCadeInfos[i].MotorCadeArea,//区域
                            CostomerName = dto.CostomerName,//客户名称
                            CostomerLevel = dto.CostomerTypeName,//客户级别
                            CostomerType = dto.UserType,//客户类型
                            MotorCadeName = motorCadeInfos[i].MotorCadeName,//车队名称
                            LoginName = dto.CBLAccount,//车百路账号
                            XJDate = DateTime.Now.ToString(),

                            SumNum = motorCadeInfos[i].CarNum.ToString(),//总车辆数
                            NormalNum = NormalNum_Count.ToString(),//正常车辆数
                            AbnormalNum = AbnormalNum_Count.ToString(),//异常车辆数
                            ProcessNum = AbnormalNum_Count.ToString(),//未处理车辆数
                            CarNum = 0,//需要维护车辆数
                            NomaintainNum = "0",//未安排维护车辆数

                            Business = dto.Business,//业务负责人
                            XJAreaName = motorCadeInfos[i].MotorCadeArea,//所属巡检区域
                            JFAreaName = motorCadeInfos[i].MotorCadeArea,//所属技服区域
                            Remarks = motorCadeInfos[i].Remarks//备注
                        };
                        var XJDataResult_Update = await _XJDataService.UpdateAsync(XJData_Update);

                        #endregion
                    }
                    else
                    {//此车队已存在，更新就行
                        XJDataUpdateDto XJData_Update = new XJDataUpdateDto()
                        {
                            Id = XJData_Data.Id,

                            CBLId = XJData_Data.CBLId,//车队车百路ID
                            //NormalNum = XJData_Data.NormalNum,//正常车辆数
                            //AbnormalNum = XJData_Data.AbnormalNum,//异常车辆数

                            Area = motorCadeInfos[i].MotorCadeArea,//区域
                            CostomerName = dto.CostomerName,//客户名称
                            CostomerLevel = dto.CostomerTypeName,//客户级别
                            CostomerType = dto.UserType,//客户类型
                            MotorCadeName = motorCadeInfos[i].MotorCadeName,//车队名称                     
                            Business = dto.Business,//业务负责人
                            Remarks = motorCadeInfos[i].Remarks//备注
                        };
                        var xjdata = await _XJDataService.UpdateAsync(XJData_Update);
                    }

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
                result.flag = await _xjuserService.DeleteAsync(ids);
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
            var result = await _xjuserService.SearchAsync(filters);
            return Json(result);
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
            var isExists = await _xjuserService.ExistsAccountAsync(account);
            return isExists ? Json("用户已经存在") : Json(data: true);
        }

        /// <summary>
        /// 根据区域获取客户
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetAreUserSum()
        {
            var result = await _xjuserService.GetAreUser();
            return Json(result);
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
            var dto = await _xjuserService.FindAsync(id);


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
    }
}