using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using System;
using HanSa.Core.Models.Sys;
using JC.Core.Infrastructure;
using System.ComponentModel;
using JC.Core.Data;
using Microsoft.EntityFrameworkCore;
using JC.Core.Models.Filters.XJData;
using JC.Core.Interfaces.Sys;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using JC.Core.Data.Entity.XJData;
using JC.Core.Models.logging;
using JC.Core.Models.Install;
using JC.Core.Interfaces.Install;
using JC.Core.Models.Filters.Install;
using JC.Core.Models.Filters.CKSIMInfo;
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Models.CKSIMInfo;
using JC.Core.Models.XJData;
using HanSa.Core.Infrastructure.Utilities;
using JC.Core.Data.Entity;
using System.Collections;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 安装数据
    /// </summary>
   [Description("安装数据")]
    [Authorize]
    public class InstallController : Controller
    {

        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IUserService _userService;
        private readonly ISysService _sysService;
        private readonly ITypeService _TypeService;
        private readonly IInstallService _InstallService;
        private readonly ICKSIMInfoService _cksiminfoService;
        private readonly IDistributionAreaService _distributionAreaService;

        public InstallController(IDistributionAreaService distributionAreaService,  IMapper mapper, MySQLContext context, IUserService userSvc, ISysService sysService, ITypeService _TypeSvc, IInstallService _InstallSvc, ICKSIMInfoService cksiminfoSvc)
        {

            _mapper = mapper;
            _context = context;
            _userService = userSvc;
            _sysService = sysService;
            _TypeService = _TypeSvc;
            _InstallService = _InstallSvc;
            _cksiminfoService = cksiminfoSvc;
            _distributionAreaService = distributionAreaService;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("安装数据-首页")]
        public IActionResult Index()
        {
            //2020-12-18权限：查看、处理、派单、操作记录若没有权限，则不用显示此列
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "Install", "Select");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "Install", "Edit");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Edit = Edit;

            //派单按钮
            var recordurl2 = string.Format("/{0}/{1}", "Install", "DistributeLeafletsdistributeLeaflets");
            var DistributeLeafletsdistributeLeaflets = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.DistributeLeafletsdistributeLeaflets = DistributeLeafletsdistributeLeaflets;

            //操作记录
            var recordurl3 = string.Format("/{0}/{1}", "Install", "Install_DataLogIndex");
            var DataLog = _userService.HasRightAsync(userid, recordurl3).Result;
            @ViewBag.DataLog = DataLog;

            //操作记录
            var recordurl4 = string.Format("/{0}/{1}", "Install", "Delete");
            var DeleteRight = _userService.HasRightAsync(userid, recordurl4).Result;
            @ViewBag.DeleteRight = DeleteRight;

            //操作记录
            var recordurl5 = string.Format("/{0}/{1}", "Install", "btnExport");
            var Export = _userService.HasRightAsync(userid, recordurl5).Result;
            @ViewBag.Export = Export;

            return View();
        }

        /// <summary>
        /// 根据id查询安装单中车辆列表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("根据id查询异常车辆车牌号")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public IActionResult InstallAbnormal(string id)
        {
            @ViewBag.InstallID = id;
            return View();
        }

        [IgnoreRightFilter]
        public async Task<bool> Deletefileinput(string key)
        {
            return true;
        }


        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("安装跟进-添加页面")]
        public IActionResult Add()
        {
            return View(new InstallAddDto());
        }

        /// <summary>
        /// 查看-查看车辆图片
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("安装跟进-查看-查看车辆图片")]
        public IActionResult SelectCKSIMInfoImage(string Enclosure)
        {
            //图片路径
            ViewBag.Enclosure = Enclosure;
            return View(new CKSIMInfoAddDto());
        }

        /// <summary>
        /// 添加-添加车辆图片
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("安装跟进-添加页面-添加车辆图片")]
        public IActionResult AddCKSIMInfo(string Enclosure)
        {
            //图片路径
            ViewBag.Enclosure = Enclosure;
            return View(new CKSIMInfoAddDto());
        }

        /// <summary>
        /// 计算计划/实际安装数量合计
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("安装管理控制器--计算计划/实际安装数量合计")]
        public async Task<IActionResult> CalculateSumByFilters([FromBody] InstallFilters filters)
        {
            var result = await _InstallService.CalculateSumByFilters(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("安装单跟进-查看页面")]
        public async Task<IActionResult> Select(string id)
        {
            //获得当前登录用户id
            var userid = User.Identity.GetLoginUserId();
            var UserData = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
            //判断是否是协调
            if (UserData.PostName.IsNotBlank())
            {
                if ("协调".Contains(UserData.PostName))
                {
                    var EntityInstall = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
                    EntityInstall.YNConsult = "已阅";
                    var y = await _context.SaveChangesAsync() > 0;
                }
            }
            
            var dto = await _InstallService.FindAsync(id);

            return View(dto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("安装单跟进-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var userid = User.Identity.GetLoginUserId();
            var UserData = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);

            if (UserData.PostName.IsNotBlank())
            {
                if ("协调".Contains(UserData.PostName))
                {
                    var EntityInstall = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
                    EntityInstall.YNConsult = "已阅";
                    var y = await _context.SaveChangesAsync() > 0;
                }
            }

            var dto = await _InstallService.FindAsync(id);
            var model = _mapper.Map<InstallDto, InstallUpdateDto>(dto);

            return View(model);
        }

        /// <summary>
        /// 补全车辆信息页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("协调派单-补全车辆信息页面")]
        public async Task<IActionResult> CompletionCarInfo(string id)
        {
            var dto = await _cksiminfoService.FindAsync(id);
            var InstallDto = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.InstallID);
            var model = _mapper.Map<CKSIMInfoDto, CKSIMInfoUpdateDto>(dto);

            model.PlatformName = InstallDto.PlatformName;//平台名称
            model.YNTechnologyScene = InstallDto.YNTechnologyScene;//是否需要技术到现场

            return View(model);
        }

  
        //编辑页面-数据加设备
        [HttpPost]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("编辑页面-数据加载设备")]
        public async Task<IActionResult> GetSBInfo(string id)
        {

            //配件设备
            var data = _context.parts.Where(x => !x.IsDeleted && x.InstallID == id && x.PartsType == "设备").OrderBy(y => y.PartsNum).ToList();


            return Json(data);
        }

        //编辑页面-数据常规配件
        [HttpPost]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("编辑页面-数据加载常规配件")]
        public async Task<IActionResult> GetCGInfo(string id)
        {

            //配件设备
            var data = _context.parts.Where(x => !x.IsDeleted && x.InstallID == id && x.PartsType == "常规配件").OrderBy(y => y.PartsNum).ToList();

            return Json(data);
        }

        //编辑页面-数据摄像头配件
        [HttpPost]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("编辑页面-数据加载摄像头配件")]
        public async Task<IActionResult> GetSXTInfo(string id)
        {

            //配件设备
            var data = _context.parts.Where(x => !x.IsDeleted && x.InstallID == id && x.PartsType == "摄像头配件").OrderBy(y => y.PartsNum).ToList();


            return Json(data);
        }

        //编辑页面-数据存储配件
        [HttpPost]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("编辑页面-数据加载存储配件")]
        public async Task<IActionResult> GetCCInfo(string id)
        {

            //配件设备
            var data = _context.parts.Where(x => !x.IsDeleted && x.InstallID == id && x.PartsType == "存储配件").OrderBy(y => y.PartsNum).ToList();


            return Json(data);
        }

        //编辑页面-数据加载平台
        [HttpPost]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("编辑页面-数据加载平台")]
        public async Task<IActionResult> GetPT(string id)
        {

            //查询主表平台
            List<string> ddr = new List<string>();
            var data = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (data.PlatformName != null)
            {
                //分割
                string[] strArr_PT = data.PlatformName.Split(",");//
                foreach (var item in strArr_PT)
                {
                    ddr.Add(item);
                }
            }
            return Json(ddr);
        }


        /// <summary>
        /// 编辑操作
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("安装-编辑操作")]
        public async Task<IActionResult> Edit(InstallUpdateDto dto)
        {
            var userid = User.Identity.GetLoginUserId();
            var UserName = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
            dto.Updater = UserName.RealName;
            if (ModelState.IsValid)
            {
                var entity = await _distributionAreaService.FindByAreaAsync(dto.InstallArea);
                if (null != entity)
                {
                    dto.xJAreaName = entity.XJAreaName;
                }
                var result = await _InstallService.UpdateAsync(dto);

                return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 补全车辆信息页面-操作
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("协调派单-补全车辆信息页面-操作")]
        public async Task<IActionResult> CompletionCarInfo(CKSIMInfoUpdateDto dto)
        {
            dto.Updater = User.Identity.Name;
            dto.UpdateTime = DateTime.Now;

            int count = await _InstallService.CompletionCarInfo(dto).ConfigureAwait(false);
            return Json(count);
        }

        /// <summary>
        /// 详情审核页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("安装单跟进-详情审核页面")]
        public async Task<IActionResult> SelectProcess(string id)
        {
            var dto = await _InstallService.SelectProcessFindAsync(id);

            //var model = _mapper.Map<InstallDto, InstallUpdateDto>(dto);
            if (dto.YNTechnologyScene==true)
            {
                dto.YNTechnologyScenevalue = "是";
            }
            else
            {
                dto.YNTechnologyScenevalue = "否";
            }

            return View(dto);

        }
        /// <summary>
        /// 安装信息页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("派单结单-安装信息页面")]
        public async Task<IActionResult> EditSP(InstallCKSIMInfoDto dto)
        {
            var userid = User.Identity.GetLoginUserId();
            var UserName = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
            dto.Updater = UserName.RealName;
            if (ModelState.IsValid)
            {
                var result = await _InstallService.SelectProcessUpdateAsync(dto);

                return Json(result);
            }

            return View(dto);

        }

        /// <summary>
        /// 初始化安装异常状态
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> InitInstallAbnormal(string id)
        {
            var flag = await _InstallService.InitInstallAbnormal(id);
            
            return Json(flag);
        }

        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("安装单跟进-审核")]
        public async Task<IActionResult> Examine(InstallCKSIMInfoDto dto)
        {
            var username = User.Identity.GetLoginUserName();
            var flag = await _InstallService.ExamineAsync(dto,username).ConfigureAwait(false);
           
            return flag ? Json("yes") : Json("no");
        }

        /// <summary>
        /// 取消审核
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("安装单跟进-取消审核")]
        public async Task<IActionResult> QXExamine(string id)
        {
            var data = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            var username = User.Identity.GetLoginUserName();
            data.ShCoordinate = username;
            data.ShCompleteTime = DateTime.Now;
            data.XTYNExamine = "未审核";

            await _context.SaveChangesAsync();

            return Json(data);


        }



        /// <summary>
        /// 批量处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("巡检数据-批量处理异常车辆")]
        public async Task<IActionResult> DistributeLeaflets(string id)
        {
            //var dto = await _cksiminfoService.FindAsyncAll(id);
            //var model = _mapper.Map<CKSIMInfoDto, CKSIMInfoUpdateDto>(dto);


            var model = new CKSIMInfoUpdateDto();
            var userid = User.Identity.GetLoginUserId();
            ViewBag.UserID = userid;
            ViewBag.EditID = id;
            model.Id = id;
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
        public async Task<IActionResult> DistributeLeaflets(CKSIMInfoUpdateDto dto)
        {
            var username = User.Identity.GetLoginUserName();
            dto.PdCoordinate = username;

            //-------------根据技服id提前查询技服名称----------
            if (dto.TechnicalServiceID != null)
            {
                var JFName = "";
                //根据逗号判断是单个还是多个
                if (dto.TechnicalServiceID.IndexOf(',') != -1)
                {
                    //多个的时候先分割
                    List<String> strArr = dto.TechnicalServiceID.Split(',').ToList();
                    foreach (var Userid in strArr)
                    {
                        var JFNameData = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == Userid);
                        JFName += JFNameData.RealName + ",";
                    }
                }
                else
                {
                    //单个的时候直接查询
                    var JFNameData = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.TechnicalServiceID);
                    JFName += JFNameData.RealName + ",";

                }
                JFName = JFName.ToString().TrimEnd(',');
                dto.TechnicalService = JFName;
            }


            if (ModelState.IsValid)
            {
                var result = await _cksiminfoService.DistributeLeaflets(dto);
                if (result)
                    //return RedirectToAction("Index");
                    //return RedirectToAction("Index", "CloseWindows");
                    return Json(result);
            }
            return View(dto);
        }


        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(InstallFilters filters)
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
                if(XJAreaNameVar == "全部")
                {
                    filters.xJAreaName = null;
                }
                else
                {
                    filters.xJAreaName = XJAreaNameVar;
                }
            }



            var result = await _InstallService.SearchAsync(filters);
            return Json(result);
        }



        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("协调派单-处理页面")]
        public async Task<IActionResult> Process(string id)
        {
            var dto = await _InstallService.FindAsynctoUpdateDto(id);

            //var model = _mapper.Map<InstallDto, InstallUpdateDto>(dto);
            //ViewBag.EditID = model.Id;

            return View(dto);
        }

        
        /// <summary>
        /// 编辑操作
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("安装-编辑操作")]
        public async Task<IActionResult> Process(InstallUpdateDto dto)
        {
            var username = User.Identity.GetLoginUserName();
            //var userid = User.Identity.GetLoginUserId();
            if (ModelState.IsValid)
            {
                var result = await _InstallService.ProcessAsync(dto, username);

                return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }


        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_1(string id, InstallFilters filters)
        {
            var installdata = new PagedResult<InstallDto>();

            var testData = new InstallDto
            {
                Id = "00d5aa4ef36c4a06879851775cbe71d1",
                Bussiness = "佳创1234",
                CostomerName = "1223456",
                CostomerType = "123834576",
                InstallArea = "2222222",
                Ordertimestring = "22323232",


            };
            var testData1 = new InstallDto
            {
                Id = "00d5aa4ef36c4a06879851775cbe71d2",
                Bussiness = "佳创1234",
                CostomerName = "1223456",
                CostomerType = "123834576",
                InstallArea = "2222222",
                Ordertimestring = "22323232",

            };
            installdata.rows.Add(testData);
            installdata.rows.Add(testData1);
            installdata.records = 2;
            installdata.page = 1;
            installdata.pagesize = 10;
            return Json(installdata);

        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_process(CKSIMInfoFilters filters, string id)
        {
            var result = await _cksiminfoService.SearchAsync(filters, id);
            return Json(result);
        }

        //加载多个技服安装人
        [IgnoreRightFilter]
        public async Task<IActionResult> GetJFUser()
        {
            List<AppSelectDto> List = new List<AppSelectDto>();
            var query = _context.Users.Where(item => !item.IsDeleted && (item.PostName == "技服组长" || item.PostName == "技服专员"));
            foreach (var item in query)
            {
                AppSelectDto dto = new AppSelectDto()
                {
                    id = item.Id,
                    Value = item.RealName
                };
                List.Add(dto);
            }
            return Json(List);
        }


        //-------------------------------------------操作----------------------------------------------------------
        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("维护跟进-添加操作")]
        public async Task<IActionResult> Add(InstallAddDto dto, string postData)
        {
            if (dto.CarType == "行业车")
            {
                dto.Costomerunit = dto.CostomerunitEx;
            }else
            {
                dto.Costomerunit = dto.CostomerunitExt;
            }
            List<CKSIMInfoAddDto> motorCadeInfos = JsonHelper.DeserializeJsonToList<CKSIMInfoAddDto>(postData);
            //var userid = User.Identity.GetLoginUserId();
            var username = User.Identity.GetLoginUserName();
            //dto.Costomerunit = dto.CostomerunitExt;
            dto.OaOperator = username;
            dto.Creator = username;//数据创建人
            if (ModelState.IsValid)
            {
                var result = await _InstallService.AddAsync(dto);

                //向仓库sim卡表添加车
                if (postData != "[]")
                {
                    foreach (var item in motorCadeInfos)
                    {
                        //组装前端列表数据
                        CKSIMInfoAddDto CKDto = new CKSIMInfoAddDto()
                        {
                            UsedCar = item.UsedCar,//旧车牌
                            CarNum = item.CarNum,
                            OwnerPhone = item.OwnerPhone,//车主实名认证电话
                            FrameNumber = item.FrameNumber,
                            EquipmentID = item.EquipmentID,
                            CarInfoISComplete = item.CarInfoISComplete,//车辆资料是否齐全
                            ZLSFBQ = item.ZLSFBQ,//货运资料是否备齐
                            Enclosure = item.Enclosure,//附件
                            InstallID = result,//主表id
                        };
                        var entity = _mapper.Map<CKSIMInfoAddDto, CKSIMInfoEntity>(CKDto);
                        entity.Init();
                        //自动填充的数据
                        entity.CreateDateTime = DateTime.Now;
                        entity.Creator = username;
                        entity.JFSFWCAZ = "未完成";
                        entity.JSYNComplete = "未结单";//是否结单
                        //于2022/5/23号注释
                        /*if (dto.OnThePlatform=="是"&& dto.YNTechnologyScene == false &&item.CarInfoISComplete== true)
                        {
                            entity.XTYNExamine = "已审核";//已审核
                        }
                        else
                        {
                            entity.XTYNExamine = "未审核";//未审核
                        }*/
                        entity.XTYNExamine = "未审核";//现在所有的车辆信息必须经过协调审核
                        entity.YNPlatform = "否";//是否上平台
                        entity.installLevel = "立即";//安装等级
                        entity.installTime = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd HH:mm:ss"));//安装时间为当天

                        _context.CKSIMInfo.Add(entity);
                    }
                    var x = await _context.SaveChangesAsync();
                }

                if (result.IsNotBlank())

                    return Json(result);

            }
            return View(dto);
        }

        /// <summary>
        /// 解锁编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("安装-解锁编辑")]
        public async Task<IActionResult> SetUpYNUnlocking(string id)
        {
            var userid = User.Identity.GetLoginUserId();
            var UserName = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);

            var EntityInstall = _context.Install.FirstOrDefault(u => u.Id == id);

            //操作人操作时间
            EntityInstall.Updater = UserName.RealName;
            EntityInstall.UpdateTime = DateTime.Now;

            //解锁后查阅状态为“未阅”
            EntityInstall.YNConsult = "未阅";
            EntityInstall.YNUnlocking = "是";

            var d = await _context.SaveChangesAsync() > 0;

            return Json(d);
        }



        /// <summary>
        /// 测试页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("测试页面")]
        public IActionResult Test()
        {

            return View();
        }
        /// <summary>
        /// 测试方法
        /// </summary>
        /// <param name="filters">测试方法</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> TestGetListWithPager(int? page, int limit)
        {

            List<Hashtable> ht2 = new List<Hashtable>();
            if (!page.HasValue)
                page = 1;
            PageViewEntity pInfo;

            var result = _context.Install.Where(x => !x.IsDeleted).ToList();
            

            for (int i = 0; i < result.Count; i++)
            {
                Hashtable ht = new Hashtable();
                ht.Add("Art_ID", result[i].Id);

                ht2.Add(ht);
            }

            Hashtable h3 = new Hashtable();
            h3.Add("code", "0");
           
            h3.Add("data", ht2);
           
                
                
           

            return Json(h3);
        }

        /// <summary>
        /// 查找派单页面下的车辆信息
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> Findcar(string id)
        {
            var result = await _InstallService.FindcarAsync(id);

            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ExportExcel(InstallFilters filter)
        {
            var data = await _InstallService.ExportExcel(filter);

            return Json(data);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("安装控制器-删除")]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _InstallService.DeleteAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        [HttpPost]
        [IgnoreRightFilter]
        [Description("协调审核-校验基础信息")]
        public async Task<IActionResult> IsRepeatBasicInformation(string carNum , string equipmentID)
        {
            var flag = await _InstallService.checkBasicInformation(carNum,equipmentID);
            return flag ? Json("yes") : Json("no");
        }

        [IgnoreRightFilter]
        [Description("安装管理-协调审核-管理授权")]
        public IActionResult Empower()
        {
            return View(new LoginDto());
        }

        [IgnoreRightFilter]
        [HttpPost]
        public async Task<IActionResult> EmpowerLogin(LoginDto model)
        {
            var userEntity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.LoginName.Equals(model.LoginName));
            if (userEntity.IsAuthorizer)
            {
                var loginDto = await _userService.LoginAsync(model);
                return Json(loginDto);
            }
            else
            {
                return Json("no");
            }
            
        }

        /// <summary>
        /// 客户单位查重
        /// </summary>
        /// <param name="CustomerUnit">公司名称</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> CustomerUnitVerifies(string Costomerunit)
        {
            var isExists = await _InstallService.CustomerUnitVerify(Costomerunit).ConfigureAwait(false);
            return isExists ? Json("该客户全称已存在") : Json(data: true);
        }

    }
}