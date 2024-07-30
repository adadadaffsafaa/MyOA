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
using System.ComponentModel;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 车辆资料
    /// </summary>
    [Description("车辆资料控制器")]
    [Authorize]
    public class CarInfoController : Controller
    {
        private readonly ISysService _sysService;
        private readonly ICarInfoService _carinfoService;
        private readonly IXJUserService _xJUserService;
        private readonly IMotorCadeInfoService _motorcadeinfoService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public CarInfoController(ISysService sysService,ICarInfoService carinfoService, IMapper mapper,
            IXJUserService xJUserService,
            IMotorCadeInfoService motorcadeinfoService, IUserService userSvc)
        {
            _carinfoService = carinfoService;
            _sysService = sysService;
            _motorcadeinfoService = motorcadeinfoService;
            _xJUserService = xJUserService;
            _mapper = mapper;
            _userService = userSvc;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("车辆资料-首页")]
        public IActionResult Index()
        {
            //2020-6-8权限：查看、处理、操作记录若没有权限，则不用显示此列
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "CarInfo", "Select");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "CarInfo", "Edit");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Edit = Edit;

            //操作记录
            var recordurl2 = string.Format("/{0}/{1}", "CarInfo", "CarInfo_DataLog");
            var DataLog = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.DataLog = DataLog;
            return View();
        }


        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("车辆资料-添加页面")]
        public IActionResult Add()
        {
            return View(new CarInfoAddDto());
        }


        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("车辆资料-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _carinfoService.FindAsync(id);
            var model = _mapper.Map<CarInfoDto, CarInfoUpdateDto>(dto);

            //获取车队信息
            var motorCade =await _motorcadeinfoService.FindAsync(model.MotorCadeInfoId);
            model.MotorCadeInfoName = motorCade.MotorCadeName;
            model.MotorCadeTel = motorCade.MotorCadeTel;

            //获取用户信息
            var xjuser = await _xJUserService.FindAsync(motorCade.XJUserId);
            model.XJUserId = xjuser.Id;
            model.Business = xjuser.Business;
            model.BossTel = xjuser.BossTel;
            model.CBLAccount = xjuser.CBLAccount;
            model.CBLAccountId = xjuser.Id;
            model.CostomerName = xjuser.CostomerName;


            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("车辆资料-添加操作")]
        public async Task<IActionResult> Add(CarInfoAddDto dto)
        {
            if (ModelState.IsValid)
            {
                //检查
                var xJUser = await _xJUserService.FindByCBLAccount(dto.CBLAccount);
                if (null == xJUser)
                {
                    XJUserAddDto xJUserAdd = new XJUserAddDto
                    {
                        CBLAccount = dto.CBLAccount,

                        BossTel = dto.BossTel,
                        CBLId = dto.CBLAccountId,
                        CostomerName = dto.CostomerName,
                        Business = dto.Business,
                        Remarks = dto.Remarks
                    };

                    var xjUserId = await _xJUserService.AddAsync(xJUserAdd);
                    dto.XJUserId = xjUserId;
                }
                else
                {
                    XJUserUpdateDto xJUserUpdate = new XJUserUpdateDto
                    {
                        Id = xJUser.Id,
                        CBLAccount = xJUser.CBLAccount,
                        BossTel = dto.BossTel,
                        CBLId = xJUser.CBLId,
                        CostomerName = dto.CostomerName,
                        Business = dto.Business
                    };
                    await _xJUserService.UpdateAsync(xJUserUpdate);
                    dto.XJUserId = xJUser.Id;
                }
                //检查车队
                MotorCadeInfoDto motorCadeInfo = await _motorcadeinfoService.FindByCBLId(dto.MotorCadeInfoId);
                if (null == motorCadeInfo)
                {
                    MotorCadeInfoAddDto motorCadeInfoAdd = new MotorCadeInfoAddDto
                    {
                        MotorCadeTel = dto.MotorCadeTel,
                        CBLId = dto.MotorCadeInfoId,
                        MotorCadeName = dto.MotorCadeInfoName,
                        XJUserId = dto.XJUserId
                    };
                    var motorCadeId = await _motorcadeinfoService.AddAsync(motorCadeInfoAdd);
                    dto.MotorCadeId = motorCadeId;
                    dto.MotorCadeInfoId = motorCadeId;
                }
                else
                {
                    MotorCadeInfoUpdateDto motorCadeInfoUpdate = new MotorCadeInfoUpdateDto
                    {
                        Id = motorCadeInfo.Id,
                        MotorCadeTel = dto.MotorCadeTel,
                        MotorCadeName = motorCadeInfo.MotorCadeName,
                        MotorCadeArea = motorCadeInfo.MotorCadeArea,
                        MotorCadeAreaId = motorCadeInfo.MotorCadeAreaId,
                        Remarks = motorCadeInfo.Remarks
                    };
                    dto.MotorCadeId = motorCadeInfo.Id;
                    dto.MotorCadeInfoId = motorCadeInfo.Id;
                    motorCadeInfoUpdate.UserName = User.Identity.GetLoginUserName();
                    motorCadeInfoUpdate.OperateMethodName = "车队资料-添加操作";
                    await _motorcadeinfoService.UpdateAsync(motorCadeInfoUpdate);
                }

                var result = await _carinfoService.AddAsync(dto);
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
        [Description("车辆资料-编辑操作")]
        public async Task<IActionResult> Edit(CarInfoUpdateDto dto)
        {
            if (ModelState.IsValid)
            {

                //检查
                var xJUser = await _xJUserService.FindByCBLAccount(dto.CBLAccount);

                XJUserUpdateDto xJUserUpdate = new XJUserUpdateDto
                {
                    Id = xJUser.Id,
                    CBLAccount = xJUser.CBLAccount,
                    BossTel = dto.BossTel,
                    CBLId = xJUser.CBLId,
                    Business = dto.Business,
                };
                await _xJUserService.UpdateAsync(xJUserUpdate);

                var motorCade = await _motorcadeinfoService.FindAsync(dto.MotorCadeInfoId);
                MotorCadeInfoUpdateDto motorCadeInfoUpdate = new MotorCadeInfoUpdateDto
                {
                    MotorCadeTel = dto.MotorCadeTel,
                    MotorCadeName=dto.MotorCadeInfoName,
                    Id = motorCade.Id
                };
                motorCadeInfoUpdate.UserName = User.Identity.GetLoginUserName();
                motorCadeInfoUpdate.OperateMethodName = "车辆资料-编辑操作";
                await _motorcadeinfoService.UpdateAsync(motorCadeInfoUpdate);

                var result = await _carinfoService.UpdateAsync(dto);
                if (result)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("车辆资料-批量删除")]
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _carinfoService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(CarInfoFilters filters)
        {
            var result = await _carinfoService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 校验车牌号
        /// </summary>
        /// <param name="carNum"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> ExistsCarNumAsync(string carNum)
        {
            var isExists = await _carinfoService.ExistsCarNumAsync(carNum);
            return isExists ? Json("车牌号已经存在") : Json(data: true);
        }

        /// <summary>
        /// 根据用户ID获取车
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCarByUserId(string userId, string carNum)
        {
            string rs = await _sysService.GetRelationByUserID(userId);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);

            List<CarInfoDto> carInfos = new List<CarInfoDto>();
            //更新最新车队信息
            for (int i = 0; i < json1["response"]["data"].Count(); i++)
            {
                Console.WriteLine(json1["response"]["data"][i]["MOTORCADE_ID"].ToString());
                CarInfoDto carInfo = new CarInfoDto {
                    CarNum= json1["response"]["data"][i]["DISPLAY_NAME"].ToString(),
                    Id= json1["response"]["data"][i]["TERMINALS_ID"].ToString(),
                    SimID= json1["response"]["data"]["rows"][i]["SIM_ID"].ToString()
                };
                carInfos.Add(carInfo);
            }
            

            return Json(new { value = carInfos });
        }

        /// <summary>
        /// 根据车辆ID获取车信息
        /// </summary>
        /// <param name="terminalsId"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCarInfoById(string terminalsId)
        {
            var carinfo = await _sysService.GetDataFrom(terminalsId);
            return Json(carinfo);
        }
    }
}