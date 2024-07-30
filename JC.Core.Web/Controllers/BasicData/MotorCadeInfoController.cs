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
using JC.Core.Models.BasicData;
using JC.Core.Interfaces.Sys;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Collections;
using System.ComponentModel;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 车队资料
    /// </summary>
    [Description("车队资料控制器")]
    [Authorize]
    public class MotorCadeInfoController : Controller
    {
        private readonly ISysService _sysService;
        private readonly IXJUserService _xJUserService;
        private readonly IMotorCadeInfoService _motorcadeinfoService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public MotorCadeInfoController(IMotorCadeInfoService motorcadeinfoService, 
            IMapper mapper, ISysService sysService,IXJUserService xJUserService, IUserService userSvc)
        {
            _motorcadeinfoService = motorcadeinfoService;
            _mapper = mapper;
            _sysService = sysService;
            _xJUserService = xJUserService;
            _userService = userSvc;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("车队资料-首页")]
        public IActionResult Index()
        {
            //2020-6-8权限：查看、处理、操作记录若没有权限，则不用显示此列
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "MotorCadeInfo", "Select");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "MotorCadeInfo", "Edit");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Edit = Edit;

            //操作记录
            var recordurl2 = string.Format("/{0}/{1}", "MotorCadeInfo", "MotorCadeInfo_DataLog");
            var DataLog = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.DataLog = DataLog;
            return View();
        }


        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("车队资料-添加页面")]
        public IActionResult Add()
        {
            return View(new MotorCadeInfoAddDto());
        }


        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("车队资料-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _motorcadeinfoService.FindAsync(id);
            var model = _mapper.Map<MotorCadeInfoDto, MotorCadeInfoUpdateDto>(dto);

            var xjuser = await _xJUserService.FindAsync(model.XJUserId);
            model.BossTel = xjuser.BossTel;
            model.Business = xjuser.Business;
            model.CostomerName = xjuser.CostomerName;
            model.CostomerTypeId = xjuser.CostomerTypeId;
            model.CostomerTypeName = xjuser.CostomerTypeName;
            model.UserType = xjuser.UserType;
            model.CBLAccountId = xjuser.CBLId;
            model.CBLAccount = xjuser.CBLAccount;
            model.ServiceStandard = xjuser.ServiceStandard;
            model.EndDatestring = xjuser.EndDate != null ? Convert.ToDateTime(xjuser.EndDate).ToString("yyyy-MM-dd") : "";

            //获取车百路用户最新信息
            string rs = await _sysService.GetUserInfo(model.CBLAccountId);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);
            //获取最新名称
            model.CostomerName = json1["response"]["data"][0]["USER_NICKNAME"].ToString();

            //获取车百路车队最新信息
            string mrs = await _sysService.GetMotorCade(model.CBLId);
            JObject cblMotorCadeJson = (JObject)JsonConvert.DeserializeObject(mrs);
            var carSum = await _sysService.GetMotorCadeCarSum(model.CBLAccountId, model.CBLId);

            model.MotorCadeName = cblMotorCadeJson["data"][0]["MOTORCADE_NAME"].ToString();
            model.CarNum = carSum;


            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("车队资料-添加操作")]
        public async Task<IActionResult> Add(MotorCadeInfoAddDto dto)
        {
            if (ModelState.IsValid)
            {
                //检查用户
                var xJUser = await _xJUserService.FindByCBLAccount(dto.CBLAccount);
                if (null == xJUser)
                {
                    XJUserAddDto xJUserAdd = new XJUserAddDto{
                        CBLAccount = dto.CBLAccount,
                        UserType = dto.UserType,
                        BossTel=dto.BossTel,
                        CBLId=dto.CBLAccountId,
                        CostomerName=dto.CostomerName,
                        CostomerTypeId=dto.CostomerTypeId,
                        CostomerTypeName=dto.CostomerTypeName,
                        Business=dto.Business,
                        EndDate=dto.EndDate,
                        ServiceStandard=dto.ServiceStandard,
                        Remarks=dto.Remarks
                    };
                    
                    var xjUserId = await _xJUserService.AddAsync(xJUserAdd);
                    dto.XJUserId = xjUserId;
                }
                else
                {
                    XJUserUpdateDto xJUserUpdate = new XJUserUpdateDto
                    {
                        Id=xJUser.Id,
                        CBLAccount = xJUser.CBLAccount,
                        UserType = dto.UserType,
                        BossTel = dto.BossTel,
                        CBLId = xJUser.CBLId,
                        CostomerName = dto.CostomerName,
                        CostomerTypeId = dto.CostomerTypeId,
                        CostomerTypeName = dto.CostomerTypeName,
                        Business = dto.Business,
                        EndDate = dto.EndDate,
                        ServiceStandard = dto.ServiceStandard
                    };
                    await _xJUserService.UpdateAsync(xJUserUpdate);
                    dto.XJUserId = xJUser.Id;
                }


                var result = await _motorcadeinfoService.AddAsync(dto);
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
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
        [Description("车队资料-编辑操作")]
        public async Task<IActionResult> Edit(MotorCadeInfoUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                //检查
                var xJUser = await _xJUserService.FindByCBLAccount(dto.CBLAccount);

                XJUserUpdateDto xJUserUpdate = new XJUserUpdateDto
                {
                    Id = xJUser.Id,
                    CBLAccount = xJUser.CBLAccount,
                    UserType = dto.UserType,
                    BossTel = dto.BossTel,
                    CBLId = xJUser.CBLId,
                    CostomerName = dto.CostomerName,
                    CostomerTypeId = dto.CostomerTypeId,
                    CostomerTypeName = dto.CostomerTypeName,
                    Business = dto.Business,
                    EndDate = dto.EndDate,
                    ServiceStandard = dto.ServiceStandard
                };
                await _xJUserService.UpdateAsync(xJUserUpdate);
                dto.XJUserId = xJUser.Id;

                dto.UserName = User.Identity.GetLoginUserName();
                dto.OperateMethodName = "车队资料-编辑操作";
                var result = await _motorcadeinfoService.UpdateAsync(dto);
                //if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("车队资料-删除操作")]
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _motorcadeinfoService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(MotorCadeInfoFilters filters)
        {
            var result = await _motorcadeinfoService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 根据用户获取车队区域
        /// </summary>
        /// <param name="xjUserId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<string> GetMotorCadeArea(string xjUserId)
        {
            var result = await _motorcadeinfoService.GetMotorCadeArea(xjUserId).ConfigureAwait(true);
            return result;
        }

        /// <summary>
        /// 根据用户获取车队车辆数量
        /// </summary>
        /// <param name="xjUserId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<int> GetCarSum(string xjUserId)
        {
            var result = await _motorcadeinfoService.GetCarSum(xjUserId).ConfigureAwait(true);
            return result;
        }

        /// <summary>
        /// 根据用户获取车队油检车辆数量
        /// </summary>
        /// <param name="xjUserId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<int> GetOilCarSum(string xjUserId)
        {
            var result = await _motorcadeinfoService.GetOilCarSum(xjUserId).ConfigureAwait(true);
            return result;
        }

        /// <summary>
        /// 根据用户获取车队名称
        /// </summary>
        /// <param name="xjUserId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<string> GetMotorCadeInfo(string xjUserId)
        {
            var result = await _motorcadeinfoService.GetMotorCadeInfo(xjUserId).ConfigureAwait(true);
            return result;
        }

        /// <summary>
        /// 根据用户ID获取车队
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetMotorCadeByUserId(string userId,string motorCadeName)
        {
            string rs = await _sysService.GetRelationByUserID(userId);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);

            Hashtable ht = new Hashtable();
            //更新最新车队信息
            for (int i = 0; i < json1["response"]["data"].Count(); i++)
            {
                Console.WriteLine(json1["response"]["data"][i]["MOTORCADE_ID"].ToString());
                if (ht.ContainsKey(json1["response"]["data"][i]["MOTORCADE_ID"].ToString()))
                {
                    continue;
                }
                else
                {
                    ht.Add(json1["response"]["data"][i]["MOTORCADE_ID"].ToString(), i);
                }
            }
            List<MotorCadeInfoDto> motorCadeInfos = new List<MotorCadeInfoDto>();
            
            //遍历方法一：遍历哈希表中的键
            foreach (string key in ht.Keys)
            {
                MotorCadeInfoDto motorCadeInfo = new MotorCadeInfoDto();
                string motorCades = await _sysService.GetMotorCade(key);
                JObject motorCadeJson = (JObject)JsonConvert.DeserializeObject(motorCades);
                var carSum = await _sysService.GetMotorCadeCarSum(userId, key);

                motorCadeInfo.CarNum = carSum;
                motorCadeInfo.MotorCadeName = motorCadeJson["data"][0]["MOTORCADE_NAME"].ToString();
                motorCadeInfo.CBLId = motorCadeJson["data"][0]["MOTORCADE_ID"].ToString();
                motorCadeInfos.Add(motorCadeInfo);
            }
            return Json(new { value = motorCadeInfos });
        }

        /// <summary>
        /// 校验车队名称
        /// </summary>
        /// <param name="motorCadeName"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> ExistsMotorCadeNameAsync(string motorCadeName)
        {
            var isExists = await _motorcadeinfoService.ExistsMotorCadeNameAsync(motorCadeName);
            return isExists ? Json("车队名称已经存在") : Json(data: true);
        }

        /// <summary>
        /// 查看车队数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("车队资料-查看车队信息")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _motorcadeinfoService.FindAsync(id);
            //if (dto.AbnormalTime != null)
            //{
            //    DateTime aa = DateTime.Parse(dto.AbnormalTime);
            //    TimeSpan span = DateTime.Now.Subtract(aa);


            //    ViewBag.day = span.Days;//天
            //    ViewBag.hour = span.Hours;//时
            //    ViewBag.minutes = span.Minutes;//分
            //}
            //else
            //{
            //    ViewBag.day = "0";//天
            //    ViewBag.hour = "0";//时
            //    ViewBag.minutes = "0";//分

            //}

            return View(dto);
        }
    }
}