using AutoMapper;
using HanSa.Core.Infrastructure.Utilities;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Install;
using JC.Core.Data.Entity.XJData;
using JC.Core.Data.Entity.AbnormalDaily;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Interfaces.Install;
using JC.Core.Interfaces.Notifications;
using JC.Core.Interfaces.Sys;
using JC.Core.Interfaces.DailySummary;
using JC.Core.Interfaces.AbnormalDaily;
using JC.Core.Models;
using JC.Core.Models.CKSIMInfo;
using JC.Core.Models.Filters;
using JC.Core.Models.Install;
using JC.Core.Models.parts;
using JC.Core.Models.XJData;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using log4net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api
{
    [IgnoreRightFilter]
    public class APPInstallController : Controller
    {
        private readonly IAppInstallService _appInstallService;
        private readonly IInstallService _InstallService;
        private readonly IXJUserService _XJUserService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly ISysService _sysService;
        private readonly ICKSIMInfoService _cksiminfoService;
        private readonly ITypeService _TypeService;
        private readonly ITypeGroupService _TypeGroupService;
        private readonly IUserService _userService;
        private readonly IDingTalkService _dingTalkService;
        private readonly INotificationConfigService _notificationConfigService;
        private readonly IDailySummaryService _dailySummaryService;
        private readonly IAbnormalPoolService _abnormalPoolService;
        private readonly DingTalkSetting _dingTalkSetting;

        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public APPInstallController(
            IDingTalkService dingTalkService, 
            IAppInstallService appInstallService, 
            IInstallService InstallService, 
            IXJUserService XJUserService, 
            IMapper mapper, 
            MySQLContext context, 
            ISysService sysService, 
            ICKSIMInfoService cksiminfoSvc, 
            ITypeService _TypeSvc, 
            ITypeGroupService _TypeGroupSvc, 
            IUserService userService,
            INotificationConfigService notificationConfigService,
            IDailySummaryService dailySummaryService,
            IAbnormalPoolService abnormalPoolService,
            IOptionsSnapshot<DingTalkSetting> opt)
        {
            _dingTalkService = dingTalkService;
            _appInstallService = appInstallService;
            _InstallService = InstallService;
            _XJUserService = XJUserService;
            _mapper = mapper;
            _context = context;
            _sysService = sysService;
            _cksiminfoService = cksiminfoSvc;
            _TypeService = _TypeSvc;
            _TypeGroupService = _TypeGroupSvc;
            _userService = userService;
            _notificationConfigService = notificationConfigService;
            _dailySummaryService = dailySummaryService;
            _abnormalPoolService = abnormalPoolService;
            _dingTalkSetting = opt.Value;

        }

        #region---F7移动端：【当天安装任务】模块---

        ///<samary>
        ///获取区域内安装任务
        ///</samary>
        ///<returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取区域内安装任务")]
        public async Task<IActionResult> GetInstallAreaSum (string Time_, string UserID)
        {
            List<TaskAllocationDto> list = new List<TaskAllocationDto>();
            List<CKSIMInfoDto> CKSIM = new List<CKSIMInfoDto>();
            //维护单技服负责人
            var UserData = await _context.Users.Where(y => !y.IsDeleted && y.Id == UserID).FirstOrDefaultAsync().ConfigureAwait(false); //当前登录人真实姓名
            var realName = UserData.RealName; //当前登录人真实姓名

            //进行判断(超级管理员可以看到所有信息，其他用户只可看到与自己关联的安装单车辆)
            if (realName == "超级管理员")
            {
                var CKSimData = await (from i in _context.Install
                                       join c in _context.CKSIMInfo on i.Id equals c.InstallID
                                       where !i.IsDeleted && !c.IsDeleted && c.installTime == Convert.ToDateTime(Time_) && c.JSYNComplete == "未结单" && (c.installLevel == "立即" || c.installLevel == "常规")
                                       select c).ToListAsync();

                var groupbyArea = CKSimData.GroupBy(x => x.installLevelRegion);
                foreach (var item in groupbyArea)
                {
                    CKSIMInfoDto ckDto = new CKSIMInfoDto()
                    {
                        installLevelRegion = item.FirstOrDefault().installLevelRegion,
                    };
                    CKSIM.Add(ckDto);
                }
                
                foreach (var item_ in CKSIM)
                {
                    if (item_.installLevelRegion.IsNotBlank())
                    {
                        var Counts = CKSimData.Where(x => x.installLevelRegion == item_.installLevelRegion).Count();
                        TaskAllocationDto List_ = new TaskAllocationDto()
                        {
                            key = item_.installLevelRegion.ToString(),
                            count = Counts.ToString()
                        };
                        list.Add(List_);
                    }
                }
                
            }
            else
            {
                var CKSimData = await (from i in _context.Install
                                join c in _context.CKSIMInfo on i.Id equals c.InstallID
                                where !i.IsDeleted && !c.IsDeleted && c.installTime == Convert.ToDateTime(Time_) && c.JSYNComplete == "未结单" && (c.installLevel == "立即" || c.installLevel == "常规") && (c.XMPerson == realName || c.TechnicalService.Contains(realName))
                                select c).ToListAsync();

                var groupbyArea = CKSimData.GroupBy(x => x.installLevelRegion);
                foreach (var item in groupbyArea)
                {
                    CKSIMInfoDto ckDto = new CKSIMInfoDto()
                    {
                        installLevelRegion = item.FirstOrDefault().installLevelRegion,
                    };
                    CKSIM.Add(ckDto);
                }

                foreach (var item_ in CKSIM)
                {
                    if (item_.installLevelRegion.IsNotBlank())
                    {
                        var Counts = CKSimData.Where(x => x.installLevelRegion == item_.installLevelRegion).Count();
                        TaskAllocationDto List_ = new TaskAllocationDto()
                        {
                            key = item_.installLevelRegion.ToString(),
                            count = Counts.ToString()
                        };
                        list.Add(List_);
                    }
                }
            }
            return Json(list);
        }

        /// <summary>
        /// 安装任务-获得当天安装任务数量
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得维护任务数量")]
        public async Task<IActionResult> GetInstallGroupByList(string Time_, string UserID)
        {
            var Immediately = 0;//立即
            var SameDay = 0;//常规
            var unFinishedInstall = 0;//历史未安装

            //维护单技服负责人
            var UserData = await _context.Users.Where(y => !y.IsDeleted && y.Id == UserID).FirstOrDefaultAsync().ConfigureAwait(false); //当前登录人真实姓名
            var realName = UserData.RealName; //当前登录人真实姓名

            //查出安装主表ID
            //var InstallDataIdArray = await _context.Install.Where(m => !m.IsDeleted).Select(m => m.Id).ToArrayAsync().ConfigureAwait(false);
            //if (null != InstallDataIdArray && !InstallDataIdArray.Any(x => string.IsNullOrEmpty(x)))
            //{

            //}

            //进行判断(超级管理员可以看到所有信息，其他用户只可看到与自己关联的安装单车辆)
            if (realName == "超级管理员")
            {
                //var CKSimData = await _context.CKSIMInfo.Where(x => !x.IsDeleted && InstallDataIdArray.Contains(x.InstallID) && x.installTime == Convert.ToDateTime(Time_) && x.JSYNComplete == "未结单" && (x.installLevel == "立即" || x.installLevel == "常规")).ToListAsync().ConfigureAwait(false);

                var CKSimData = await (from i in _context.Install
                                       join c in _context.CKSIMInfo on i.Id equals c.InstallID
                                       where !i.IsDeleted && !c.IsDeleted && c.installTime == Convert.ToDateTime(Time_) && c.JSYNComplete == "未结单" && (c.installLevel == "立即" || c.installLevel == "常规")
                                       select new
                                       {
                                           c.installLevel
                                       }).ToListAsync().ConfigureAwait(false);
                unFinishedInstall = (from i in _context.Install
                                     join c in _context.CKSIMInfo on i.Id equals c.InstallID
                                     where !i.IsDeleted && !c.IsDeleted && c.JFSFWCAZ == "未完成"
                                     select new
                                     {
                                         c.JFSFWCAZ
                                     }).Count();

                Immediately = CKSimData.Where(a => a.installLevel == "立即").Count();
                SameDay = CKSimData.Where(a => a.installLevel == "常规").Count();
            }
            else
            {
                //var CKSimData = await _context.CKSIMInfo.Where(x => !x.IsDeleted && InstallDataIdArray.Contains(x.InstallID) && x.installTime == Convert.ToDateTime(Time_) && x.JSYNComplete == "未结单" && (x.installLevel == "立即" || x.installLevel == "常规") && (x.XMPerson == realName || x.TechnicalService.Contains(realName))).ToListAsync().ConfigureAwait(false);

                var CKSimData = await (from i in _context.Install
                                       join c in _context.CKSIMInfo on i.Id equals c.InstallID
                                       where !i.IsDeleted && !c.IsDeleted && c.installTime == Convert.ToDateTime(Time_) && c.JSYNComplete == "未结单" && (c.installLevel == "立即" || c.installLevel == "常规") && (c.XMPerson == realName || c.TechnicalService.Contains(realName))
                                       select new
                                       {
                                           c.installLevel
                                       }).ToListAsync().ConfigureAwait(false);

                unFinishedInstall = (from i in _context.Install
                                     join c in _context.CKSIMInfo on i.Id equals c.InstallID
                                     where !i.IsDeleted && !c.IsDeleted && c.JFSFWCAZ == "未完成" && (c.XMPerson == realName || c.TechnicalService.Contains(realName))
                                     select new
                                     {
                                         c.JFSFWCAZ
                                     }).Count();

                Immediately = CKSimData.Where(a => a.installLevel == "立即").Count();
                SameDay = CKSimData.Where(a => a.installLevel == "常规").Count();
            }
            var AZRWCount = Immediately + "," + SameDay + "," + unFinishedInstall;

            return Json(AZRWCount);
        }


        /// <summary>
        /// 安装任务-根据客户安装单分组列表
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得客户分组维护单列表")]
        public async Task<IActionResult> GetInstallList(string Installlevel, string Sameday, string UserID)
        {
            //将时间戳转换为日期
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(Sameday + "0000000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime Time_ = dtStart.Add(toNow);

            //当前用户
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);

            List<AppInstallListDto> CostName = new List<AppInstallListDto>();

            if (UserData.FirstOrDefault().RealName == "超级管理员")
            {
                //先将仓库表进行主表ID分组，查出有多少个主表ID
                List<CKSIMInfoEntity> CKSIMInfoGroupBy = null;
                if (Installlevel == "历史未安装")
                {
                    CKSIMInfoGroupBy = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.JFSFWCAZ == "未完成").ToList();
                }
                else if (Installlevel == "安装异常")
                {
                    CKSIMInfoGroupBy = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.JFSFWCAZ == "异常").ToList();
                }
                else
                {
                    CKSIMInfoGroupBy = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.installTime == Convert.ToDateTime(Time_) && y.installLevel == Installlevel && y.JSYNComplete == "未结单").ToList();
                }

                var areaList = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.installTime == Convert.ToDateTime(Time_) && y.installLevelRegion == Installlevel && y.JSYNComplete == "未结单").ToList();
                if(areaList.Count() > 0)
                {
                    CKSIMInfoGroupBy = areaList.ToList();
                }

                var GroupData = CKSIMInfoGroupBy.GroupBy(x => x.InstallID);
                //循环查找主表ID
                foreach (var item in GroupData)
                {
                    //通过子表查询安装主表
                    var InstallList = _context.Install.Where(y => !y.IsDeleted && y.Id == item.FirstOrDefault().InstallID).ToList();
                    //循环安装主表
                    foreach (var item_ in InstallList)
                    {
                        List<CKSIMInfoEntity> CKSimCount = null;
                        if (Installlevel == "历史未安装")
                        {
                            CKSimCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.JFSFWCAZ == "未完成" && x.InstallID == item_.Id).ToList();
                        }else if (Installlevel == "安装异常")
                        {
                            CKSimCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.JFSFWCAZ == "异常" && x.InstallID == item_.Id).ToList();
                        }
                        else
                        {
                            //拼接安装主表的客户名称与所带的仓库车辆数(这里以客户区分，可能同一个客户名称，但是下两个单，所带的sim卡车辆数不同)
                            CKSimCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.installTime == Convert.ToDateTime(Time_) && x.installLevel == Installlevel && x.InstallID == item_.Id && x.JSYNComplete == "未结单").ToList();
                        }

                        var areaList2 = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.installTime == Convert.ToDateTime(Time_) && y.installLevelRegion == Installlevel && y.InstallID == item_.Id && y.JSYNComplete == "未结单").ToList();
                        if (areaList2.Count() > 0)
                        {
                            CKSimCount = areaList2.ToList();
                        }

                        //创建主表DTO
                        AppInstallListDto InstallDto = new AppInstallListDto();
                        //创建子表DTO
                        List<AppCKSIMInfoDto> CKSIMInfoList = new List<AppCKSIMInfoDto>();
                        //创建主表配件DTO
                        List<AppPartstDto> PartstList = new List<AppPartstDto>();

                        //---------组装主子表进行集合显示----------
                        InstallDto.Id = item_.Id;//主表id
                        InstallDto.CostomerNameAndCount = item_.Costomerunit + "(" + CKSimCount.Count() + ")";//单位+车数量
                        InstallDto.StartInstallationTime = Convert.ToDateTime(item_.StartInstallationTime).ToString("yyyy-MM-dd");
                        InstallDto.CostomerName = item_.CostomerName;//客户名称
                        InstallDto.ContactsPhone = item_.ContactTel;//联系人电话
                        InstallDto.Bussiness = item_.Bussiness;//业务负责人
                        InstallDto.VehicleOwnerTel = item_.VehicleOwnerTel;//安装电话
                        InstallDto.ContactTel = item_.ContactTel;//负责人电话
                        InstallDto.InstallAdress = item_.InstallAddress;//安装地址
                        InstallDto.CustomerPayment = item_.CustomerPayment;//客户付款情况
                        InstallDto.CollectingAmount = item_.CollectingAmount;//代收金额
                        InstallDto.IsTakeProve = item_.IsTakeProve ? "是" : "否";//是否带证明
                        InstallDto.IsTakeContract = item_.IsTakeContract ? "是" : "否";//是否带合同
                        InstallDto.IsNeedTurnTheNet = item_.IsNeedTurnTheNet ? "是" : "否";//是否需要转网
                        InstallDto.IsCollectFreightInfo = item_.IsCollectFreightInfo ? "是" : "否";//是否搜集货运资料
                        InstallDto.InstallationMode = item_.InstallationMode;//安装模式
                        InstallDto.InstallationStandard = item_.InstallationStandard;
                        InstallDto.DispatchInstructions = item_.DispatchInstructions;
                        foreach (var item_CKSim in CKSimCount.OrderBy(x => x.installTime))
                        {
                            var bs = "";//用来辨识车辆的安装情况
                            if (item_CKSim.JFSFWCAZ == "已完成" && item_CKSim.JSYNComplete == "未结单")
                            {
                                bs = "(安装未结单)";
                            }
                            else if (item_CKSim.JFSFWCAZ == "已完成" && item_CKSim.JSYNComplete == "已结单")
                            {
                                //bs = "(安装已结单)";
                            }


                            //往子集中add车辆
                            AppCKSIMInfoDto CKDto = new AppCKSIMInfoDto();
                            CKDto.Id = item_CKSim.Id;
                            CKDto.installTimestring = Convert.ToDateTime(item_CKSim.installTime).ToString("yyyy-MM-dd");//安装时间
                            CKDto.CarNum = item_CKSim.CarNum + bs;
                            CKDto.InstallAddress = item_CKSim.InstallAddress;
                            CKSIMInfoList.Add(CKDto);

                            InstallDto.AppCKSIMInfoList = CKSIMInfoList;
                        }

                        //add主表配件
                        var partsList = _context.parts.Where(x => !x.IsDeleted && x.InstallID == item_.Id).ToList().GroupBy(x => x.PartsName);

                        foreach (var item_Parts in partsList.OrderBy(z => z.FirstOrDefault().PartsNum))
                        {
                            AppPartstDto PartsDto = new AppPartstDto();
                            PartsDto.id = item_Parts.FirstOrDefault().Id;
                            PartsDto.PartsName = item_Parts.FirstOrDefault().PartsName;
                            PartsDto.PartsNum = item_Parts.FirstOrDefault().PartsNum;
                            PartstList.Add(PartsDto);

                            InstallDto.AppPartstList = PartstList;
                        }


                        //add主子表形式结构集合
                        CostName.Add(InstallDto);
                    }

                }

            }
            else
            {
                //【当前用户不为管理员时，只查询与自己关联的单子】
                //先将仓库表进行主表ID分组，查出有多少个主表ID
                //先将仓库表进行主表ID分组，查出有多少个主表ID
                List<CKSIMInfoEntity> CKSIMInfoGroupBy = null;
                if (Installlevel == "历史未安装")
                {
                    CKSIMInfoGroupBy = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.JFSFWCAZ == "未完成" && (y.XMPerson == UserData.FirstOrDefault().RealName || y.TechnicalService.Contains(UserData.FirstOrDefault().RealName))).ToList();
                }
                else if (Installlevel == "安装异常")
                {
                    CKSIMInfoGroupBy = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.JFSFWCAZ == "异常" && (y.XMPerson == UserData.FirstOrDefault().RealName || y.TechnicalService.Contains(UserData.FirstOrDefault().RealName))).ToList();
                }
                else
                {
                    CKSIMInfoGroupBy = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.installTime == Convert.ToDateTime(Time_) && y.installLevel == Installlevel && (y.XMPerson == UserData.FirstOrDefault().RealName || y.TechnicalService.Contains(UserData.FirstOrDefault().RealName)) && y.JSYNComplete == "未结单").ToList();
                }

                var areaList = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.installTime == Convert.ToDateTime(Time_) && y.installLevelRegion == Installlevel && (y.XMPerson == UserData.FirstOrDefault().RealName || y.TechnicalService.Contains(UserData.FirstOrDefault().RealName)) && y.JSYNComplete == "未结单").ToList();
                if (areaList.Count() > 0)
                {
                    CKSIMInfoGroupBy = areaList.ToList();
                }

                var GroupData = CKSIMInfoGroupBy.GroupBy(x => x.InstallID);
                //循环查找主表ID
                foreach (var item in GroupData)
                {
                    //通过子表查询安装主表
                    var InstallList = _context.Install.Where(y => !y.IsDeleted && y.Id == item.FirstOrDefault().InstallID).ToList();
                    //循环安装主表
                    foreach (var item_ in InstallList)
                    {
                        List<CKSIMInfoEntity> CKSimCount = null;
                        if (Installlevel == "历史未安装")
                        {
                            CKSimCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.JFSFWCAZ == "未完成" && x.InstallID == item_.Id && (x.XMPerson == UserData.FirstOrDefault().RealName || x.TechnicalService.Contains(UserData.FirstOrDefault().RealName))).ToList();
                        }
                        else if (Installlevel == "安装异常")
                        {
                            CKSimCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.JFSFWCAZ == "异常" && x.InstallID == item_.Id && (x.XMPerson == UserData.FirstOrDefault().RealName || x.TechnicalService.Contains(UserData.FirstOrDefault().RealName))).ToList();
                        }
                        else
                        {
                            //拼接安装主表的客户名称与所带的仓库车辆数(这里以客户区分，可能同一个客户名称，但是下两个单，所带的sim卡车辆数不同)
                            CKSimCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.installTime == Convert.ToDateTime(Time_) && x.installLevel == Installlevel && x.InstallID == item_.Id && (x.XMPerson == UserData.FirstOrDefault().RealName || x.TechnicalService.Contains(UserData.FirstOrDefault().RealName)) && x.JSYNComplete == "未结单").ToList();
                        }

                        var areaList2 = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.installTime == Convert.ToDateTime(Time_) && y.installLevelRegion == Installlevel && y.InstallID == item_.Id && (y.XMPerson == UserData.FirstOrDefault().RealName || y.TechnicalService.Contains(UserData.FirstOrDefault().RealName)) && y.JSYNComplete == "未结单").ToList();
                        if (areaList2.Count() > 0)
                        {
                            CKSimCount = areaList2.ToList();
                        }

                        //创建主表DTO
                        AppInstallListDto InstallDto = new AppInstallListDto();
                        //创建子表DTO
                        List<AppCKSIMInfoDto> CKSIMInfoList = new List<AppCKSIMInfoDto>();
                        //创建主表配件DTO
                        List<AppPartstDto> PartstList = new List<AppPartstDto>();

                        //---------组装主子表进行集合显示----------
                        InstallDto.Id = item_.Id;//主表id
                        InstallDto.CostomerNameAndCount = item_.Costomerunit + "(" + CKSimCount.Count() + ")";//单位+车数量
                        InstallDto.StartInstallationTime = Convert.ToDateTime(item_.StartInstallationTime).ToString("yyyy-MM-dd");
                        InstallDto.CostomerName = item_.CostomerName;//客户名称
                        InstallDto.ContactsPhone = item_.ContactTel;//联系人电话
                        InstallDto.VehicleOwnerTel = item_.VehicleOwnerTel;//安装电话
                        InstallDto.ContactTel = item_.ContactTel;//负责人电话
                        InstallDto.Bussiness = item_.Bussiness;//业务负责人
                        InstallDto.InstallAdress = item_.InstallAddress;//安装地址
                        InstallDto.CustomerPayment = item_.CustomerPayment;//客户付款情况
                        InstallDto.CollectingAmount = item_.CollectingAmount;//代收金额
                        InstallDto.IsTakeProve = item_.IsTakeProve ? "是" : "否";//是否带证明
                        InstallDto.IsTakeContract = item_.IsTakeContract ? "是" : "否";//是否带合同
                        InstallDto.IsNeedTurnTheNet = item_.IsNeedTurnTheNet ? "是" : "否";//是否需要转网
                        InstallDto.IsCollectFreightInfo = item_.IsCollectFreightInfo ? "是" : "否";//是否搜集货运资料
                        InstallDto.InstallationMode = item_.InstallationMode;//安装模式
                        InstallDto.InstallationStandard = item_.InstallationStandard;
                        InstallDto.DispatchInstructions = item_.DispatchInstructions;

                        foreach (var item_CKSim in CKSimCount.OrderBy(x => x.installTime))
                        {
                            var bs = "";//用来辨识车辆的安装情况
                            if (item_CKSim.JFSFWCAZ == "已完成" && item_CKSim.JSYNComplete == "未结单")
                            {
                                bs = "(安装未结单)";
                            }
                            else if (item_CKSim.JFSFWCAZ == "已完成" && item_CKSim.JSYNComplete == "已结单")
                            {
                                //bs = "(安装已结单)";
                            }


                            //往子集中add车辆
                            AppCKSIMInfoDto CKDto = new AppCKSIMInfoDto();
                            CKDto.Id = item_CKSim.Id;
                            CKDto.installTimestring = Convert.ToDateTime(item_CKSim.installTime).ToString("yyyy-MM-dd");//安装时间
                            CKDto.CarNum = item_CKSim.CarNum + bs;
                            CKDto.InstallAddress = item_CKSim.InstallAddress;
                            CKSIMInfoList.Add(CKDto);

                            InstallDto.AppCKSIMInfoList = CKSIMInfoList;
                        }

                        //add主表配件
                        var partsList = _context.parts.Where(x => !x.IsDeleted && x.InstallID == item_.Id).OrderBy(x=>x.PartsName).ToList();
                        foreach (var item_Parts in partsList)
                        {
                            AppPartstDto PartsDto = new AppPartstDto();
                            PartsDto.id = item_Parts.Id;
                            PartsDto.PartsName = item_Parts.PartsName;
                            PartsDto.PartsNum = item_Parts.PartsNum;
                            PartstList.Add(PartsDto);

                            InstallDto.AppPartstList = PartstList;
                        }


                        //add主子表形式结构集合
                        CostName.Add(InstallDto);
                    }

                }


            }

            var orderByStartInstallTime = CostName.OrderByDescending(x => x.StartInstallationTime);

            return Json(orderByStartInstallTime);
        }

        /// <summary>
        /// 安装详情页面-根据id仓库Sim车辆信息
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据id仓库Sim车辆信息")]
        public async Task<IActionResult> GetID_CKSIMInfo(string userid, string id)
        {
            var User = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);

            //根据id查询仓库Sim表
            var dto = await _cksiminfoService.FindAsync(id);

            //现场要求、注意事项读取任务单主表数据
            var InstallDto = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.InstallID);

            dto.InstallID = InstallDto.Id;//新装主表id
            dto.SiteRequirements = InstallDto.SiteRequirements;//现场要求
            dto.MattersNeedingAttention = InstallDto.Attention;//注意事项
            dto.CustomerPayment = InstallDto.CustomerPayment;//客户付款情况

            dto.CarFleet = InstallDto.SubjectionMotorcade;//车队

            dto.InstallationMode = InstallDto.InstallationMode;

            //判断当前登录人是否与项目负责人相等
            if (User.RealName == dto.XMPerson || User.LoginName == "admin")
            {
                dto.XMPersonBiaoshi = true;
            }
            else
            {
                dto.XMPersonBiaoshi = false;
            }

            return Json(dto);
        }

        /// <summary>
        /// 安装详情页面-保存
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-F7移动端-安装详情保存")]
        public async Task<IActionResult> UpdataCKSimInfo(CKSIMInfoUpdateDto dto)
        {
            //当前登录人ID
            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.userId);
            #region 更新仓库车辆Sim卡表
            //根据id查询维护单
            var Entity_CKSIMInfo = await _context.CKSIMInfo.FirstOrDefaultAsync(m => m.Id == dto.Id);

            Entity_CKSIMInfo.Updater = entity_User.RealName;//操作人
            Entity_CKSIMInfo.UpdateTime = DateTime.Now;//更新时间

            Entity_CKSIMInfo.UsedCar = dto.UsedCar;//旧车牌
            Entity_CKSIMInfo.CarNum = dto.CarNum;
            Entity_CKSIMInfo.SimNumber = dto.SimNumber;
            Entity_CKSIMInfo.EquipmentID = dto.EquipmentID;//设备ID
            Entity_CKSIMInfo.FrameNumber = dto.FrameNumber;
            Entity_CKSIMInfo.CKSimEquipment = dto.CKSimEquipment;//设备名称
            Entity_CKSIMInfo.CKSimEquipmentNumber = dto.CKSimEquipmentNumber;//设备数量
            Entity_CKSIMInfo.EquipmentModel = dto.EquipmentModel;
            Entity_CKSIMInfo.GpsDeviceMode = dto.GpsDeviceMode;//卫星定位装置模式
            Entity_CKSIMInfo.installLevelRegion = dto.installLevelRegion;//安装区域
            Entity_CKSIMInfo.InstallAddress = dto.InstallAddress;//安装地址
            Entity_CKSIMInfo.VehicleUserPhone = dto.VehicleUserPhone;//安装联系电话

            //常规配件
            Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
            Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
            //摄像头配件
            Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
            Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
            //存储配件
            Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
            Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;

            Entity_CKSIMInfo.CarFleet = dto.CarFleet;
            Entity_CKSIMInfo.Contacts = dto.Contacts;
            Entity_CKSIMInfo.ContactsTelephone = dto.ContactsTelephone;
            Entity_CKSIMInfo.SiteRequirements = dto.SiteRequirements;
            Entity_CKSIMInfo.MattersNeedingAttention = dto.MattersNeedingAttention;
            Entity_CKSIMInfo.MaintenanceExperience = dto.MaintenanceExperience;
            Entity_CKSIMInfo.CommunicationExperience = dto.CommunicationExperience;
            Entity_CKSIMInfo.JFRemarks = dto.JFRemarks;//技服备注
            Entity_CKSIMInfo.InstallersPeople = dto.InstallersPeople;

            Entity_CKSIMInfo.CollectionOrNot = dto.CollectionOrNot;//是否收款
            if (Entity_CKSIMInfo.CollectionOrNot == "是")
            {
                Entity_CKSIMInfo.AmountCollected = dto.AmountCollected;//金额
                Entity_CKSIMInfo.UncollectedReason = null;//未收款原因
            }
            else
            {
                Entity_CKSIMInfo.AmountCollected = null;//金额
                Entity_CKSIMInfo.UncollectedReason = dto.UncollectedReason;//未收款原因
            }

            //油针长宽高
            Entity_CKSIMInfo.OilNeedle = dto.OilNeedle_C + "|" + dto.OilNeedle_K + "|" + dto.OilNeedle_G;

            //Entity_CKSIMInfo.JFSFWCAZ = "已完成";//技服是否完成（保存给予“已完成”）
            Entity_CKSIMInfo.JFSFWCAZ = dto.JFSFWCAZ;

            //异常登记在不为空的情况下每次累加,手机端编辑时不显示
            //Entity_CKSIMInfo.AbnormalRegister = dto.AbnormalRegister;//异常备注（只是展示给协调看，并无业务操作）
            if ((Entity_CKSIMInfo.AbnormalRegister == "" && Entity_CKSIMInfo.AbnormalRegister != null) && dto.AbnormalRegister != null)
            {
                //第一次异常备注为空时不累加
                Entity_CKSIMInfo.AbnormalRegister = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.AbnormalRegister + "  |  " + entity_User.RealName + "\r\n";
            }
            else if (Entity_CKSIMInfo.AbnormalRegister != "" && Entity_CKSIMInfo.AbnormalRegister != null)
            {
                //后面追加累加异常备注
                Entity_CKSIMInfo.AbnormalRegister = Entity_CKSIMInfo.AbnormalRegister + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.AbnormalRegister + "  |  " + entity_User.RealName + "\r\n";
            }

            //【安装人】
            Entity_CKSIMInfo.InstallersPeople = dto.InstallersPeople;

            #endregion


            #region 计算安装数量是否异常
            var InstallSBNumber = 0;//主表设备数量
            //判断数量是否为异常
            var InstallData = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.InstallID);//查出主表计划数量
            if (InstallData.EquipmentNumber != null)
            {
                //算出设备数量
                if (InstallData.EquipmentNumber.IndexOf(',') != -1)
                {//多个
                    string[] strArr_SBNum = InstallData.EquipmentNumber.Split(",");//配件数量
                    foreach (var item in strArr_SBNum)
                    {
                        InstallSBNumber += Convert.ToInt32(item);
                    }
                }
                else
                {
                    //单个
                    InstallSBNumber = Convert.ToInt32(InstallData.EquipmentNumber);
                }
            }
            var CKSimCarCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == InstallData.Id).Count();
            if (CKSimCarCount > InstallSBNumber)
            {
                InstallData.NumberYNAbnormal = "数量异常";
            }
            else
            {
                InstallData.NumberYNAbnormal = "数量正常";
            }
            #endregion


            #region--------------------------更新配件表----------------------------
            //常规配件
            if (dto.RegularAccessoriesID != null)
            {
                //存放不删除的配件id
                List<string> IDList = new List<string>();

                //查出所有的常规配件
                var AllSelecctCGPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "常规配件").ToList();

                //判断单个配件或多个配件
                //多个
                if (dto.RegularAccessories.IndexOf(',') != -1)
                {
                    string[] strArr_CGPJID = dto.RegularAccessoriesID.Split(",");//配件id
                    string[] strArr_CGPJ = dto.RegularAccessories.Split(",");//配件名称
                    string[] strArr_CGPJNum = dto.RegularAccessoriesNumber.Split(",");//配件数量
                    //进行判断：判断配件表增删改
                    for (int i = 0; i < strArr_CGPJID.Count(); i++)
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_CGPJID[i]);

                        //更新配件
                        if (SelectParts != null)
                        {
                            SelectParts.PartsName = strArr_CGPJ[i];//配件名称
                            SelectParts.PartsNum = strArr_CGPJNum[i];//配件数量
                            SelectParts.Updater = dto.Updater;//操作人
                            SelectParts.UpdateTime = DateTime.Now;//更新的时间


                            IDList.Add(SelectParts.Id);
                        }
                        //新增配件
                        else if (strArr_CGPJID[i] == "")
                        {
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_CGPJ[i],//配件名称
                                PartsNum = strArr_CGPJNum[i],//配件数量
                                PartsType = "常规配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//操作人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctCGPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallCGPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallCGPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
                    Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
                }
                //单个
                else
                {
                    //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                    var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.RegularAccessoriesID);

                    if (SelectParts != null)
                    {//更新配件
                        SelectParts.PartsName = dto.RegularAccessories;//配件名称
                        SelectParts.PartsNum = dto.RegularAccessoriesNumber;//配件数量
                        SelectParts.Updater = dto.Updater;//更新人
                        SelectParts.UpdateTime = DateTime.Now;//更新的时间


                        IDList.Add(SelectParts.Id);
                    }
                    else if (dto.RegularAccessoriesID == "")
                    {//新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.RegularAccessories,//配件名称
                            PartsNum = dto.RegularAccessoriesNumber,//配件数量
                            PartsType = "常规配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        IDList.Add(entity_parts.Id);

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctCGPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallCGPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallCGPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
                    Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;

                }



            }
            else
            {
                //当常规配件id为空，配件名不为空时，为新增
                if (dto.RegularAccessories != null)
                {
                    //存放拼接id
                    List<string> IDList = new List<string>();

                    if (dto.RegularAccessories.IndexOf(',') != -1)
                    {
                        string[] strArr_CGPJ = dto.RegularAccessories.Split(",");//配件名称
                        string[] strArr_CGPJNum = dto.RegularAccessoriesNumber.Split(",");//配件数量
                        //多个新增配件
                        for (int i = 0; i < strArr_CGPJ.Count(); i++)
                        {
                            //新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_CGPJ[i],//配件名称
                                PartsNum = strArr_CGPJNum[i],//配件数量
                                PartsType = "常规配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }

                        //存到主表
                        var InstallCGPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallCGPJID += item_ID + ",";
                        }
                        //去尾逗号
                        Entity_CKSIMInfo.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                        Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
                        Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;

                    }
                    else
                    {
                        //单个新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.RegularAccessories,//配件名称
                            PartsNum = dto.RegularAccessoriesNumber,//配件数量
                            PartsType = "常规配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);

                        //存到主表
                        Entity_CKSIMInfo.RegularAccessoriesID = entity_parts.Id;
                        Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
                        Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
                    }
                }
                else
                {
                    //当无配件时
                    //更新主表
                    Entity_CKSIMInfo.RegularAccessoriesID = "";//常规配件ID
                    Entity_CKSIMInfo.RegularAccessories = null;//常规配件名称
                    Entity_CKSIMInfo.RegularAccessoriesNumber = null;//常规配件数量

                    //查出所有的常规配件
                    var AllSelecctCGPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "常规配件").ToList();

                    //循环删除
                    foreach (var item in AllSelecctCGPJ)
                    {
                        //删除
                        var entities = _context.parts.Attach(item);
                        //Remove()起到了标记当前对象为删除状态，可以删除
                        _context.parts.Remove(item);
                    }
                }
            }

            //摄像头配件
            if (dto.CameraAccessoriesID != null)
            {
                //存放不删除的配件id
                List<string> IDList = new List<string>();

                //查出所有的设备
                var AllSelecctSXTPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "摄像头配件").ToList();

                //判断单个配件或多个配件
                //多个
                if (dto.CameraAccessories.IndexOf(',') != -1)
                {
                    string[] strArr_SXTPJID = dto.CameraAccessoriesID.Split(",");//配件id
                    string[] strArr_SXTPJ = dto.CameraAccessories.Split(",");//配件名称
                    string[] strArr_SXTPJNum = dto.CameraAccessoriesNumber.Split(",");//配件数量

                    //进行判断：判断配件表增删改
                    for (int i = 0; i < strArr_SXTPJID.Count(); i++)
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_SXTPJID[i]);

                        if (SelectParts != null)
                        {//更新配件
                            SelectParts.PartsName = strArr_SXTPJ[i];//配件名称
                            SelectParts.PartsNum = strArr_SXTPJNum[i];//配件数量
                            SelectParts.Updater = dto.Updater;//更新人
                            SelectParts.UpdateTime = DateTime.Now;//更新的时间

                            IDList.Add(SelectParts.Id);
                        }
                        else if (strArr_SXTPJID[i] == "")
                        {//新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_SXTPJ[i],//配件名称
                                PartsNum = strArr_SXTPJNum[i],//配件数量
                                PartsType = "摄像头配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctSXTPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallSXTPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallSXTPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
                    Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;

                }
                //单个
                else
                {
                    //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                    var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.CameraAccessoriesID);

                    if (SelectParts != null)
                    {//更新配件
                        SelectParts.PartsName = dto.CameraAccessories;//配件名称
                        SelectParts.PartsNum = dto.CameraAccessoriesNumber;//配件数量
                        SelectParts.Updater = dto.Updater;//更新人
                        SelectParts.UpdateTime = DateTime.Now;//更新的时间

                        IDList.Add(SelectParts.Id);
                    }
                    else if (dto.CameraAccessoriesID == "")
                    {//新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.CameraAccessories,//配件名称
                            PartsNum = dto.CameraAccessoriesNumber,//配件数量
                            PartsType = "摄像头配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        IDList.Add(entity_parts.Id);

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctSXTPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallSXTPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallSXTPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
                    Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
                }
            }
            else
            {
                //当常规配件id为空，配件名不为空时，为新增
                if (dto.CameraAccessories != null)
                {
                    //存放拼接id
                    List<string> IDList = new List<string>();

                    if (dto.CameraAccessories.IndexOf(',') != -1)
                    {
                        string[] strArr_SXTPJ = dto.CameraAccessories.Split(",");//配件名称
                        string[] strArr_SXTPJNum = dto.CameraAccessoriesNumber.Split(",");//配件数量
                        //多个新增配件
                        for (int i = 0; i < strArr_SXTPJ.Count(); i++)
                        {
                            //新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_SXTPJ[i],//配件名称
                                PartsNum = strArr_SXTPJNum[i],//配件数量
                                PartsType = "摄像头配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }

                        //存到主表
                        var InstallSXTPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallSXTPJID += item_ID + ",";
                        }
                        //去尾逗号
                        Entity_CKSIMInfo.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                        Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
                        Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;

                    }
                    else
                    {
                        //单个新增配件
                        //新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.CameraAccessories,//配件名称
                            PartsNum = dto.CameraAccessoriesNumber,//配件数量
                            PartsType = "摄像头配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);

                        //存到主表
                        Entity_CKSIMInfo.CameraAccessoriesID = entity_parts.Id;
                        Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
                        Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
                    }
                }
                else
                {
                    //当无配件时
                    //更新主表
                    Entity_CKSIMInfo.CameraAccessoriesID = "";//摄像头配件ID
                    Entity_CKSIMInfo.CameraAccessories = null;//摄像头配件名称
                    Entity_CKSIMInfo.CameraAccessoriesNumber = null;//摄像头配件数量

                    //查出所有的摄像头配件
                    var AllSelecctSXTPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "摄像头配件").ToList();

                    //循环删除
                    foreach (var item in AllSelecctSXTPJ)
                    {
                        //删除
                        var entities = _context.parts.Attach(item);
                        //Remove()起到了标记当前对象为删除状态，可以删除
                        _context.parts.Remove(item);
                    }
                }
            }

            //存储配件
            if (dto.StorageAccessoriesID != null)
            {
                //存放不删除的配件id
                List<string> IDList = new List<string>();

                //查出所有的设备
                var AllSelecctCCPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "存储配件").ToList();

                //判断单个配件或多个配件
                //多个
                if (dto.StorageAccessories.IndexOf(',') != -1)
                {
                    string[] strArr_CCPJID = dto.StorageAccessoriesID.Split(",");//配件id
                    string[] strArr_CCPJ = dto.StorageAccessories.Split(",");//配件名称
                    string[] strArr_CCPJNum = dto.StorageAccessoriesNumber.Split(",");//配件数量

                    //进行判断：判断配件表增删改
                    for (int i = 0; i < strArr_CCPJID.Count(); i++)
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_CCPJID[i]);

                        if (SelectParts != null)
                        {//更新配件
                            SelectParts.PartsName = strArr_CCPJ[i];//配件名称
                            SelectParts.PartsNum = strArr_CCPJNum[i];//配件数量
                            SelectParts.Updater = dto.Updater;//更新人
                            SelectParts.UpdateTime = DateTime.Now;//更新的时间

                            IDList.Add(SelectParts.Id);
                        }
                        else if (strArr_CCPJID[i] == "")
                        {//新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_CCPJ[i],//配件名称
                                PartsNum = strArr_CCPJNum[i],//配件数量
                                PartsType = "存储配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctCCPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallCCPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallCCPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
                    Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;

                }
                //单个
                else
                {
                    //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                    var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.StorageAccessoriesID);

                    if (SelectParts != null)
                    {//更新配件
                        SelectParts.PartsName = dto.StorageAccessories;//配件名称
                        SelectParts.PartsNum = dto.StorageAccessoriesNumber;//配件数量
                        SelectParts.Updater = dto.Updater;//更新人
                        SelectParts.UpdateTime = DateTime.Now;//更新的时间

                        IDList.Add(SelectParts.Id);
                    }
                    else if (dto.StorageAccessoriesID == "")
                    {//新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.StorageAccessories,//配件名称
                            PartsNum = dto.StorageAccessoriesNumber,//配件数量
                            PartsType = "存储配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        IDList.Add(entity_parts.Id);

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctCCPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallCCPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallCCPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
                    Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;
                }
            }
            else
            {
                //当存储配件id为空，配件名不为空时，为新增
                if (dto.StorageAccessories != null)
                {
                    //存放拼接id
                    List<string> IDList = new List<string>();

                    if (dto.StorageAccessories.IndexOf(',') != -1)
                    {
                        string[] strArr_CCPJ = dto.StorageAccessories.Split(",");//配件名称
                        string[] strArr_CCPJNum = dto.StorageAccessoriesNumber.Split(",");//配件数量
                        //多个新增配件
                        for (int i = 0; i < strArr_CCPJ.Count(); i++)
                        {
                            //新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_CCPJ[i],//配件名称
                                PartsNum = strArr_CCPJNum[i],//配件数量
                                PartsType = "存储配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }

                        //存到主表
                        var InstallCCPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallCCPJID += item_ID + ",";
                        }
                        //去尾逗号
                        Entity_CKSIMInfo.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                        Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
                        Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;

                    }
                    else
                    {
                        //单个新增配件
                        //新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.StorageAccessories,//配件名称
                            PartsNum = dto.StorageAccessoriesNumber,//配件数量
                            PartsType = "存储配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);

                        //存到主表
                        Entity_CKSIMInfo.StorageAccessoriesID = entity_parts.Id;
                        Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
                        Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;
                    }
                }
                else
                {
                    //当无配件时
                    //更新主表
                    Entity_CKSIMInfo.StorageAccessoriesID = "";//存储配件ID
                    Entity_CKSIMInfo.StorageAccessories = null;//存储配件名称
                    Entity_CKSIMInfo.StorageAccessoriesNumber = null;//存储配件数量

                    //查出所有的存储配件
                    var AllSelecctCCPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "存储配件").ToList();

                    //循环删除
                    foreach (var item in AllSelecctCCPJ)
                    {
                        //删除
                        var entities = _context.parts.Attach(item);
                        //Remove()起到了标记当前对象为删除状态，可以删除
                        _context.parts.Remove(item);
                    }
                }
            }

            #endregion

            var d = await _context.SaveChangesAsync();

            //提交：成功返回true，否则false
            return Json(d);
        }

        /// <summary>
        /// 安装详情页面-【结单】
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-F7移动端-安装详情结单")]
        public async Task<IActionResult> UpSetOver(CKSIMInfoUpdateDto dto)
        {
            //当前登录人ID

            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.userId);
            #region 更新仓库车辆Sim卡表
            //根据id查询维护单
            var Entity_CKSIMInfo = await _context.CKSIMInfo.FirstOrDefaultAsync(m => m.Id == dto.Id);

            Entity_CKSIMInfo.Updater = entity_User.RealName;//操作人
            Entity_CKSIMInfo.UpdateTime = DateTime.Now;//更新时间
            Entity_CKSIMInfo.JFCompleteTime = DateTime.Now;//技术结单时间

            Entity_CKSIMInfo.UsedCar = dto.UsedCar;//旧车牌
            Entity_CKSIMInfo.CarNum = dto.CarNum;
            Entity_CKSIMInfo.SimNumber = dto.SimNumber;
            Entity_CKSIMInfo.EquipmentID = dto.EquipmentID;
            Entity_CKSIMInfo.FrameNumber = dto.FrameNumber;
            Entity_CKSIMInfo.installLevelRegion = dto.installLevelRegion;//安装区域
            Entity_CKSIMInfo.InstallAddress = dto.InstallAddress;//安装地址
            Entity_CKSIMInfo.VehicleUserPhone = dto.VehicleUserPhone;//安装联系电话
            Entity_CKSIMInfo.CKSimEquipment = dto.CKSimEquipment;
            Entity_CKSIMInfo.CKSimEquipmentNumber = dto.CKSimEquipmentNumber;
            Entity_CKSIMInfo.EquipmentModel = dto.EquipmentModel;
            Entity_CKSIMInfo.GpsDeviceMode = dto.GpsDeviceMode;//卫星定位装置模式

            //常规配件
            Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
            Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
            //摄像头配件
            Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
            Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
            //存储配件
            Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
            Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;

            Entity_CKSIMInfo.CarFleet = dto.CarFleet;
            Entity_CKSIMInfo.Contacts = dto.Contacts;
            Entity_CKSIMInfo.ContactsTelephone = dto.ContactsTelephone;
            Entity_CKSIMInfo.SiteRequirements = dto.SiteRequirements;
            Entity_CKSIMInfo.MattersNeedingAttention = dto.MattersNeedingAttention;
            Entity_CKSIMInfo.MaintenanceExperience = dto.MaintenanceExperience;
            Entity_CKSIMInfo.CommunicationExperience = dto.CommunicationExperience;
            Entity_CKSIMInfo.JFRemarks = dto.JFRemarks;//技服备注
            Entity_CKSIMInfo.InstallersPeople = dto.InstallersPeople;

            //油针长宽高
            Entity_CKSIMInfo.OilNeedle = dto.OilNeedle_C + "|" + dto.OilNeedle_K + "|" + dto.OilNeedle_G;

            Entity_CKSIMInfo.JFSFWCAZ = dto.JFSFWCAZ;

            Entity_CKSIMInfo.CollectionOrNot = dto.CollectionOrNot;//是否收款
            if (Entity_CKSIMInfo.CollectionOrNot == "是")
            {
                Entity_CKSIMInfo.AmountCollected = dto.AmountCollected;//金额
                Entity_CKSIMInfo.UncollectedReason = null;//未收款原因
            }
            else
            {
                Entity_CKSIMInfo.AmountCollected = null;//金额
                Entity_CKSIMInfo.UncollectedReason = dto.UncollectedReason;//未收款原因
            }

            //异常登记在不为空的情况下每次累加,手机端编辑时不显示
            //Entity_CKSIMInfo.AbnormalRegister = dto.AbnormalRegister;//异常备注（只是展示给协调看，并无业务操作）
            if ((Entity_CKSIMInfo.AbnormalRegister == "" && Entity_CKSIMInfo.AbnormalRegister != null) && dto.AbnormalRegister != null)
            {
                //第一次异常备注为空时不累加
                Entity_CKSIMInfo.AbnormalRegister = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.AbnormalRegister + "  |  " + entity_User.RealName + "\r\n";
            }
            else if (Entity_CKSIMInfo.AbnormalRegister != "" && Entity_CKSIMInfo.AbnormalRegister != null)
            {
                //后面追加累加异常备注
                Entity_CKSIMInfo.AbnormalRegister = Entity_CKSIMInfo.AbnormalRegister + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.AbnormalRegister + "  |  " + entity_User.RealName + "\r\n";
            }

            //【安装人】
            Entity_CKSIMInfo.InstallersPeople = dto.InstallersPeople;

            #endregion

            Entity_CKSIMInfo.JSYNComplete = "已结单";
            //结单后，主表安装单的【安装数量+1】
            var EntityInstall = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == Entity_CKSIMInfo.InstallID);
            EntityInstall.InstalledQuantity += 1;

            if (EntityInstall != null && EntityInstall.Bussiness.IsNotBlank())
            {
                var users = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && EntityInstall.Bussiness.Equals(x.RealName));
                if (users != null)
                {
                    // 添加到每日汇总
                    await _dailySummaryService.AddInstallRecordAsync(
                        users.RealName,
                        users.Id,
                        users.DUserId ?? "",
                        Entity_CKSIMInfo.CarNum ?? "",
                        Entity_CKSIMInfo.EquipmentID ?? "",
                        EntityInstall.Costomerunit ?? "",
                        Entity_CKSIMInfo.XMPerson ?? "",
                        BuildDeviceAndAccessoriesText(Entity_CKSIMInfo),
                        DateTime.Now
                    );
                }
            }

            #region 计算安装数量是否异常
            var InstallSBNumber = 0;//主表设备数量
            //判断数量是否为异常
            var InstallData = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.InstallID);//查出主表计划数量
            if (InstallData.EquipmentNumber != null)
            {
                //算出设备数量
                if (InstallData.EquipmentNumber.IndexOf(',') != -1)
                {//多个
                    string[] strArr_SBNum = InstallData.EquipmentNumber.Split(",");//配件数量
                    foreach (var item in strArr_SBNum)
                    {
                        InstallSBNumber += Convert.ToInt32(item);
                    }
                }
                else
                {
                    //单个
                    InstallSBNumber = Convert.ToInt32(InstallData.EquipmentNumber);
                }
            }
            else//如果是“对接”安装模式，则没有设备数量，以计划安装数为判断依据
            {
                InstallSBNumber = InstallData.PlanInstalledQuantity;
            }
            var CKSimCarCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == InstallData.Id).Count();
            if (CKSimCarCount > InstallSBNumber)
            {
                InstallData.NumberYNAbnormal = "数量异常";
            }
            else
            {
                InstallData.NumberYNAbnormal = "数量正常";
            }
            #endregion


            #region--------------------------更新配件表----------------------------
            //常规配件
            if (dto.RegularAccessoriesID != null)
            {
                //存放不删除的配件id
                List<string> IDList = new List<string>();

                //查出所有的常规配件
                var AllSelecctCGPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "常规配件").ToList();

                //判断单个配件或多个配件
                //多个
                if (dto.RegularAccessories.IndexOf(',') != -1)
                {
                    string[] strArr_CGPJID = dto.RegularAccessoriesID.Split(",");//配件id
                    string[] strArr_CGPJ = dto.RegularAccessories.Split(",");//配件名称
                    string[] strArr_CGPJNum = dto.RegularAccessoriesNumber.Split(",");//配件数量
                    //进行判断：判断配件表增删改
                    for (int i = 0; i < strArr_CGPJID.Count(); i++)
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_CGPJID[i]);

                        //更新配件
                        if (SelectParts != null)
                        {
                            SelectParts.PartsName = strArr_CGPJ[i];//配件名称
                            SelectParts.PartsNum = strArr_CGPJNum[i];//配件数量
                            SelectParts.Updater = dto.Updater;//操作人
                            SelectParts.UpdateTime = DateTime.Now;//更新的时间


                            IDList.Add(SelectParts.Id);
                        }
                        //新增配件
                        else if (strArr_CGPJID[i] == "")
                        {
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_CGPJ[i],//配件名称
                                PartsNum = strArr_CGPJNum[i],//配件数量
                                PartsType = "常规配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//操作人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctCGPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallCGPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallCGPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
                    Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
                }
                //单个
                else
                {
                    //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                    var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.RegularAccessoriesID);

                    if (SelectParts != null)
                    {//更新配件
                        SelectParts.PartsName = dto.RegularAccessories;//配件名称
                        SelectParts.PartsNum = dto.RegularAccessoriesNumber;//配件数量
                        SelectParts.Updater = dto.Updater;//更新人
                        SelectParts.UpdateTime = DateTime.Now;//更新的时间


                        IDList.Add(SelectParts.Id);
                    }
                    else if (dto.RegularAccessoriesID == "")
                    {//新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.RegularAccessories,//配件名称
                            PartsNum = dto.RegularAccessoriesNumber,//配件数量
                            PartsType = "常规配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        IDList.Add(entity_parts.Id);

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctCGPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallCGPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallCGPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
                    Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;

                }



            }
            else
            {
                //当常规配件id为空，配件名不为空时，为新增
                if (dto.RegularAccessories != null)
                {
                    //存放拼接id
                    List<string> IDList = new List<string>();

                    if (dto.RegularAccessories.IndexOf(',') != -1)
                    {
                        string[] strArr_CGPJ = dto.RegularAccessories.Split(",");//配件名称
                        string[] strArr_CGPJNum = dto.RegularAccessoriesNumber.Split(",");//配件数量
                        //多个新增配件
                        for (int i = 0; i < strArr_CGPJ.Count(); i++)
                        {
                            //新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_CGPJ[i],//配件名称
                                PartsNum = strArr_CGPJNum[i],//配件数量
                                PartsType = "常规配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }

                        //存到主表
                        var InstallCGPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallCGPJID += item_ID + ",";
                        }
                        //去尾逗号
                        Entity_CKSIMInfo.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                        Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
                        Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;

                    }
                    else
                    {
                        //单个新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.RegularAccessories,//配件名称
                            PartsNum = dto.RegularAccessoriesNumber,//配件数量
                            PartsType = "常规配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);

                        //存到主表
                        Entity_CKSIMInfo.RegularAccessoriesID = entity_parts.Id;
                        Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
                        Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
                    }
                }
                else
                {
                    //当无配件时
                    //更新主表
                    Entity_CKSIMInfo.RegularAccessoriesID = "";//常规配件ID
                    Entity_CKSIMInfo.RegularAccessories = null;//常规配件名称
                    Entity_CKSIMInfo.RegularAccessoriesNumber = null;//常规配件数量

                    //查出所有的常规配件
                    var AllSelecctCGPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "常规配件").ToList();

                    //循环删除
                    foreach (var item in AllSelecctCGPJ)
                    {
                        //删除
                        var entities = _context.parts.Attach(item);
                        //Remove()起到了标记当前对象为删除状态，可以删除
                        _context.parts.Remove(item);
                    }
                }
            }

            //摄像头配件
            if (dto.CameraAccessoriesID != null)
            {
                //存放不删除的配件id
                List<string> IDList = new List<string>();

                //查出所有的设备
                var AllSelecctSXTPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "摄像头配件").ToList();

                //判断单个配件或多个配件
                //多个
                if (dto.CameraAccessories.IndexOf(',') != -1)
                {
                    string[] strArr_SXTPJID = dto.CameraAccessoriesID.Split(",");//配件id
                    string[] strArr_SXTPJ = dto.CameraAccessories.Split(",");//配件名称
                    string[] strArr_SXTPJNum = dto.CameraAccessoriesNumber.Split(",");//配件数量

                    //进行判断：判断配件表增删改
                    for (int i = 0; i < strArr_SXTPJID.Count(); i++)
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_SXTPJID[i]);

                        if (SelectParts != null)
                        {//更新配件
                            SelectParts.PartsName = strArr_SXTPJ[i];//配件名称
                            SelectParts.PartsNum = strArr_SXTPJNum[i];//配件数量
                            SelectParts.Updater = dto.Updater;//更新人
                            SelectParts.UpdateTime = DateTime.Now;//更新的时间

                            IDList.Add(SelectParts.Id);
                        }
                        else if (strArr_SXTPJID[i] == "")
                        {//新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_SXTPJ[i],//配件名称
                                PartsNum = strArr_SXTPJNum[i],//配件数量
                                PartsType = "摄像头配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctSXTPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallSXTPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallSXTPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
                    Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;

                }
                //单个
                else
                {
                    //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                    var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.CameraAccessoriesID);

                    if (SelectParts != null)
                    {//更新配件
                        SelectParts.PartsName = dto.CameraAccessories;//配件名称
                        SelectParts.PartsNum = dto.CameraAccessoriesNumber;//配件数量
                        SelectParts.Updater = dto.Updater;//更新人
                        SelectParts.UpdateTime = DateTime.Now;//更新的时间

                        IDList.Add(SelectParts.Id);
                    }
                    else if (dto.CameraAccessoriesID == "")
                    {//新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.CameraAccessories,//配件名称
                            PartsNum = dto.CameraAccessoriesNumber,//配件数量
                            PartsType = "摄像头配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        IDList.Add(entity_parts.Id);

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctSXTPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallSXTPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallSXTPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
                    Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
                }
            }
            else
            {
                //当常规配件id为空，配件名不为空时，为新增
                if (dto.CameraAccessories != null)
                {
                    //存放拼接id
                    List<string> IDList = new List<string>();

                    if (dto.CameraAccessories.IndexOf(',') != -1)
                    {
                        string[] strArr_SXTPJ = dto.CameraAccessories.Split(",");//配件名称
                        string[] strArr_SXTPJNum = dto.CameraAccessoriesNumber.Split(",");//配件数量
                        //多个新增配件
                        for (int i = 0; i < strArr_SXTPJ.Count(); i++)
                        {
                            //新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_SXTPJ[i],//配件名称
                                PartsNum = strArr_SXTPJNum[i],//配件数量
                                PartsType = "摄像头配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }

                        //存到主表
                        var InstallSXTPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallSXTPJID += item_ID + ",";
                        }
                        //去尾逗号
                        Entity_CKSIMInfo.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                        Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
                        Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;

                    }
                    else
                    {
                        //单个新增配件
                        //新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.CameraAccessories,//配件名称
                            PartsNum = dto.CameraAccessoriesNumber,//配件数量
                            PartsType = "摄像头配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);

                        //存到主表
                        Entity_CKSIMInfo.CameraAccessoriesID = entity_parts.Id;
                        Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
                        Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
                    }
                }
                else
                {
                    //当无配件时
                    //更新主表
                    Entity_CKSIMInfo.CameraAccessoriesID = "";//摄像头配件ID
                    Entity_CKSIMInfo.CameraAccessories = null;//摄像头配件名称
                    Entity_CKSIMInfo.CameraAccessoriesNumber = null;//摄像头配件数量

                    //查出所有的摄像头配件
                    var AllSelecctSXTPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "摄像头配件").ToList();

                    //循环删除
                    foreach (var item in AllSelecctSXTPJ)
                    {
                        //删除
                        var entities = _context.parts.Attach(item);
                        //Remove()起到了标记当前对象为删除状态，可以删除
                        _context.parts.Remove(item);
                    }
                }
            }

            //存储配件
            if (dto.StorageAccessoriesID != null)
            {
                //存放不删除的配件id
                List<string> IDList = new List<string>();

                //查出所有的设备
                var AllSelecctCCPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "存储配件").ToList();

                //判断单个配件或多个配件
                //多个
                if (dto.StorageAccessories.IndexOf(',') != -1)
                {
                    string[] strArr_CCPJID = dto.StorageAccessoriesID.Split(",");//配件id
                    string[] strArr_CCPJ = dto.StorageAccessories.Split(",");//配件名称
                    string[] strArr_CCPJNum = dto.StorageAccessoriesNumber.Split(",");//配件数量

                    //进行判断：判断配件表增删改
                    for (int i = 0; i < strArr_CCPJID.Count(); i++)
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_CCPJID[i]);

                        if (SelectParts != null)
                        {//更新配件
                            SelectParts.PartsName = strArr_CCPJ[i];//配件名称
                            SelectParts.PartsNum = strArr_CCPJNum[i];//配件数量
                            SelectParts.Updater = dto.Updater;//更新人
                            SelectParts.UpdateTime = DateTime.Now;//更新的时间

                            IDList.Add(SelectParts.Id);
                        }
                        else if (strArr_CCPJID[i] == "")
                        {//新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_CCPJ[i],//配件名称
                                PartsNum = strArr_CCPJNum[i],//配件数量
                                PartsType = "存储配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctCCPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallCCPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallCCPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
                    Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;

                }
                //单个
                else
                {
                    //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                    var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.StorageAccessoriesID);

                    if (SelectParts != null)
                    {//更新配件
                        SelectParts.PartsName = dto.StorageAccessories;//配件名称
                        SelectParts.PartsNum = dto.StorageAccessoriesNumber;//配件数量
                        SelectParts.Updater = dto.Updater;//更新人
                        SelectParts.UpdateTime = DateTime.Now;//更新的时间

                        IDList.Add(SelectParts.Id);
                    }
                    else if (dto.StorageAccessoriesID == "")
                    {//新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.StorageAccessories,//配件名称
                            PartsNum = dto.StorageAccessoriesNumber,//配件数量
                            PartsType = "存储配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        IDList.Add(entity_parts.Id);

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctCCPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallCCPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallCCPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
                    Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;
                }
            }
            else
            {
                //当存储配件id为空，配件名不为空时，为新增
                if (dto.StorageAccessories != null)
                {
                    //存放拼接id
                    List<string> IDList = new List<string>();

                    if (dto.StorageAccessories.IndexOf(',') != -1)
                    {
                        string[] strArr_CCPJ = dto.StorageAccessories.Split(",");//配件名称
                        string[] strArr_CCPJNum = dto.StorageAccessoriesNumber.Split(",");//配件数量
                        //多个新增配件
                        for (int i = 0; i < strArr_CCPJ.Count(); i++)
                        {
                            //新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_CCPJ[i],//配件名称
                                PartsNum = strArr_CCPJNum[i],//配件数量
                                PartsType = "存储配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }

                        //存到主表
                        var InstallCCPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallCCPJID += item_ID + ",";
                        }
                        //去尾逗号
                        Entity_CKSIMInfo.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                        Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
                        Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;

                    }
                    else
                    {
                        //单个新增配件
                        //新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.StorageAccessories,//配件名称
                            PartsNum = dto.StorageAccessoriesNumber,//配件数量
                            PartsType = "存储配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);

                        //存到主表
                        Entity_CKSIMInfo.StorageAccessoriesID = entity_parts.Id;
                        Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
                        Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;
                    }
                }
                else
                {
                    //当无配件时
                    //更新主表
                    Entity_CKSIMInfo.StorageAccessoriesID = "";//存储配件ID
                    Entity_CKSIMInfo.StorageAccessories = null;//存储配件名称
                    Entity_CKSIMInfo.StorageAccessoriesNumber = null;//存储配件数量

                    //查出所有的存储配件
                    var AllSelecctCCPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "存储配件").ToList();

                    //循环删除
                    foreach (var item in AllSelecctCCPJ)
                    {
                        //删除
                        var entities = _context.parts.Attach(item);
                        //Remove()起到了标记当前对象为删除状态，可以删除
                        _context.parts.Remove(item);
                    }
                }
            }

            #endregion

            var z = await _context.SaveChangesAsync();

            return Json(z);
        }

        private static string BuildInstallFinishedContent(InstallEntity install, CKSIMInfoEntity sim, bool isBussiness)
        {
            var sb = new StringBuilder();

            sb.AppendLine("**车辆安装完成提醒！**\n");

            Append(sb, "客户名称", install.Costomerunit);
            if (isBussiness && install.Bussiness.IsNotBlank())
            {
                Append(sb, "所属业务员", install.Bussiness);
            }
            Append(sb, "车牌号", sim.CarNum);
            Append(sb, "车载号", sim.EquipmentID);
            Append(sb, "安装完成时间", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            Append(sb, "安装技服", sim.XMPerson);
            AppendDeviceAndAccessories(sb, sim);

            return sb.ToString();
        }

        private static void Append(StringBuilder sb, string label, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            sb.AppendLine($"{label}：{value}\n");
        }

        private static void AppendDeviceAndAccessories(StringBuilder sb, CKSIMInfoEntity sim)
        {
            // 设备相关字段
            if (!string.IsNullOrWhiteSpace(sim.CKSimEquipment))
            {
                sb.AppendLine($"设备：{sim.CKSimEquipment}\n");
            }

            // 配件和数量相关字段
            if (!string.IsNullOrWhiteSpace(sim.RegularAccessories))
            {
                // 假设配件与数量通过逗号分隔并且配件与数量顺序一致
                var accessoriesList = sim.RegularAccessories.Split(',');
                var accessoriesNumberList = sim.RegularAccessoriesNumber.Split(',');

                if (accessoriesList.Length == accessoriesNumberList.Length)
                {
                    var formattedAccessories = new StringBuilder();
                    for (int i = 0; i < accessoriesList.Length; i++)
                    {
                        // 组合配件名与数量（例如：7寸屏*1）
                        formattedAccessories.AppendLine($"{accessoriesList[i]} * {accessoriesNumberList[i]}");
                        if (i < accessoriesList.Length - 1) // 如果不是最后一个配件，添加逗号
                        {
                            formattedAccessories.Append(", ");
                        }
                    }
                    sb.AppendLine($"常规配件：\n{formattedAccessories}");
                }
                else
                {
                    // 如果配件数量不匹配，可以做错误处理
                    sb.AppendLine($"常规配件：\n{sim.RegularAccessories}");
                }
            }

            // 摄像头配件
            if (!string.IsNullOrWhiteSpace(sim.CameraAccessories))
            {
                // 假设配件与数量通过逗号分隔并且配件与数量顺序一致
                var accessoriesList = sim.CameraAccessories.Split(',');
                var accessoriesNumberList = sim.CameraAccessoriesNumber.Split(',');

                if (accessoriesList.Length == accessoriesNumberList.Length)
                {
                    var formattedAccessories = new StringBuilder();
                    for (int i = 0; i < accessoriesList.Length; i++)
                    {
                        // 组合配件名与数量（例如：7寸屏*1）
                        formattedAccessories.AppendLine($"{accessoriesList[i]} * {accessoriesNumberList[i]}");
                        if (i < accessoriesList.Length - 1) // 如果不是最后一个配件，添加逗号
                        {
                            formattedAccessories.Append(", ");
                        }
                    }
                    sb.AppendLine($"摄像头配件：\n{formattedAccessories}");
                }
                else
                {
                    // 如果配件数量不匹配，可以做错误处理
                    sb.AppendLine($"摄像头配件：\n{sim.CameraAccessories}");
                }
            }

            // 存储配件
            if (!string.IsNullOrWhiteSpace(sim.StorageAccessories))
            {
                // 假设配件与数量通过逗号分隔并且配件与数量顺序一致
                var accessoriesList = sim.StorageAccessories.Split(',');
                var accessoriesNumberList = sim.StorageAccessoriesNumber.Split(',');

                if (accessoriesList.Length == accessoriesNumberList.Length)
                {
                    var formattedAccessories = new StringBuilder();
                    for (int i = 0; i < accessoriesList.Length; i++)
                    {
                        // 组合配件名与数量（例如：7寸屏*1）
                        formattedAccessories.AppendLine($"{accessoriesList[i]} * {accessoriesNumberList[i]}");
                        if (i < accessoriesList.Length - 1) // 如果不是最后一个配件，添加逗号
                        {
                            formattedAccessories.Append(", ");
                        }
                    }
                    sb.AppendLine($"存储配件：\n{formattedAccessories}");
                }
                else
                {
                    // 如果配件数量不匹配，可以做错误处理
                    sb.AppendLine($"存储配件：\n{sim.CameraAccessories}");
                }
            }
        }

        private static string BuildDeviceAndAccessoriesText(CKSIMInfoEntity sim)
        {
            if (sim == null) return string.Empty;
            var sb = new StringBuilder();
            AppendDeviceAndAccessories(sb, sim);
            return sb.ToString().Trim();
        }

        /// <summary>
        /// 安装详情-根据id查到车辆信息
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据id查到车辆信息")]
        public async Task<IActionResult> GetCarInfo(string id)
        {
            //根据id查询车辆和故障类型
            var dto = await _cksiminfoService.FindAsync(id);

            return Json(dto);
        }

        #region APP-异常情况下拉框（字典维护）
        /// <summary>
        /// 客户异常情况加载
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-客户异常情况加载")]
        public async Task<IActionResult> GetAbnormalSituation()
        {
            var q = "安装客户异常情况";
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };
            var result = await _TypeGroupService.Search(filter, q);

            var depts = new
            {
                results = result.rows.Select(x => new { id = x.Id, text = x.TypeName })
            };
            return Json(depts);
        }

        /// <summary>
        /// 自己内部异常情况加载
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-自己内部异常情况加载")]
        public async Task<IActionResult> GetAbnormalSituationNB()
        {
            var q = "安装内部异常情况";
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };
            var result = await _TypeGroupService.Search(filter, q);

            var depts = new
            {
                results = result.rows.Select(x => new { id = x.Id, text = x.TypeName })
            };
            return Json(depts);
        }
        #endregion

        /// <summary>
        /// 添加车辆异常记录
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-F7移动端-添加车辆异常记录")]
        public async Task<IActionResult> AddAbnormalRecord(InstallAbnormalRecordAddDto dto)
        {
            var userid = User.Identity.GetLoginUserId();
            var userEntity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
            var entity_CKSIMInfo = await _context.CKSIMInfo.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == dto.CKSimInfoID);
            var operationMan = "";
            var now = DateTime.Now;
            InstallEntity entity_Install = null;
            int count = 0;
            using (var transaction = _context.Database.BeginTransaction())
            {
                if (null != userEntity)
                {
                    operationMan = userEntity.LoginName;
                    dto.Creator = operationMan;
                    dto.CreateDateTime = now;
                }
                if (null != entity_CKSIMInfo)
                {
                    entity_Install = await _context.Install.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == entity_CKSIMInfo.InstallID);
                    //如果异常记录表中已经存在与CKSIMInfo表的关联数据，则在此条数据上更新,不存在则新增
                    var entity_AbnormalRecord = await _context.InstallAbnormalRecord.FirstOrDefaultAsync(u => !u.IsDeleted && u.CKSimInfoID == dto.CKSimInfoID);

                    //新增记录
                    var entity = _mapper.Map<InstallAbnormalRecordAddDto, InstallAbnormalRecordEntity>(dto);
                    //初始化实体
                    entity.Init();
                    //在CKSIMInfo表中此车存在的情况下，将与异常记录表关联

                    entity.CKSimInfoID = entity_CKSIMInfo.Id;

                    _context.InstallAbnormalRecord.Add(entity);

                    //更新车辆安装日期、安装状态
                    entity_CKSIMInfo.installTime = dto.NexTimeOfAppointment;
                    entity_CKSIMInfo.JFSFWCAZ = "异常";
                }
                if (null != entity_Install)
                {
                    //修改安装异常为“是”
                    entity_Install.InstallAbnormal = "是";
                }
                count = await _context.SaveChangesAsync();
                transaction.Commit();
            }

            return Json(count);
        }

        /// <summary>
        /// 获取异常安装车辆数 
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取异常安装车辆数")]
        public async Task<IActionResult> InstallAbnormalSum(string UserID)
        {
            var unFinishedInstall = 0;//历史未安装

            //维护单技服负责人
            var UserData = await _context.Users.Where(y => !y.IsDeleted && y.Id == UserID).FirstOrDefaultAsync().ConfigureAwait(false); //当前登录人真实姓名
            var realName = UserData.RealName; //当前登录人真实姓名
            

            //变量
            var AbnormalCount = 0;

            //判断当前用户是否是管理员
            if (realName == "超级管理员")
            {
                var SelectData = await (from i in _context.Install
                                        join c in _context.CKSIMInfo on i.Id equals c.InstallID
                                        where !i.IsDeleted && !c.IsDeleted && c.JFSFWCAZ == "异常"
                                        select c).ToListAsync().ConfigureAwait(false);
                AbnormalCount = SelectData.Count();
            }
            else
            {
                AbnormalCount = (from i in _context.Install
                                 join c in _context.CKSIMInfo on i.Id equals c.InstallID
                                 where !i.IsDeleted && !c.IsDeleted && c.JFSFWCAZ == "异常" && (c.XMPerson == realName || c.TechnicalService.Contains(realName))
                                 select new
                                 {
                                     c.JFSFWCAZ
                                 }).Count();
            }

            return Json(AbnormalCount);
        }

        /// <summary>
        /// 新建车辆安装单页面-保存
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-新建车辆安装单保存")]
        public async Task<IActionResult> AddNewCKSimInfo(CKSIMInfoAddDto dto)
        {
            //当前登录人ID
            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.userId);

            var entity = _mapper.Map<CKSIMInfoAddDto, CKSIMInfoEntity>(dto);

            entity.Init();

            #region 新增仓库sim卡车辆数据
            entity.Creator = entity_User.RealName;//创建人
            entity.CreateDateTime = DateTime.Now;//创建时间

            entity.XMPerson = dto.XMPerson;//项目负责人
            entity.installLevelRegion = dto.installLevelRegion;//安装区域

            //自动填充
            entity.JSYNComplete = "未结单";
            entity.JFSFWCAZ = dto.JFSFWCAZ;
            entity.XTYNDistributeLeaflets = "是";
            entity.YNPlatform = "否";
            entity.XTYNExamine = "未审核";
            entity.CkCompleteTime = DateTime.Now;
            entity.CkOperator = entity_User.RealName;
            entity.PdCoordinate = entity_User.RealName;
            entity.XTDistributeLeafletsTime = DateTime.Now;

            entity.installLevel = "立即";//安装等级
            entity.installTime = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd HH:mm:ss"));//安装时间

            //油针长宽高
            entity.OilNeedle = dto.OilNeedle_C + "|" + dto.OilNeedle_K + "|" + dto.OilNeedle_G;

            entity.CollectionOrNot = dto.CollectionOrNot;//是否收款
            entity.AmountCollected = dto.AmountCollected;//金额
            entity.UncollectedReason = dto.UncollectedReason;//未收款原因

            //异常登记：第一次异常备注为空时不累加
            entity.AbnormalRegister = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.AbnormalRegister + "  |  " + entity_User.RealName + "\r\n";

            //【安装人】
            entity.InstallersPeople = dto.InstallersPeople;

            #endregion


            #region 计算安装数量是否异常
            var InstallSBNumber = 0;//主表设备数量
            //判断数量是否为异常
            var InstallData = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.InstallID);//查出主表计划数量
            if (InstallData.EquipmentNumber != null)
            {
                //算出设备数量
                if (InstallData.EquipmentNumber.IndexOf(',') != -1)
                {//多个
                    string[] strArr_SBNum = InstallData.EquipmentNumber.Split(",");//配件数量
                    foreach (var item in strArr_SBNum)
                    {
                        InstallSBNumber += Convert.ToInt32(item);
                    }
                }
                else
                {
                    //单个
                    InstallSBNumber = Convert.ToInt32(InstallData.EquipmentNumber);
                }
            }
            var CKSimCarCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == InstallData.Id).Count();
            if (CKSimCarCount > InstallSBNumber)
            {
                InstallData.NumberYNAbnormal = "数量异常";
            }
            else
            {
                InstallData.NumberYNAbnormal = "数量正常";
            }
            #endregion


            //新增常规配件
            if (dto.RegularAccessories != null)
            {
                List<string> IDList = new List<string>();//存放拼接配件id
                string[] strArr_CGPJ = dto.RegularAccessories.Split(",");//配件名称
                string[] strArr_CGPJNum = dto.RegularAccessoriesNumber.Split(",");//配件数量
                                                                                  //进行判断：判断配件表增删改
                for (int i = 0; i < strArr_CGPJ.Count(); i++)
                {
                    //新增配件
                    partsAddDto Dto = new partsAddDto()
                    {
                        PartsName = strArr_CGPJ[i],//配件名称
                        PartsNum = strArr_CGPJNum[i],//配件数量
                        PartsType = "常规配件",//配件类型
                        CKSimInfoID = entity.Id,//配件表关联仓库sim卡表
                        Creator = dto.Updater,//操作人
                    };
                    var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                    entity_parts.Init();

                    IDList.Add(entity_parts.Id);

                    //数据来源：客户管理系统
                    entity_parts.DataSource = DataSourceType.CustomerManage;

                    _context.parts.Add(entity_parts);
                }

                //存到Sim卡表----------------------------------------------------------------
                var InstallCGPJID = "";
                foreach (var item_ID in IDList)
                {
                    InstallCGPJID += item_ID + ",";
                }
                //去尾逗号
                entity.InstallID = dto.InstallID;
                entity.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                entity.RegularAccessories = dto.RegularAccessories;
                entity.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
            }

            //新增摄像头配件
            if (dto.CameraAccessories != null)
            {
                List<string> IDList = new List<string>();//存放拼接配件id
                string[] strArr_SXTPJ = dto.CameraAccessories.Split(",");//配件名称
                string[] strArr_SXTPJNum = dto.CameraAccessoriesNumber.Split(",");//配件数量
                                                                                  //进行判断：判断配件表增删改
                for (int i = 0; i < strArr_SXTPJ.Count(); i++)
                {
                    //新增配件
                    partsAddDto Dto = new partsAddDto()
                    {
                        PartsName = strArr_SXTPJ[i],//配件名称
                        PartsNum = strArr_SXTPJNum[i],//配件数量
                        PartsType = "摄像头配件",//配件类型
                        CKSimInfoID = entity.Id,//配件表关联仓库sim卡表
                        Creator = dto.Updater,//操作人
                    };
                    var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                    entity_parts.Init();

                    IDList.Add(entity_parts.Id);

                    //数据来源：客户管理系统
                    entity_parts.DataSource = DataSourceType.CustomerManage;

                    _context.parts.Add(entity_parts);
                }

                //存到Sim卡表----------------------------------------------------------------
                var InstallSXTPJID = "";
                foreach (var item_ID in IDList)
                {
                    InstallSXTPJID += item_ID + ",";
                }
                //去尾逗号
                entity.InstallID = dto.InstallID;
                entity.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                entity.CameraAccessories = dto.CameraAccessories;
                entity.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
            }

            //新增存储配件
            if (dto.StorageAccessories != null)
            {
                List<string> IDList = new List<string>();//存放拼接配件id
                string[] strArr_CCPJ = dto.StorageAccessories.Split(",");//配件名称
                string[] strArr_CCPJNum = dto.StorageAccessoriesNumber.Split(",");//配件数量
                //进行判断：判断配件表增删改
                for (int i = 0; i < strArr_CCPJ.Count(); i++)
                {
                    //新增配件
                    partsAddDto Dto = new partsAddDto()
                    {
                        PartsName = strArr_CCPJ[i],//配件名称
                        PartsNum = strArr_CCPJNum[i],//配件数量
                        PartsType = "存储配件",//配件类型
                        CKSimInfoID = entity.Id,//配件表关联仓库sim卡表
                        Creator = dto.Updater,//操作人
                    };
                    var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                    entity_parts.Init();

                    IDList.Add(entity_parts.Id);

                    //数据来源：客户管理系统
                    entity_parts.DataSource = DataSourceType.CustomerManage;

                    _context.parts.Add(entity_parts);
                }

                //存到Sim卡表----------------------------------------------------------------
                var InstallCCPJID = "";
                foreach (var item_ID in IDList)
                {
                    InstallCCPJID += item_ID + ",";
                }
                //去尾逗号
                entity.InstallID = dto.InstallID;
                entity.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                entity.StorageAccessories = dto.StorageAccessories;
                entity.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;
            }


            //数据来源：客户管理系统
            entity.DataSource = DataSourceType.CustomerManage;

            //添加到仓库sim卡表
            _context.CKSIMInfo.Add(entity);

            var d = await _context.SaveChangesAsync();

            //提交：成功返回true，否则false
            return Json(d);
        }

        /// <summary>
        /// 新建车辆安装单页面-【结单】
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-F7移动端-新建车辆安装单页面结单")]
        public async Task<IActionResult> UpAddSetOver(CKSIMInfoAddDto dto)
        {
            //当前登录人ID
            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.userId);

            #region 更新仓库车辆Sim卡表
            var entity = _mapper.Map<CKSIMInfoAddDto, CKSIMInfoEntity>(dto);

            entity.Init();

            entity.Creator = entity_User.RealName;//创建人
            entity.CreateDateTime = DateTime.Now;//创建时间

            entity.XMPerson = dto.XMPerson;//项目负责人
            entity.installLevelRegion = dto.installLevelRegion;//安装区域

            entity.JFSFWCAZ = dto.JFSFWCAZ;

            //自动填充
            entity.JSYNComplete = "已结单";
            entity.XTYNDistributeLeaflets = "是";
            entity.YNPlatform = "否";
            entity.XTYNExamine = "未审核";
            entity.CkCompleteTime = DateTime.Now;
            entity.CkOperator = entity_User.RealName;
            entity.PdCoordinate = entity_User.RealName;
            entity.XTDistributeLeafletsTime = DateTime.Now;

            entity.installLevel = "立即";//安装等级
            entity.installTime = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd HH:mm:ss"));//安装时间

            //油针长宽高
            entity.OilNeedle = dto.OilNeedle_C + "|" + dto.OilNeedle_K + "|" + dto.OilNeedle_G;

            entity.CollectionOrNot = dto.CollectionOrNot;//是否收款
            entity.AmountCollected = dto.AmountCollected;//金额
            entity.UncollectedReason = dto.UncollectedReason;//未收款原因

            //异常登记：第一次异常备注为空时不累加
            entity.AbnormalRegister = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.AbnormalRegister + "  |  " + entity_User.RealName + "\r\n";

            //【安装人】
            entity.InstallersPeople = dto.InstallersPeople;

            #endregion

            //结单后，主表安装单的【安装数量+1】
            var EntityInstall = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.InstallID);
            EntityInstall.InstalledQuantity += 1;

            #region--------------------------新增配件表----------------------------

            //新增常规配件
            if (dto.RegularAccessories != null)
            {
                List<string> IDList = new List<string>();//存放拼接配件id
                string[] strArr_CGPJ = dto.RegularAccessories.Split(",");//配件名称
                string[] strArr_CGPJNum = dto.RegularAccessoriesNumber.Split(",");//配件数量
                                                                                  //进行判断：判断配件表增删改
                for (int i = 0; i < strArr_CGPJ.Count(); i++)
                {
                    //新增配件
                    partsAddDto Dto = new partsAddDto()
                    {
                        PartsName = strArr_CGPJ[i],//配件名称
                        PartsNum = strArr_CGPJNum[i],//配件数量
                        PartsType = "常规配件",//配件类型
                        CKSimInfoID = entity.Id,//配件表关联仓库sim卡表
                        Creator = dto.Updater,//操作人
                    };
                    var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                    entity_parts.Init();

                    IDList.Add(entity_parts.Id);

                    //数据来源：客户管理系统
                    entity_parts.DataSource = DataSourceType.CustomerManage;

                    _context.parts.Add(entity_parts);
                }

                //存到Sim卡表----------------------------------------------------------------
                var InstallCGPJID = "";
                foreach (var item_ID in IDList)
                {
                    InstallCGPJID += item_ID + ",";
                }
                //去尾逗号
                entity.InstallID = dto.InstallID;
                entity.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                entity.RegularAccessories = dto.RegularAccessories;
                entity.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
            }

            //新增摄像头配件
            if (dto.CameraAccessories != null)
            {
                List<string> IDList = new List<string>();//存放拼接配件id
                string[] strArr_SXTPJ = dto.CameraAccessories.Split(",");//配件名称
                string[] strArr_SXTPJNum = dto.CameraAccessoriesNumber.Split(",");//配件数量
                                                                                  //进行判断：判断配件表增删改
                for (int i = 0; i < strArr_SXTPJ.Count(); i++)
                {
                    //新增配件
                    partsAddDto Dto = new partsAddDto()
                    {
                        PartsName = strArr_SXTPJ[i],//配件名称
                        PartsNum = strArr_SXTPJNum[i],//配件数量
                        PartsType = "摄像头配件",//配件类型
                        CKSimInfoID = entity.Id,//配件表关联仓库sim卡表
                        Creator = dto.Updater,//操作人
                    };
                    var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                    entity_parts.Init();

                    IDList.Add(entity_parts.Id);

                    //数据来源：客户管理系统
                    entity_parts.DataSource = DataSourceType.CustomerManage;

                    _context.parts.Add(entity_parts);
                }

                //存到Sim卡表----------------------------------------------------------------
                var InstallSXTPJID = "";
                foreach (var item_ID in IDList)
                {
                    InstallSXTPJID += item_ID + ",";
                }
                //去尾逗号
                entity.InstallID = dto.InstallID;
                entity.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                entity.CameraAccessories = dto.CameraAccessories;
                entity.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
            }

            //新增存储配件
            if (dto.StorageAccessories != null)
            {
                List<string> IDList = new List<string>();//存放拼接配件id
                string[] strArr_CCPJ = dto.StorageAccessories.Split(",");//配件名称
                string[] strArr_CCPJNum = dto.StorageAccessoriesNumber.Split(",");//配件数量
                //进行判断：判断配件表增删改
                for (int i = 0; i < strArr_CCPJ.Count(); i++)
                {
                    //新增配件
                    partsAddDto Dto = new partsAddDto()
                    {
                        PartsName = strArr_CCPJ[i],//配件名称
                        PartsNum = strArr_CCPJNum[i],//配件数量
                        PartsType = "存储配件",//配件类型
                        CKSimInfoID = entity.Id,//配件表关联仓库sim卡表
                        Creator = dto.Updater,//操作人
                    };
                    var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                    entity_parts.Init();

                    IDList.Add(entity_parts.Id);

                    //数据来源：客户管理系统
                    entity_parts.DataSource = DataSourceType.CustomerManage;

                    _context.parts.Add(entity_parts);
                }

                //存到Sim卡表----------------------------------------------------------------
                var InstallCCPJID = "";
                foreach (var item_ID in IDList)
                {
                    InstallCCPJID += item_ID + ",";
                }
                //去尾逗号
                entity.InstallID = dto.InstallID;
                entity.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                entity.StorageAccessories = dto.StorageAccessories;
                entity.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;
            }
            #endregion

            //数据来源：客户管理系统
            entity.DataSource = DataSourceType.CustomerManage;

            //添加到仓库sim卡表
            _context.CKSIMInfo.Add(entity);
            /*对于技服在现场加装车辆并结单的情况，则先进行“安装车辆”添加到仓库sim卡表，再进行安装数量判断，
             否则会出现“已安装车辆”大于 设备数量/计划安装数，安装数量正常的情况（2020/3/28 lxw注释）*/

            #region 计算安装数量是否异常
            var InstallSBNumber = 0;//主表设备数量
                                    //判断数量是否为异常
            var InstallData = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.InstallID);//查出主表计划数量
            if (InstallData.EquipmentNumber != null)
            {
                //算出设备数量
                if (InstallData.EquipmentNumber.IndexOf(',') != -1)
                {//多个
                    string[] strArr_SBNum = InstallData.EquipmentNumber.Split(",");//配件数量
                    foreach (var item in strArr_SBNum)
                    {
                        InstallSBNumber += Convert.ToInt32(item);
                    }
                }
                else
                {
                    //单个
                    InstallSBNumber = Convert.ToInt32(InstallData.EquipmentNumber);
                }
            }
            else//如果是“对接”安装模式，则没有设备数量，以计划安装数为判断依据（lxw修改2022/3/28）
            {
                InstallSBNumber = InstallData.PlanInstalledQuantity;
            }
            var CKSimCarCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == InstallData.Id).Count();
            if (CKSimCarCount > InstallSBNumber)
            {
                InstallData.NumberYNAbnormal = "数量异常";
            }
            else
            {
                InstallData.NumberYNAbnormal = "数量正常";
            }
            #endregion

            var z = await _context.SaveChangesAsync();

            return Json(z);
        }


        #endregion

        #region---F7移动端：【当天【已结单】安装单】模块---

        /// <summary>
        /// 安装单-获得当天【已结单】安装单数量
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得已结单任务数量")]
        public async Task<IActionResult> GetInstallStatement(string Time_, string UserID)
        {
            var JIEDAN = 0;//已结单

            //维护单技服负责人
            var UserData = await _context.Users.Where(y => !y.IsDeleted && y.Id == UserID).FirstOrDefaultAsync().ConfigureAwait(false);//当前登录人
            var realName = UserData.RealName; //当前登录人真实姓名
            var installList = await _context.Install.Where(x => !x.IsDeleted).ToListAsync();
            var cksimInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted).ToListAsync();

            //进行判断(超级管理员可以看到所有信息，其他用户只可看到与自己关联的安装单车辆)
            if (realName == "超级管理员")
            {
                JIEDAN = (from i in installList
                          join c in cksimInfoList on i.Id equals c.InstallID
                          where c.installTime == Convert.ToDateTime(Time_) && c.JSYNComplete == "已结单"
                          select new
                          {
                              c.InstallID
                          }).Count();
            }
            else
            {
                //其他用户看到与自己关联的信息
                JIEDAN = (from i in installList
                          join c in cksimInfoList on i.Id equals c.InstallID
                          where c.installTime == Convert.ToDateTime(Time_) && c.JSYNComplete == "已结单" && (c.XMPerson == realName || (c.TechnicalService != null && c.TechnicalService.Contains(realName)))
                          select new
                          {
                              c.InstallID
                          }).Count();
            }

            return Json(JIEDAN);
        }

        /// <summary>
        /// 安装结单-根据客户安装单分组列表
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得客户分组安装已结单列表")]
        public async Task<IActionResult> GetInstallStatementList(string Sameday, string UserID)
        {
            //将时间戳转换为日期
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(Sameday + "0000000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime Time_ = dtStart.Add(toNow);

            //当前用户
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);

            List<AppInstallListDto> CostName = new List<AppInstallListDto>();

            if (UserData.FirstOrDefault().RealName == "超级管理员")
            {
                //先将仓库表进行主表ID分组，查出有多少个主表ID
                //var CKSIMInfoGroupBy = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.installLevel == Installlevel && y.installTime == Convert.ToDateTime(Time_)).ToList();
                var CKSIMInfoGroupBy = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.JSYNComplete == "已结单" && y.installTime == Convert.ToDateTime(Time_)).ToList();

                var GroupData = CKSIMInfoGroupBy.GroupBy(x => x.InstallID);
                //循环查找主表ID
                foreach (var item in GroupData)
                {
                    //通过子表查询安装主表
                    var InstallList = _context.Install.Where(y => !y.IsDeleted && y.Id == item.FirstOrDefault().InstallID).ToList();
                    //循环安装主表
                    foreach (var item_ in InstallList)
                    {
                        //拼接安装主表的客户名称与所带的仓库车辆数(这里以客户区分，可能同一个客户名称，但是下两个单，所带的sim卡车辆数不同)
                        var CKSimCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == item_.Id && x.JFSFWCAZ == "已完成" && x.JSYNComplete == "已结单" && x.installTime == Convert.ToDateTime(Time_)).ToList();

                        //创建主表DTO
                        AppInstallListDto InstallDto = new AppInstallListDto();
                        //创建子表DTO
                        List<AppCKSIMInfoDto> CKSIMInfoList = new List<AppCKSIMInfoDto>();
                        //创建主表配件DTO
                        List<AppPartstDto> PartstList = new List<AppPartstDto>();

                        //---------组装主子表进行集合显示----------
                        InstallDto.CostomerNameAndCount = item_.Costomerunit + "(" + CKSimCount.Count() + ")";//单位+车数量
                        InstallDto.CostomerName = item_.CostomerName;//客户名称
                        InstallDto.ContactsPhone = item_.ContactTel;//联系人电话

                        foreach (var item_CKSim in CKSimCount.OrderBy(x => x.installTime))
                        {
                            var bs = "";//用来辨识车辆的安装情况
                            if (item_CKSim.JFSFWCAZ == "已完成" && item_CKSim.JSYNComplete == "已结单")
                            {
                                bs = "(已结单)";
                            }


                            //往子集中add车辆
                            AppCKSIMInfoDto CKDto = new AppCKSIMInfoDto();
                            CKDto.Id = item_CKSim.Id;
                            CKDto.installTimestring = Convert.ToDateTime(item_CKSim.installTime).ToString("yyyy-MM-dd");//安装时间
                            CKDto.CarNum = item_CKSim.CarNum + bs;
                            CKDto.XTYNExamine = item_CKSim.XTYNExamine;
                            if (item_CKSim.XTYNExamine == "已审核")
                            {
                                CKDto.XTYNExamineBiaoshi = true;
                            }
                            else
                            {
                                CKDto.XTYNExamineBiaoshi = false;
                            }
                            CKSIMInfoList.Add(CKDto);

                            InstallDto.AppCKSIMInfoList = CKSIMInfoList;
                        }

                        //add主表配件
                        var partsList = _context.parts.Where(x => !x.IsDeleted && x.InstallID == item_.Id).ToList().GroupBy(x => x.PartsName);

                        foreach (var item_Parts in partsList.OrderBy(z => z.FirstOrDefault().PartsNum))
                        {
                            AppPartstDto PartsDto = new AppPartstDto();
                            PartsDto.id = item_Parts.FirstOrDefault().Id;
                            PartsDto.PartsName = item_Parts.FirstOrDefault().PartsName;
                            PartsDto.PartsNum = item_Parts.FirstOrDefault().PartsNum;
                            PartstList.Add(PartsDto);

                            InstallDto.AppPartstList = PartstList;
                        }

                        //add主子表形式结构集合
                        CostName.Add(InstallDto);
                    }

                }

            }
            else
            {
                //【当前用户不为管理员时，只查询与自己关联的单子】
                //先将仓库表进行主表ID分组，查出有多少个主表ID
                //var CKSIMInfoGroupBy = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.installLevel == Installlevel && y.installTime == Convert.ToDateTime(Time_) && (y.XMPerson == UserData.FirstOrDefault().RealName || y.TechnicalService.Contains(UserData.FirstOrDefault().RealName))).ToList();
                var CKSIMInfoGroupBy = _context.CKSIMInfo.Where(y => !y.IsDeleted && y.installTime == Convert.ToDateTime(Time_) && (y.XMPerson == UserData.FirstOrDefault().RealName || y.TechnicalService.Contains(UserData.FirstOrDefault().RealName)) && y.JSYNComplete == "已结单").ToList();

                var GroupData = CKSIMInfoGroupBy.GroupBy(x => x.InstallID);
                //循环查找主表ID
                foreach (var item in GroupData)
                {
                    //通过子表查询安装主表
                    var InstallList = _context.Install.Where(y => !y.IsDeleted && y.Id == item.FirstOrDefault().InstallID).ToList();
                    //循环安装主表
                    foreach (var item_ in InstallList)
                    {
                        //拼接安装主表的客户名称与所带的仓库车辆数(这里以客户区分，可能同一个客户名称，但是下两个单，所带的sim卡车辆数不同)
                        var CKSimCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == item_.Id && x.installTime == Convert.ToDateTime(Time_) && (x.XMPerson == UserData.FirstOrDefault().RealName || x.TechnicalService.Contains(UserData.FirstOrDefault().RealName)) && x.JSYNComplete == "已结单").ToList();

                        //创建主表DTO
                        AppInstallListDto InstallDto = new AppInstallListDto();
                        //创建子表DTO
                        List<AppCKSIMInfoDto> CKSIMInfoList = new List<AppCKSIMInfoDto>();
                        //创建主表配件DTO
                        List<AppPartstDto> PartstList = new List<AppPartstDto>();

                        //---------组装主子表进行集合显示----------
                        InstallDto.CostomerNameAndCount = item_.Costomerunit + "(" + CKSimCount.Count() + ")";//单位+车数量
                        InstallDto.CostomerName = item_.CostomerName;//客户名称
                        InstallDto.ContactsPhone = item_.ContactTel;//联系人电话

                        foreach (var item_CKSim in CKSimCount.OrderBy(x => x.installTime))
                        {
                            var bs = "";//用来辨识车辆的安装情况
                            if (item_CKSim.JFSFWCAZ == "已完成" && item_CKSim.JSYNComplete == "已结单")
                            {
                                bs = "(已结单)";
                            }

                            //往子集中add车辆
                            AppCKSIMInfoDto CKDto = new AppCKSIMInfoDto();
                            CKDto.Id = item_CKSim.Id;
                            CKDto.installTimestring = Convert.ToDateTime(item_CKSim.installTime).ToString("yyyy-MM-dd");//安装时间
                            CKDto.CarNum = item_CKSim.CarNum + bs;
                            CKDto.XTYNExamine = item_CKSim.XTYNExamine;
                            if (item_CKSim.XTYNExamine == "已审核")
                            {
                                CKDto.XTYNExamineBiaoshi = true;
                            }
                            else
                            {
                                CKDto.XTYNExamineBiaoshi = false;
                            }
                            CKSIMInfoList.Add(CKDto);

                            InstallDto.AppCKSIMInfoList = CKSIMInfoList;
                        }

                        //add主表配件
                        var partsList = _context.parts.Where(x => !x.IsDeleted && x.InstallID == item_.Id).OrderBy(z => z.PartsName).ToList();
                        foreach (var item_Parts in partsList)
                        {
                            AppPartstDto PartsDto = new AppPartstDto();
                            PartsDto.id = item_Parts.Id;
                            PartsDto.PartsName = item_Parts.PartsName;
                            PartsDto.PartsNum = item_Parts.PartsNum;
                            PartstList.Add(PartsDto);

                            InstallDto.AppPartstList = PartstList;
                        }


                        //add主子表形式结构集合
                        CostName.Add(InstallDto);
                    }

                }


            }

            return Json(CostName);
        }

        /// <summary>
        /// 安装结单详情页面-根据id仓库Sim车辆信息
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据id获取结单车辆信息")]
        public async Task<IActionResult> GetID_CKSIMInfoStatement(string userid, string id)
        {
            var User = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);

            //根据id查询仓库Sim表
            var dto = await _cksiminfoService.FindAsync(id);

            //现场要求、注意事项读取任务单主表数据
            var InstallDto = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.InstallID);

            dto.SiteRequirements = InstallDto.SiteRequirements;//现场要求
            dto.MattersNeedingAttention = InstallDto.Attention;//注意事项
            dto.InstallID = InstallDto.Id;//新装主表id

            dto.CustomerPayment = InstallDto.CustomerPayment;
            

            //dto.CarFleet = InstallDto.SubjectionMotorcade;//车队

            //判断当前登录人是否与项目负责人相等
            if (User.RealName == dto.XMPerson || User.LoginName == "admin")
            {
                dto.XMPersonBiaoshi = true;
            }
            else
            {
                dto.XMPersonBiaoshi = false;
            }

            return Json(dto);
        }

        /// <summary>
        /// 【结单未审核】安装详情页面-保存
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-F7移动端-结单未审核安装详情页面")]
        public async Task<IActionResult> UpdataSHCKSimInfo(CKSIMInfoUpdateDto dto)
        {
            //当前登录人ID
            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.userId);
            #region 更新仓库车辆Sim卡表
            //根据id查询维护单
            var Entity_CKSIMInfo = await _context.CKSIMInfo.FirstOrDefaultAsync(m => m.Id == dto.Id);

            Entity_CKSIMInfo.Updater = entity_User.RealName;//操作人
            Entity_CKSIMInfo.UpdateTime = DateTime.Now;//更新时间

            Entity_CKSIMInfo.UsedCar = dto.UsedCar;//旧车牌
            Entity_CKSIMInfo.CarNum = dto.CarNum;
            Entity_CKSIMInfo.EquipmentID = dto.EquipmentID;
            Entity_CKSIMInfo.SimNumber = dto.SimNumber;
            Entity_CKSIMInfo.FrameNumber = dto.FrameNumber;
            //Entity_CKSIMInfo.CarFleet = dto.CarFleet;

            Entity_CKSIMInfo.SiteRequirements = dto.SiteRequirements;
            Entity_CKSIMInfo.MattersNeedingAttention = dto.MattersNeedingAttention;


            Entity_CKSIMInfo.CKSimEquipment = dto.CKSimEquipment;
            Entity_CKSIMInfo.CKSimEquipmentNumber = dto.CKSimEquipmentNumber;
            Entity_CKSIMInfo.EquipmentModel = dto.EquipmentModel;
            Entity_CKSIMInfo.GpsDeviceMode = dto.GpsDeviceMode;//卫星定位装置模式

            //常规配件
            Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
            Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
            //摄像头配件
            Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
            Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
            //存储配件
            Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
            Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;


            //油针长宽高
            Entity_CKSIMInfo.OilNeedle = dto.OilNeedle_C + "|" + dto.OilNeedle_K + "|" + dto.OilNeedle_G;

            //技服备注
            Entity_CKSIMInfo.JFRemarks = dto.JFRemarks;

            //【安装人】
            Entity_CKSIMInfo.InstallersPeople = dto.InstallersPeople;

            Entity_CKSIMInfo.CollectionOrNot = dto.CollectionOrNot;//是否收款
            if (Entity_CKSIMInfo.CollectionOrNot == "是")
            {
                Entity_CKSIMInfo.AmountCollected = dto.AmountCollected;//金额 
                Entity_CKSIMInfo.UncollectedReason = null;//未收款原因
            }
            else
            {
                Entity_CKSIMInfo.AmountCollected = null;//金额
                Entity_CKSIMInfo.UncollectedReason = dto.UncollectedReason;//未收款原因
            }

            #endregion


            #region 计算安装数量是否异常
            var InstallSBNumber = 0;//主表设备数量
            //判断数量是否为异常
            var InstallData = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.InstallID);//查出主表计划数量
            //算出设备数量
            if (InstallData.EquipmentNumber != null)
            {
                if (InstallData.EquipmentNumber.IndexOf(',') != -1)
                {//多个
                    string[] strArr_SBNum = InstallData.EquipmentNumber.Split(",");//配件数量
                    foreach (var item in strArr_SBNum)
                    {
                        InstallSBNumber += Convert.ToInt32(item);
                    }
                }
                else
                {
                    //单个
                    InstallSBNumber = Convert.ToInt32(InstallData.EquipmentNumber);
                }
            }
            var CKSimCarCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == InstallData.Id).Count();
            if (CKSimCarCount > InstallSBNumber)
            {
                InstallData.NumberYNAbnormal = "数量异常";
            }
            else
            {
                InstallData.NumberYNAbnormal = "数量正常";
            }
            #endregion


            #region--------------------------更新配件表----------------------------
            //常规配件
            if (dto.RegularAccessoriesID != null)
            {
                //存放不删除的配件id
                List<string> IDList = new List<string>();

                //查出所有的常规配件
                var AllSelecctCGPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "常规配件").ToList();

                //判断单个配件或多个配件
                //多个
                if (dto.RegularAccessories.IndexOf(',') != -1)
                {
                    string[] strArr_CGPJID = dto.RegularAccessoriesID.Split(",");//配件id
                    string[] strArr_CGPJ = dto.RegularAccessories.Split(",");//配件名称
                    string[] strArr_CGPJNum = dto.RegularAccessoriesNumber.Split(",");//配件数量
                    //进行判断：判断配件表增删改
                    for (int i = 0; i < strArr_CGPJID.Count(); i++)
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_CGPJID[i]);

                        //更新配件
                        if (SelectParts != null)
                        {
                            SelectParts.PartsName = strArr_CGPJ[i];//配件名称
                            SelectParts.PartsNum = strArr_CGPJNum[i];//配件数量
                            SelectParts.Updater = dto.Updater;//操作人
                            SelectParts.UpdateTime = DateTime.Now;//更新的时间


                            IDList.Add(SelectParts.Id);
                        }
                        //新增配件
                        else if (strArr_CGPJID[i] == "")
                        {
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_CGPJ[i],//配件名称
                                PartsNum = strArr_CGPJNum[i],//配件数量
                                PartsType = "常规配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//操作人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctCGPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallCGPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallCGPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
                    Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
                }
                //单个
                else
                {
                    //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                    var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.RegularAccessoriesID);

                    if (SelectParts != null)
                    {//更新配件
                        SelectParts.PartsName = dto.RegularAccessories;//配件名称
                        SelectParts.PartsNum = dto.RegularAccessoriesNumber;//配件数量
                        SelectParts.Updater = dto.Updater;//更新人
                        SelectParts.UpdateTime = DateTime.Now;//更新的时间


                        IDList.Add(SelectParts.Id);
                    }
                    else if (dto.RegularAccessoriesID == "")
                    {//新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.RegularAccessories,//配件名称
                            PartsNum = dto.RegularAccessoriesNumber,//配件数量
                            PartsType = "常规配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        IDList.Add(entity_parts.Id);

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctCGPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallCGPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallCGPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
                    Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;

                }



            }
            else
            {
                //当常规配件id为空，配件名不为空时，为新增
                if (dto.RegularAccessories != null)
                {
                    //存放拼接id
                    List<string> IDList = new List<string>();

                    if (dto.RegularAccessories.IndexOf(',') != -1)
                    {
                        string[] strArr_CGPJ = dto.RegularAccessories.Split(",");//配件名称
                        string[] strArr_CGPJNum = dto.RegularAccessoriesNumber.Split(",");//配件数量
                        //多个新增配件
                        for (int i = 0; i < strArr_CGPJ.Count(); i++)
                        {
                            //新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_CGPJ[i],//配件名称
                                PartsNum = strArr_CGPJNum[i],//配件数量
                                PartsType = "常规配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }

                        //存到主表
                        var InstallCGPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallCGPJID += item_ID + ",";
                        }
                        //去尾逗号
                        Entity_CKSIMInfo.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                        Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
                        Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;

                    }
                    else
                    {
                        //单个新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.RegularAccessories,//配件名称
                            PartsNum = dto.RegularAccessoriesNumber,//配件数量
                            PartsType = "常规配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);

                        //存到主表
                        Entity_CKSIMInfo.RegularAccessoriesID = entity_parts.Id;
                        Entity_CKSIMInfo.RegularAccessories = dto.RegularAccessories;
                        Entity_CKSIMInfo.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
                    }
                }
                else
                {
                    //当无配件时
                    //更新主表
                    Entity_CKSIMInfo.RegularAccessoriesID = "";//常规配件ID
                    Entity_CKSIMInfo.RegularAccessories = null;//常规配件名称
                    Entity_CKSIMInfo.RegularAccessoriesNumber = null;//常规配件数量

                    //查出所有的常规配件
                    var AllSelecctCGPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "常规配件").ToList();

                    //循环删除
                    foreach (var item in AllSelecctCGPJ)
                    {
                        //删除
                        var entities = _context.parts.Attach(item);
                        //Remove()起到了标记当前对象为删除状态，可以删除
                        _context.parts.Remove(item);
                    }
                }
            }

            //摄像头配件
            if (dto.CameraAccessoriesID != null)
            {
                //存放不删除的配件id
                List<string> IDList = new List<string>();

                //查出所有的设备
                var AllSelecctSXTPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "摄像头配件").ToList();

                //判断单个配件或多个配件
                //多个
                if (dto.CameraAccessories.IndexOf(',') != -1)
                {
                    string[] strArr_SXTPJID = dto.CameraAccessoriesID.Split(",");//配件id
                    string[] strArr_SXTPJ = dto.CameraAccessories.Split(",");//配件名称
                    string[] strArr_SXTPJNum = dto.CameraAccessoriesNumber.Split(",");//配件数量

                    //进行判断：判断配件表增删改
                    for (int i = 0; i < strArr_SXTPJID.Count(); i++)
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_SXTPJID[i]);

                        if (SelectParts != null)
                        {//更新配件
                            SelectParts.PartsName = strArr_SXTPJ[i];//配件名称
                            SelectParts.PartsNum = strArr_SXTPJNum[i];//配件数量
                            SelectParts.Updater = dto.Updater;//更新人
                            SelectParts.UpdateTime = DateTime.Now;//更新的时间

                            IDList.Add(SelectParts.Id);
                        }
                        else if (strArr_SXTPJID[i] == "")
                        {//新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_SXTPJ[i],//配件名称
                                PartsNum = strArr_SXTPJNum[i],//配件数量
                                PartsType = "摄像头配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctSXTPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallSXTPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallSXTPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
                    Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;

                }
                //单个
                else
                {
                    //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                    var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.CameraAccessoriesID);

                    if (SelectParts != null)
                    {//更新配件
                        SelectParts.PartsName = dto.CameraAccessories;//配件名称
                        SelectParts.PartsNum = dto.CameraAccessoriesNumber;//配件数量
                        SelectParts.Updater = dto.Updater;//更新人
                        SelectParts.UpdateTime = DateTime.Now;//更新的时间

                        IDList.Add(SelectParts.Id);
                    }
                    else if (dto.CameraAccessoriesID == "")
                    {//新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.CameraAccessories,//配件名称
                            PartsNum = dto.CameraAccessoriesNumber,//配件数量
                            PartsType = "摄像头配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        IDList.Add(entity_parts.Id);

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctSXTPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallSXTPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallSXTPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
                    Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
                }
            }
            else
            {
                //当常规配件id为空，配件名不为空时，为新增
                if (dto.CameraAccessories != null)
                {
                    //存放拼接id
                    List<string> IDList = new List<string>();

                    if (dto.CameraAccessories.IndexOf(',') != -1)
                    {
                        string[] strArr_SXTPJ = dto.CameraAccessories.Split(",");//配件名称
                        string[] strArr_SXTPJNum = dto.CameraAccessoriesNumber.Split(",");//配件数量
                        //多个新增配件
                        for (int i = 0; i < strArr_SXTPJ.Count(); i++)
                        {
                            //新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_SXTPJ[i],//配件名称
                                PartsNum = strArr_SXTPJNum[i],//配件数量
                                PartsType = "摄像头配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }

                        //存到主表
                        var InstallSXTPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallSXTPJID += item_ID + ",";
                        }
                        //去尾逗号
                        Entity_CKSIMInfo.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                        Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
                        Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;

                    }
                    else
                    {
                        //单个新增配件
                        //新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.CameraAccessories,//配件名称
                            PartsNum = dto.CameraAccessoriesNumber,//配件数量
                            PartsType = "摄像头配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);

                        //存到主表
                        Entity_CKSIMInfo.CameraAccessoriesID = entity_parts.Id;
                        Entity_CKSIMInfo.CameraAccessories = dto.CameraAccessories;
                        Entity_CKSIMInfo.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
                    }
                }
                else
                {
                    //当无配件时
                    //更新主表
                    Entity_CKSIMInfo.CameraAccessoriesID = "";//摄像头配件ID
                    Entity_CKSIMInfo.CameraAccessories = null;//摄像头配件名称
                    Entity_CKSIMInfo.CameraAccessoriesNumber = null;//摄像头配件数量

                    //查出所有的摄像头配件
                    var AllSelecctSXTPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "摄像头配件").ToList();

                    //循环删除
                    foreach (var item in AllSelecctSXTPJ)
                    {
                        //删除
                        var entities = _context.parts.Attach(item);
                        //Remove()起到了标记当前对象为删除状态，可以删除
                        _context.parts.Remove(item);
                    }
                }
            }

            //存储配件
            if (dto.StorageAccessoriesID != null)
            {
                //存放不删除的配件id
                List<string> IDList = new List<string>();

                //查出所有的设备
                var AllSelecctCCPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "存储配件").ToList();

                //判断单个配件或多个配件
                //多个
                if (dto.StorageAccessories.IndexOf(',') != -1)
                {
                    string[] strArr_CCPJID = dto.StorageAccessoriesID.Split(",");//配件id
                    string[] strArr_CCPJ = dto.StorageAccessories.Split(",");//配件名称
                    string[] strArr_CCPJNum = dto.StorageAccessoriesNumber.Split(",");//配件数量

                    //进行判断：判断配件表增删改
                    for (int i = 0; i < strArr_CCPJID.Count(); i++)
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_CCPJID[i]);

                        if (SelectParts != null)
                        {//更新配件
                            SelectParts.PartsName = strArr_CCPJ[i];//配件名称
                            SelectParts.PartsNum = strArr_CCPJNum[i];//配件数量
                            SelectParts.Updater = dto.Updater;//更新人
                            SelectParts.UpdateTime = DateTime.Now;//更新的时间

                            IDList.Add(SelectParts.Id);
                        }
                        else if (strArr_CCPJID[i] == "")
                        {//新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_CCPJ[i],//配件名称
                                PartsNum = strArr_CCPJNum[i],//配件数量
                                PartsType = "存储配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctCCPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallCCPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallCCPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
                    Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;

                }
                //单个
                else
                {
                    //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                    var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.StorageAccessoriesID);

                    if (SelectParts != null)
                    {//更新配件
                        SelectParts.PartsName = dto.StorageAccessories;//配件名称
                        SelectParts.PartsNum = dto.StorageAccessoriesNumber;//配件数量
                        SelectParts.Updater = dto.Updater;//更新人
                        SelectParts.UpdateTime = DateTime.Now;//更新的时间

                        IDList.Add(SelectParts.Id);
                    }
                    else if (dto.StorageAccessoriesID == "")
                    {//新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.StorageAccessories,//配件名称
                            PartsNum = dto.StorageAccessoriesNumber,//配件数量
                            PartsType = "存储配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        IDList.Add(entity_parts.Id);

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);
                    }

                    //字典进行比较删除
                    //创建一个字典，作为容器
                    Dictionary<string, string> dic = new Dictionary<string, string>();
                    foreach (var item in IDList)
                    {
                        //往容器内加要去作为对比的数据
                        dic.Add(item, item);
                    }
                    foreach (var item_ in AllSelecctCCPJ)
                    {
                        //对比的key去对比整个集合,不相等的删除
                        if (!dic.ContainsKey(item_.Id))
                        {
                            //删除
                            var entities = _context.parts.Attach(item_);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item_);
                        }
                    }

                    //存到主表
                    var InstallCCPJID = "";
                    foreach (var item_ID in IDList)
                    {
                        InstallCCPJID += item_ID + ",";
                    }
                    //去尾逗号
                    Entity_CKSIMInfo.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                    Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
                    Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;
                }
            }
            else
            {
                //当存储配件id为空，配件名不为空时，为新增
                if (dto.StorageAccessories != null)
                {
                    //存放拼接id
                    List<string> IDList = new List<string>();

                    if (dto.StorageAccessories.IndexOf(',') != -1)
                    {
                        string[] strArr_CCPJ = dto.StorageAccessories.Split(",");//配件名称
                        string[] strArr_CCPJNum = dto.StorageAccessoriesNumber.Split(",");//配件数量
                        //多个新增配件
                        for (int i = 0; i < strArr_CCPJ.Count(); i++)
                        {
                            //新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = strArr_CCPJ[i],//配件名称
                                PartsNum = strArr_CCPJNum[i],//配件数量
                                PartsType = "存储配件",//配件类型
                                CKSimInfoID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：客户管理系统
                            entity_parts.DataSource = DataSourceType.CustomerManage;

                            _context.parts.Add(entity_parts);
                        }

                        //存到主表
                        var InstallCCPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallCCPJID += item_ID + ",";
                        }
                        //去尾逗号
                        Entity_CKSIMInfo.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                        Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
                        Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;

                    }
                    else
                    {
                        //单个新增配件
                        //新增配件
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = dto.StorageAccessories,//配件名称
                            PartsNum = dto.StorageAccessoriesNumber,//配件数量
                            PartsType = "存储配件",//配件类型
                            CKSimInfoID = dto.Id,//新装表关联主表ID
                            Creator = dto.Updater,//更新人
                        };
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：客户管理系统
                        entity_parts.DataSource = DataSourceType.CustomerManage;

                        _context.parts.Add(entity_parts);

                        //存到主表
                        Entity_CKSIMInfo.StorageAccessoriesID = entity_parts.Id;
                        Entity_CKSIMInfo.StorageAccessories = dto.StorageAccessories;
                        Entity_CKSIMInfo.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;
                    }
                }
                else
                {
                    //当无配件时
                    //更新主表
                    Entity_CKSIMInfo.StorageAccessoriesID = "";//存储配件ID
                    Entity_CKSIMInfo.StorageAccessories = null;//存储配件名称
                    Entity_CKSIMInfo.StorageAccessoriesNumber = null;//存储配件数量

                    //查出所有的存储配件
                    var AllSelecctCCPJ = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == dto.Id && x.PartsType == "存储配件").ToList();

                    //循环删除
                    foreach (var item in AllSelecctCCPJ)
                    {
                        //删除
                        var entities = _context.parts.Attach(item);
                        //Remove()起到了标记当前对象为删除状态，可以删除
                        _context.parts.Remove(item);
                    }
                }
            }

            #endregion


            var d = await _context.SaveChangesAsync();

            //提交：成功返回true，否则false
            return Json(d);
        }


        #endregion

        #region---F7移动端：【历史安装单】模块---

        /// <summary>
        /// 查询时间段内历史安装单列表
        /// </summary>
        /// <param name="UserID">用户ID</param>
        /// <param name="timeStart">开始时间</param>
        /// <param name="timeEnd">结束时间</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> GetHistoryInstallList(string UserID, string timeStart, string timeEnd)
        {

            //维护单技服负责人
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);//当前登录人

            var query = _context.CKSIMInfo.Where(u => !u.IsDeleted && u.JSYNComplete == "已结单");
            //获取当前时间
            DateTime newDate = DateTime.Now;

            List<AppInstallListDto> CostName = new List<AppInstallListDto>();

            //判断管理员权限
            if (UserData.FirstOrDefault().RealName == "超级管理员")
            {

            }
            else
            {
                query = _context.CKSIMInfo.Where(u => !u.IsDeleted && (u.XMPerson == UserData.FirstOrDefault().RealName || u.TechnicalService.Contains(UserData.FirstOrDefault().RealName)));
            }

            //当维护日期不为空时

            if (timeStart != "null" && timeEnd != "null")
            {
                DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
                long lTime = long.Parse(timeStart + "0000000");
                TimeSpan toNow = new TimeSpan(lTime);
                DateTime targetDt_Start = dtStart.Add(toNow);

                query = query.Where(x => x.JFCompleteTime >= Convert.ToDateTime(targetDt_Start));
            }
            else if (timeStart != "null")
            {
                DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
                long lTime = long.Parse(timeStart + "0000000");
                TimeSpan toNow = new TimeSpan(lTime);
                DateTime targetDt_Start = dtStart.Add(toNow);

                query = query.Where(x => x.JFCompleteTime == Convert.ToDateTime(targetDt_Start));
            }
            else
            {
                newDate = newDate.AddDays(-3);//前3天
                query = query.Where(x => x.JFCompleteTime >= Convert.ToDateTime(newDate));
            }
            if (timeEnd != "null")
            {
                DateTime dtStart_ = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
                long lTime_ = long.Parse(timeEnd + "0000000");
                TimeSpan toNow_ = new TimeSpan(lTime_);
                DateTime targetDt_End = dtStart_.Add(toNow_);

                query = query.Where(x => x.JFCompleteTime <= Convert.ToDateTime(targetDt_End));
            }

            List<CKSIMInfoEntity> CKSIMInfoGroupBy = query.ToList();
            var GroupData = CKSIMInfoGroupBy.GroupBy(x => x.InstallID);

            foreach (var item in GroupData)
            {
                //通过子表查询安装主表
                var InstallList = _context.Install.Where(y => !y.IsDeleted && y.Id == item.FirstOrDefault().InstallID).ToList();
                //循环安装主表
                foreach (var item_ in InstallList)
                {
                    //创建主表DTO
                    AppInstallListDto InstallDto = new AppInstallListDto();
                    //创建子表DTO
                    List<AppCKSIMInfoDto> CKSIMInfoList = new List<AppCKSIMInfoDto>();
                    var cksiminfoCount = query.Where(x => x.InstallID == item_.Id).ToList();
                    //---------组装主子表进行集合显示----------
                    InstallDto.Id = item_.Id;//主表id
                    InstallDto.CostomerNameAndCount = item_.Costomerunit + "(" + cksiminfoCount.Count() + ")";//单位+车数量
                    foreach (var item_CKSim in cksiminfoCount.OrderBy(x => x.JFCompleteTime))
                    {

                        //往子集中add车辆
                        AppCKSIMInfoDto CKDto = new AppCKSIMInfoDto();
                        CKDto.Id = item_CKSim.Id;
                        CKDto.installTimestring = Convert.ToDateTime(item_CKSim.JFCompleteTime).ToString("yyyy-MM-dd");//安装时间
                        CKDto.CarNum = item_CKSim.CarNum;
                        CKSIMInfoList.Add(CKDto);

                        InstallDto.AppCKSIMInfoList = CKSIMInfoList;
                    }
                    //add主子表形式结构集合
                    CostName.Add(InstallDto);

                }

            }
            var costNameOrder = CostName.OrderBy(x => x.CostomerNameAndCount);

            return Json(costNameOrder);
        }

        /// <summary>
        /// 查询时间段内历史安装总车辆数
        /// </summary>
        /// <param name="UserID">用户ID</param>
        /// <param name="timeStart">开始时间</param>
        /// <param name="timeEnd">结束时间</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> GetHistoryInstallByTime(string UserID, string timeStart, string timeEnd)
        {
            int count = 0;//总车辆数
            //维护单技服负责人
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);//当前登录人

            IQueryable<CKSIMInfoEntity> query = null;
            //获取当前时间
            DateTime newDate = DateTime.Now;
            //判断管理员权限
            if (UserData.FirstOrDefault().RealName == "超级管理员")
            {
                query = from c in _context.CKSIMInfo
                        join i in _context.Install on c.InstallID equals i.Id
                        where !c.IsDeleted && !i.IsDeleted && c.JSYNComplete == "已结单"
                        select c;
            }
            else
            {
                query = from c in _context.CKSIMInfo
                        join i in _context.Install on c.InstallID equals i.Id
                        where !c.IsDeleted && !i.IsDeleted && c.JSYNComplete == "已结单" && (c.XMPerson == UserData.FirstOrDefault().RealName || c.TechnicalService.Contains(UserData.FirstOrDefault().RealName))
                        select c;
            }

            //当维护日期不为空时

            if (timeStart != "null" && timeEnd != "null")
            {
                DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
                long lTime = long.Parse(timeStart + "0000000");
                TimeSpan toNow = new TimeSpan(lTime);
                DateTime targetDt_Start = dtStart.Add(toNow);

                query = query.Where(x => x.JFCompleteTime >= Convert.ToDateTime(targetDt_Start));
            }
            else if (timeStart != "null")
            {
                DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
                long lTime = long.Parse(timeStart + "0000000");
                TimeSpan toNow = new TimeSpan(lTime);
                DateTime targetDt_Start = dtStart.Add(toNow);

                query = query.Where(x => x.JFCompleteTime == Convert.ToDateTime(targetDt_Start));
            }
            else
            {
                newDate = newDate.AddDays(-3);//前3天
                query = query.Where(x => x.JFCompleteTime >= Convert.ToDateTime(newDate));
            }
            if (timeEnd != "null")
            {
                DateTime dtStart_ = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
                long lTime_ = long.Parse(timeEnd + "0000000");
                TimeSpan toNow_ = new TimeSpan(lTime_);
                DateTime targetDt_End = dtStart_.Add(toNow_);

                query = query.Where(x => x.JFCompleteTime <= Convert.ToDateTime(targetDt_End));
            }
            count = query.Count();
            return Json(count);
        }


        /// <summary>
        /// 搜索页面-根据条件获取安装数据列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(string UserID, string timeStart, string timeEnd)
        {

            //维护单技服负责人
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);//当前登录人

            var query = _context.CKSIMInfo.Where(u => !u.IsDeleted);
            //获取当前时间
            DateTime newDate = DateTime.Now;
            //判断管理员权限
            if (UserData.FirstOrDefault().RealName == "超级管理员")
            {

            }
            else
            {
                query = _context.CKSIMInfo.Where(u => !u.IsDeleted && (u.XMPerson == UserData.FirstOrDefault().RealName || u.TechnicalService.Contains(UserData.FirstOrDefault().RealName)));
            }


            //当维护日期不为空时

            if (timeStart != "null" && timeEnd != "null")
            {
                DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
                long lTime = long.Parse(timeStart + "0000000");
                TimeSpan toNow = new TimeSpan(lTime);
                DateTime targetDt_Start = dtStart.Add(toNow);

                query = query.Where(x => x.installTime >= Convert.ToDateTime(targetDt_Start));
            }else if(timeStart != "null")
            {
                DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
                long lTime = long.Parse(timeStart + "0000000");
                TimeSpan toNow = new TimeSpan(lTime);
                DateTime targetDt_Start = dtStart.Add(toNow);

                query = query.Where(x => x.installTime == Convert.ToDateTime(targetDt_Start));
            }
            else
            {
                newDate = newDate.AddDays(-3);//前3天
                query = query.Where(x => x.installTime >= Convert.ToDateTime(newDate));
            }
            if (timeEnd != "null")
            {
                DateTime dtStart_ = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
                long lTime_ = long.Parse(timeEnd + "0000000");
                TimeSpan toNow_ = new TimeSpan(lTime_);
                DateTime targetDt_End = dtStart_.Add(toNow_);

                query = query.Where(x => x.installTime <= Convert.ToDateTime(targetDt_End));
            }
            
            var queryList = query.OrderBy(x => x.installTime).ToList();

            List<CKSIMInfoDto> List = new List<CKSIMInfoDto>();
            foreach (var item in queryList)
            {
                var status = "";
                if (item.JFSFWCAZ == "未完成")
                {
                    status = item.JFSFWCAZ;
                }
                else
                {
                    if (item.JSYNComplete == "未结单")
                    {
                        status = "待结单";
                    }else if (item.XTYNExamine =="未审核")
                    {
                        status = "待审核";
                    }
                    else
                    {
                        status = item.JFSFWCAZ;
                    }
                }
                CKSIMInfoDto str = new CKSIMInfoDto()
                {
                    Id = item.Id,
                    CarNum = item.CarNum,
                    Status = status,
                    installTimestring = Convert.ToDateTime(item.installTime).ToString("yyyy-MM-dd"),
                };
                List.Add(str);
            }

            return Json(List);
        }


        #endregion

        //加载设备来源，配件来源(仓库sim卡表配件数据来源于主表所选)
        /// <summary>
        /// 字典加载-设备名称
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-设备名称")]
        public async Task<IActionResult> GetSBName()
        {
            //字典单独维护配件信息，方便后期技服人员需要自己添加所需配件信息
            var TypeGroup = _context.TypeGroup.Where(y => !y.IsDeleted && y.TypeGroupCode == "Equipment");
            var Type = _context.Type.Where(y => !y.IsDeleted && y.TypeGroupId == TypeGroup.FirstOrDefault().Id);

            return Json(Type);
        }


        //加载主表设备-设备名称
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-设备名称")]
        public async Task<IActionResult> GetInstallSBName(string id)
        {
            //创建一个集合专门放拼接好的数据
            List<AppSelectDto> list = new List<AppSelectDto>();

            //仓库Sim卡表有无设备都先加上字典的对接设备
         /*   var TypeGroup = _context.TypeGroup.Where(y => !y.IsDeleted && y.TypeGroupCode == "Equipment");
            var Type = _context.Type.Where(y => !y.IsDeleted && y.TypeGroupId == TypeGroup.FirstOrDefault().Id);
            var ZDSBName = await Type.FirstOrDefaultAsync(x => x.TypeName == "对接设备");
            AppSelectDto ZDDto = new AppSelectDto()
            {
                Value = ZDSBName.TypeName
            };
            list.Add(ZDDto);*/

            var CK = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            var Install = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == CK.InstallID);
            //查出主表的所有设备
            var InstallSB = _context.parts.Where(x => x.InstallID == Install.Id && x.PartsType == "设备").ToList();
            foreach (var item in InstallSB)
            {
                AppSelectDto PartsSBDto = new AppSelectDto()
                {
                    Value = item.PartsName
                };
                list.Add(PartsSBDto);
            }

            return Json(list);
        }

        //根据主表id加载主表设备-设备名称
        [AllowAnonymous]
        [HttpPost]
        [Description("App-新建安装-根据主表id加载主表设备")]
        public async Task<IActionResult> GetInstallSBNamebyID(string id)
        {
            //创建一个集合专门放拼接好的数据
            List<AppSelectDto> list = new List<AppSelectDto>();

            //仓库Sim卡表有无设备都先加上字典的对接设备
           /* var TypeGroup = _context.TypeGroup.Where(y => !y.IsDeleted && y.TypeGroupCode == "Equipment");
            var Type = _context.Type.Where(y => !y.IsDeleted && y.TypeGroupId == TypeGroup.FirstOrDefault().Id);
            var ZDSBName = await Type.FirstOrDefaultAsync(x => x.TypeName == "对接设备");
            AppSelectDto ZDDto = new AppSelectDto()
            {
                Value = ZDSBName.TypeName
            };
            list.Add(ZDDto);*/

            var Install = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            //查出主表的所有设备
            var InstallSB = _context.parts.Where(x => x.InstallID == Install.Id && x.PartsType == "设备").ToList();
            foreach (var item in InstallSB)
            {
                AppSelectDto PartsSBDto = new AppSelectDto()
                {
                    Value = item.PartsName
                };
                list.Add(PartsSBDto);
            }

            return Json(list);
        }

        /// <summary>
        /// 字典加载-常规配件
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-常规配件")]
        public async Task<IActionResult> GetPartsName_Regular()
        {
            //字典单独维护配件信息，方便后期技服人员需要自己添加所需配件信息
            var TypeGroup = _context.TypeGroup.Where(y => !y.IsDeleted && y.TypeGroupCode == "RegularAccessories");
            var Type = _context.Type.Where(y => !y.IsDeleted && y.TypeGroupId == TypeGroup.FirstOrDefault().Id);

            return Json(Type);
        }


        //配件表-数据加载常规配件
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-数据加载常规配件")]
        public async Task<IActionResult> GetParts_CGPJ(string id)
        {
            List<partsEntity> PartsList = new List<partsEntity>();
            //常规配件
            //var data = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == id && x.PartsType == "常规配件").ToList().GroupBy(x => x.PartsNum);
            //不明白这里为什么要分组，但是只按PartsNum分组会过滤掉一些数据
            var data = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == id && x.PartsType == "常规配件").ToList().GroupBy(x => new { x.PartsName, x.PartsNum });

            foreach (var item in data)
            {
                partsEntity dto = new partsEntity()
                {
                    Id = item.FirstOrDefault().Id,
                    PartsName = item.FirstOrDefault().PartsName,
                    PartsNum = item.FirstOrDefault().PartsNum
                };
                PartsList.Add(dto);
            }
            return Json(PartsList);
        }

        //配件表-数据加载摄像头配件
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-数据加载摄像头配件")]
        public async Task<IActionResult> GetParts_SXTPJ(string id)
        {
            List<partsEntity> PartsList = new List<partsEntity>();
            //摄像头配件
            //var data = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == id && x.PartsType == "摄像头配件").ToList().GroupBy(x => x.PartsNum);
            //不明白这里为什么要分组，但是只按PartsNum分组会过滤掉一些数据
            var data = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == id && x.PartsType == "摄像头配件").ToList().GroupBy(x => new { x.PartsName, x.PartsNum });

            foreach (var item in data)
            {
                partsEntity dto = new partsEntity()
                {
                    Id = item.FirstOrDefault().Id,
                    PartsName = item.FirstOrDefault().PartsName,
                    PartsNum = item.FirstOrDefault().PartsNum
                };
                PartsList.Add(dto);
            }
            return Json(PartsList);
        }

        //配件表-数据加载存储配件
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-数据加存储配件")]
        public async Task<IActionResult> GetParts_CCPJ(string id)
        {
            List<partsEntity> PartsList = new List<partsEntity>();
            //存储配件
            //var data = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == id && x.PartsType == "存储配件").ToList().GroupBy(x => x.PartsNum);
            //不明白这里为什么要分组，但是只按PartsNum分组会过滤掉一些数据
            var data = _context.parts.Where(x => !x.IsDeleted && x.CKSimInfoID == id && x.PartsType == "存储配件").ToList().GroupBy(x => new { x.PartsName, x.PartsNum });

            foreach (var item in data)
            {
                partsEntity dto = new partsEntity()
                {
                    Id = item.FirstOrDefault().Id,
                    PartsName = item.FirstOrDefault().PartsName,
                    PartsNum = item.FirstOrDefault().PartsNum
                };
                PartsList.Add(dto);
            }
            return Json(PartsList);
        }

        //配件表-数据加载安装人
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-数据加载安装人")]
        public async Task<IActionResult> GetParts_AZR(string id)
        {
            List<AppSelectDto> SelectList = new List<AppSelectDto>();
            //安装人字段数据
            var data = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (data.InstallersPeople != null)
            {
                string[] AZRY = data.InstallersPeople.Split(",");
                foreach (var item in AZRY)
                {
                    AppSelectDto dto = new AppSelectDto()
                    {
                        Value = item
                    };
                    SelectList.Add(dto);
                }
            }

            return Json(SelectList);
        }

        /// <summary>
        /// 加载主表常规配件
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-常规配件")]
        public async Task<IActionResult> GetInstallCGPJPartsName(string id)
        {
            //创建一个集合专门放拼接好的数据
            List<AppSelectDto> list = new List<AppSelectDto>();

            var CK = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            var Install = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == CK.InstallID);
            //查出主表的所有设备
            var InstallCGPJ = _context.parts.Where(x => x.InstallID == Install.Id && x.PartsType == "常规配件").ToList();
            foreach (var item in InstallCGPJ)
            {
                AppSelectDto PartsCGPJDto = new AppSelectDto()
                {
                    Value = item.PartsName
                };
                list.Add(PartsCGPJDto);
            }

            return Json(list);
        }

        /// <summary>
        /// 根据主表id加载主表常规配件
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-新建安装-常规配件")]
        public async Task<IActionResult> GetInstallCGPJPartsNamebyID(string id)
        {
            //创建一个集合专门放拼接好的数据
            List<AppSelectDto> list = new List<AppSelectDto>();

            //查出主表的所有设备
            var InstallCGPJ = _context.parts.Where(x => x.InstallID == id && x.PartsType == "常规配件").ToList();
            foreach (var item in InstallCGPJ)
            {
                AppSelectDto PartsCGPJDto = new AppSelectDto()
                {
                    Value = item.PartsName
                };
                list.Add(PartsCGPJDto);
            }

            return Json(list);
        }

        /// <summary>
        /// 字典加载-摄像头配件
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-摄像头配件")]
        public async Task<IActionResult> GetPartsName_SXT()
        {
            //字典单独维护配件信息，方便后期技服人员需要自己添加所需配件信息
            var TypeGroup = _context.TypeGroup.Where(y => !y.IsDeleted && y.TypeGroupCode == "CameraAccessories");
            var Type = _context.Type.Where(y => !y.IsDeleted && y.TypeGroupId == TypeGroup.FirstOrDefault().Id);

            return Json(Type);
        }
        
        /// <summary>
        /// 加载主表摄像头配件
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-摄像头配件")]
        public async Task<IActionResult> GetInstallSXTPJPartsName(string id)
        {
            //创建一个集合专门放拼接好的数据
            List<AppSelectDto> list = new List<AppSelectDto>();

            var CK = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            var Install = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == CK.InstallID);
            //查出主表的所有设备
            var InstallSXTPJ = _context.parts.Where(x => x.InstallID == Install.Id && x.PartsType == "摄像头配件").ToList();
            foreach (var item in InstallSXTPJ)
            {
                AppSelectDto PartsSXTPJDto = new AppSelectDto()
                {
                    Value = item.PartsName
                };
                list.Add(PartsSXTPJDto);
            }

            return Json(list);
        }

        /// <summary>
        /// 根据主表id加载主表摄像头配件
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-新建安装-根据主表id加载主表摄像头配件")]
        public async Task<IActionResult> GetInstallSXTPJPartsNamebyID(string id)
        {
            //创建一个集合专门放拼接好的数据
            List<AppSelectDto> list = new List<AppSelectDto>();
            //查出主表的所有设备
            var InstallSXTPJ = _context.parts.Where(x => x.InstallID == id && x.PartsType == "摄像头配件").ToList();
            foreach (var item in InstallSXTPJ)
            {
                AppSelectDto PartsSXTPJDto = new AppSelectDto()
                {
                    Value = item.PartsName
                };
                list.Add(PartsSXTPJDto);
            }

            return Json(list);
        }

        /// <summary>
        /// 字典加载-存储配件
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-存储配件")]
        public async Task<IActionResult> GetPartsName_CC()
        {
            //字典单独维护配件信息，方便后期技服人员需要自己添加所需配件信息
            var TypeGroup = _context.TypeGroup.Where(y => !y.IsDeleted && y.TypeGroupCode == "StorageAccessories");
            var Type = _context.Type.Where(y => !y.IsDeleted && y.TypeGroupId == TypeGroup.FirstOrDefault().Id);

            return Json(Type);
        }

        /// <summary>
        /// 加载主表存储配件
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-存储配件")]
        public async Task<IActionResult> GetInstallCCPJPartsName(string id)
        {
            //创建一个集合专门放拼接好的数据
            List<AppSelectDto> list = new List<AppSelectDto>();

            var CK = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            var Install = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == CK.InstallID);
            //查出主表的所有设备
            var InstallCCPJ = _context.parts.Where(x => x.InstallID == Install.Id && x.PartsType == "存储配件").ToList();
            foreach (var item in InstallCCPJ)
            {
                AppSelectDto PartsCCPJDto = new AppSelectDto()
                {
                    Value = item.PartsName
                };
                list.Add(PartsCCPJDto);
            }

            return Json(list);
        }

        /// <summary>
        /// 根据主表id加载主表存储配件
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-新建安装-根据主表id加载主表存储配件")]
        public async Task<IActionResult> GetInstallCCPJPartsNamebyID(string id)
        {
            //创建一个集合专门放拼接好的数据
            List<AppSelectDto> list = new List<AppSelectDto>();
            //查出主表的所有设备
            var InstallCCPJ = _context.parts.Where(x => x.InstallID == id && x.PartsType == "存储配件").ToList();
            foreach (var item in InstallCCPJ)
            {
                AppSelectDto PartsCCPJDto = new AppSelectDto()
                {
                    Value = item.PartsName
                };
                list.Add(PartsCCPJDto);
            }

            return Json(list);
        }

        /// <summary>
        /// 下拉框数据加载-安装人
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-安装人")]
        public async Task<IActionResult> GetAZRName_AZR(string id)
        {
            //读取派单的技服名称，组成安装人下拉框（项目负责人+技服）
            List<AppSelectDto> SelectList = new List<AppSelectDto>();
            //安装人字段数据
            var data = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            //先加项目负责人
            AppSelectDto dto_XMFZR = new AppSelectDto()
            {
                Value = data.XMPerson
            };
            SelectList.Add(dto_XMFZR);

            if (data.TechnicalService != null)
            {
                string[] AZRY = data.TechnicalService.Split(",");
                foreach (var item in AZRY)
                {
                    AppSelectDto dto = new AppSelectDto()
                    {
                        Value = item
                    };
                    SelectList.Add(dto);
                }
            }

            return Json(SelectList);
        }

        /// <summary>
        /// 根据登录用户id查出名字
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-安装详情-根据登录用户id查出名字")]
        public async Task<IActionResult> GetUserName(string id)
        {
            //获得用户名称
            var UserNameData = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            var Name = UserNameData.RealName;

            return Json(Name);
        }

        /// <summary>
        /// 获取岗位为技服的用户列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithTypeCode_UserJF(UserFilters filters, string RealName)
        {
            filters.page = 1;
            filters.rows = 50;
            filters.RealName = RealName;
            //filters.TypeGroupName = typeGroupName;
            var result = await _TypeGroupService.SearchAsync_UserJF(filters);
            return Json(result.rows);
        }

        /// <summary>
        /// 字典维护区域
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetWHArea()
        {
            var TypeGroupCode = "WHArea";
            var TypeGroupName = "维护区域";

            var SelectData = await _context.TypeGroup.FirstOrDefaultAsync(x => !x.IsDeleted && x.TypeGroupCode == TypeGroupCode && x.TypeGroupName == TypeGroupName);
            var SelectType = _context.Type.Where(x => !x.IsDeleted && x.TypeGroupId == SelectData.Id).ToList();
            List<TypeDto> List = new List<TypeDto>();
            foreach (var item in SelectType)
            {
                TypeDto ddr = new TypeDto()
                {
                    TypeName = item.TypeName,
                };
                List.Add(ddr);
            }
            return Json(List);
        }

        /// <summary>
        /// 所有技服人员
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetAllJF()
        {

            var SelectUser = _context.Users.Where(x => !x.IsDeleted && (x.PostName == "技服管理员" || x.PostName == "技服组长" || x.PostName == "技服专员")).ToList();
            List<AppSelectDto> List = new List<AppSelectDto>();
            foreach (var item in SelectUser)
            {
                AppSelectDto ddr = new AppSelectDto()
                {
                    Value = item.RealName,
                };
                List.Add(ddr);
            }
            return Json(List);
        }

        /// <summary>
        /// 字典维护收款原因
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetUncollectedReason()
        {
            var TypeGroupCode = "UncollectedReason";
            var TypeGroupName = "未收款原因";

            var SelectData = await _context.TypeGroup.FirstOrDefaultAsync(x => !x.IsDeleted && x.TypeGroupCode == TypeGroupCode && x.TypeGroupName == TypeGroupName);
            var SelectType = _context.Type.Where(x => !x.IsDeleted && x.TypeGroupId == SelectData.Id).ToList();
            List<TypeDto> List = new List<TypeDto>();
            foreach (var item in SelectType)
            {
                TypeDto ddr = new TypeDto()
                {
                    TypeName = item.TypeName,
                };
                List.Add(ddr);
            }
            return Json(List);
        }

        /// <summary>
        /// 获取当前小组安装任务数
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Description("App-获取当前小组安装任务数")]
        public async Task<IActionResult> GetGroupInstallCount(string querytime, string groupmembers)
        {
            var str = await _appInstallService.GetGroupInstallCountAsync(querytime, groupmembers).ConfigureAwait(false);
            return Json(str);
        }

        /// <summary>
        /// 获取当前小组业务员及安装车辆数列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupMembers">当前小组人员的拼接，格式为名称|id,名称|id...</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取当前小组业务员及安装车辆数列表")]
        public async Task<IActionResult> PostGroupInstallInfoList(string querytime, string groupMembers, int pageIndex = 1, int pageSize = 100)
        {
            var result = await _appInstallService.PostGroupInstallInfoListAsync(querytime, groupMembers, pageIndex, pageSize).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取当前业务员所属小组未安装任务列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取当前业务员所属小组未安装任务列表")]
        public async Task<IActionResult> PostInstallTaskList(string querytime, string groupmembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _appInstallService.PostInstallTaskListAsync(querytime, groupmembers, pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取当前业务员所属小组超1月未完成安装的任务列表
        /// </summary>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取当前业务员所属小组超1月未完成安装的任务列表")]
        public async Task<IActionResult> PostOverInstallTaskList(string groupmembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _appInstallService.PostOverInstallTaskListAsync(groupmembers, pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取当前业务员所属小组历史任务列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取当前业务员历史任务列表")]
        public async Task<IActionResult> PostHistoryInstallTaskList(string querytime, string groupmembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _appInstallService.PostHistoryInstallTaskListAsync(querytime, groupmembers, pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取小组车辆总数列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取小组车辆总数列表")]
        public async Task<IActionResult> PostCarsInstallTaskList(string querytime, string groupmembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _appInstallService.PostCarsInstallTaskListAsync(querytime, groupmembers, pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取小组个人已安装车辆列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="bussiness">业务员</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取小组个人已安装车辆列表")]
        public async Task<IActionResult> PostPersonalInstallTaskList(string querytime, string bussiness, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _appInstallService.PostPersonalInstallTaskListAsync(querytime, bussiness, pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 根据安装主表ID，获取车的计划安装数、派单数、安装数
        /// </summary>
        /// <param name="InstallID">安装主表ID</param>
        /// <returns></returns>
        public string GetCarsDetailExt(string InstallID)
        {
            int planInstallCount = 0; //计划安装数
            int distributeLeafletsCount = 0; //派单数
            int InstallCount = 0; //已安装数
            var entities = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == InstallID).ToList();
            planInstallCount = entities.Count;
            if (null != entities && planInstallCount > 0)
            {
                distributeLeafletsCount = entities.Where(a => a.XTYNDistributeLeaflets == "是").Count();
                InstallCount = entities.Where(a => a.JFSFWCAZ == "已完成").Count();
            }
            return "计划(" + planInstallCount + ")     派单(" + distributeLeafletsCount + ")     安装(" + InstallCount + ")";
        }

        /// <summary>
        /// 根据id获取安装实体数据
        /// </summary>
        /// <param name="id">安装表Id</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据id获取安装实体数据")]
        public async Task<IActionResult> PostInstallEntity(string id)
        {
            var result = await _appInstallService.PostInstallEntityAsync(id).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 根据id获取安装实体数据,用于显示，不做编辑使用
        /// </summary>
        /// <param name="id">安装表Id</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据id获取安装实体数据,用于显示，不做编辑使用")]
        public async Task<IActionResult> PostInstallDisplayEntity(string id)
        {
            var result = await _appInstallService.PostInstallDisplayEntityAsync(id).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 根据id获取车实体数据
        /// </summary>
        /// <param name="id">CKSIMInfo表Id</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据id获取车实体数据")]
        public async Task<IActionResult> PostCarEntity(string id)
        {
            var result = await _appInstallService.PostCarEntityAsync(id).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 根据id判断安装实体数据是否存在
        /// </summary>
        /// <param name="Id">安装表Id</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Description("App-根据id判断安装实体数据是否存在")]
        public async Task<IActionResult> IsExist(string Id)
        {
            int count = 0;
            if (!string.IsNullOrEmpty(Id))
                count = await _context.Install.Where(x => !x.IsDeleted && x.Id == Id).CountAsync().ConfigureAwait(false);

            return Json(count > 0 ? true : false);
        }

        /// <summary>
        /// 根据id判断车实体数据是否存在
        /// </summary>
        /// <param name="id">CKSIMInfo表Id</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Description("App-根据id判断车实体数据是否存在")]
        public async Task<IActionResult> IsExistCar(string id)
        {
            int count = 0;
            if (!string.IsNullOrEmpty(id))
                count = await _context.CKSIMInfo.Where(x => !x.IsDeleted && x.Id == id).CountAsync().ConfigureAwait(false);

            return Json(count > 0 ? true : false);
        }

        /// <summary>
        /// 安装添加操作
        /// </summary>
        /// <param name="dto">安装数据</param>
        /// <param name="creator">创建者</param>
        /// <param name="partsData">常规配件存放表</param>
        /// <param name="cksiminfoData">仓库sim卡表</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        [Description("APP-安装添加操作")]
        public async Task<IActionResult> AddInstallEntity(InstallApiEntity dto, string creator, string partsData, string cksiminfoData)
        {
            log.Info(cksiminfoData);
            List<PartsApiEntity> partsList = null;
            List<CKSIMInfoApiEntity> cksiminfoList = null;
            string id = string.Empty;
            var businessid = "";
            using (var transaction = _context.Database.BeginTransaction())
            {
                InstallEntity installEntity = new InstallEntity();
                var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.RealName == dto.bussiness).ConfigureAwait(false);
                if (null != user)
                    businessid = user.Id;
                var isNew = string.IsNullOrEmpty(dto.id) || dto.id == "0";
                if (!isNew)
                    installEntity = await EditInstallEntity(dto, creator, businessid);
                else
                    installEntity = await AddInstallEntity(dto, creator, businessid);
                id = installEntity.Id;
                if (partsData != "{}")
                {
                    partsList = JsonHelper.DeserializeJsonToList<PartsApiEntity>(partsData);
                }
                if (cksiminfoData != "{}")
                {
                    cksiminfoList = JsonHelper.DeserializeJsonToList<CKSIMInfoApiEntity>(cksiminfoData);
                }

                if (null != partsList && partsList.Count > 0)
                {
                    AddPartsEntity(creator, partsList, installEntity);
                }

                //向仓库sim卡表添加车
                if (null != cksiminfoList && cksiminfoList.Count > 0)
                {
                    AddOrUpdateCKSIMInfoEntity(dto, creator, cksiminfoList, installEntity);
                }
                var saveSuccess = await _context.SaveChangesAsync() > 0;
                id = saveSuccess ? id : string.Empty;

                if (saveSuccess && isNew)
                {
                    if (installEntity.YNTechnologyScene)
                    {
                        // 扫描安装单异常（仅新增时）
                        try
                        {
                            await _abnormalPoolService.ScanInstallNewAbnormalAsync(installEntity);
                        }
                        catch (Exception ex)
                        {
                            log.Error("扫描安装单异常失败", ex);
                        }
                    }

                    string notificationType = "InstallAdd";
                    var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                    if (config != null && config.Users != null && config.Users.Any())
                    {
                        string xJAreaName = null;
                        if (!string.IsNullOrWhiteSpace(installEntity.InstallArea))
                        {
                            var distArea = await _context.DistributionArea
                                .FirstOrDefaultAsync(x => !x.IsDeleted && installEntity.InstallArea.Contains(x.AreaName));
                            xJAreaName = distArea?.XJAreaName;
                        }

                        if (!string.IsNullOrWhiteSpace(xJAreaName))
                        {
                            var userIds = config.Users.Select(u => u.UserId).ToArray();
                            var users = await _context.Users
                                .Where(u => !u.IsDeleted && userIds.Contains(u.Id))
                                .ToListAsync();

                            var matchedUserIds = users
                                .Where(u => !string.IsNullOrWhiteSpace(u.NotificationArea) && u.NotificationArea.Contains(xJAreaName))
                                .Select(u => u.Id)
                                .ToHashSet();

                            config.Users = config.Users
                                .Where(u => matchedUserIds.Contains(u.UserId))
                                .ToList();
                        }
                    }
                    if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                    {
                        await _notificationConfigService.SendNotificationError(config, notificationType);
                    }
                    else
                    {
                        var message = config.MessageTemplate?
                                    .Replace("{Bussiness}", installEntity.Bussiness ?? "")
                                    .Replace("{Costomerunit}", installEntity.Costomerunit ?? "")
                                    .Replace("{InstallArea}", installEntity.InstallArea ?? "")
                                    .Replace("{PlannedInstallationTime}", installEntity.PlannedInstallationTime?.ToString("yyyy-MM-dd") ?? "");
                        await _notificationConfigService.SendNotificationByMessageAsync(config, message);
                    }
                }

                transaction.Commit();
            }
            return Json(id);
        }

        /// <summary>
        /// 添加或是更新CKSIMInfo
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="creator"></param>
        /// <param name="cksiminfoInfos"></param>
        /// <param name="installEntity"></param>
        private void AddOrUpdateCKSIMInfoEntity(InstallApiEntity dto, string creator, List<CKSIMInfoApiEntity> cksiminfoInfos, InstallEntity installEntity)
        {
            List<string> cksiminfoIdList = new List<string>(); //记录更新的主键ID
            foreach (var item in cksiminfoInfos)
            {
                if (IsAddDateToCKSIMInfo(item))
                {
                    if (!string.IsNullOrEmpty(item.entityid) && !cksiminfoIdList.Exists(t => t == item.entityid))
                    {
                        cksiminfoIdList.Add(item.entityid);
                    }
                }
            }

            if (null != cksiminfoIdList && cksiminfoIdList.Count > 0)
            {
                string[] cksiminfoIdArray = cksiminfoIdList.ToArray();
                var entities = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == installEntity.Id && !cksiminfoIdArray.Contains(x.Id)).ToList(); //找到没有更新的数据，可以说是在前端被删掉的数据
                if (null != entities && entities.Count > 0)
                {
                    foreach (var item in entities)
                    {
                        item.IsDeleted = true;
                        item.Updater = creator;
                        item.UpdateTime = DateTime.Now;
                    }
                }
            }

            List<string> _cksiminfoIdList = new List<string>(); //记录更新的主键ID
            foreach (var item in cksiminfoInfos)
            {
                if (IsAddDateToCKSIMInfo(item))
                {
                    if (string.IsNullOrEmpty(item.entityid) || _cksiminfoIdList.Exists(t => t == item.entityid)) //客户管理系统新装车辆时，entityid会默认带过来第一条数据的entityid，实际上新装的entityid应该为空
                    {
                        AddCKSIMInfo(dto, creator, installEntity, item);
                    }
                    else
                    {
                        UpdateCKSIMInfo(creator, item);
                        _cksiminfoIdList.Add(item.entityid);
                    }
                }
            }
        }

        /// <summary>
        /// 添加CKSIMInfo
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="creator"></param>
        /// <param name="installEntity"></param>
        /// <param name="item"></param>
        private void AddCKSIMInfo(InstallApiEntity dto, string creator, InstallEntity installEntity, CKSIMInfoApiEntity item)
        {
            CKSIMInfoEntity cksiminfo = new CKSIMInfoEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                CreateDateTime = DateTime.Now,
                Creator = creator,
                IsDeleted = false,
                InstallID = installEntity.Id,
                UsedCar = item.usedcar,
                CarNum = item.carnum,
                OwnerPhone = item.ownerphone,
                FrameNumber = item.framenumber,
                EquipmentID = item.equipmentid,
                CarInfoISComplete = item.carInfoiscomplete == "true" ? true : false,
                ZLSFBQ = item.zlsfbq == "true" ? true : false,
                JFSFWCAZ = "未完成",
                JSYNComplete = "未结单",
                XTYNExamine = GetXTYNExamine(dto.ontheplatform, dto.yntechnologyscene, item.carInfoiscomplete),
                YNPlatform = "否",
                installLevel = "立即",
                installTime = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd HH:mm:ss")),
                //数据来源：客户管理系统
                DataSource = DataSourceType.CustomerManage,
            };

            _context.CKSIMInfo.Add(cksiminfo);

            if (cksiminfo.XTYNExamine == "已审核")
            {
                //安装模式是移装、平移、安装、对接+新安装、对接都进基础资料表
                if (installEntity.InstallationMode == "移装" || installEntity.InstallationMode == "平移" || installEntity.InstallationMode == "安装" || installEntity.InstallationMode == "对接+新安装" || installEntity.InstallationMode == "对接")
                    AddDateToBasicInformation(creator, installEntity, cksiminfo);
            }
        }

        /// <summary>
        /// 获取协调审核状态
        /// </summary>
        /// <param name="ontheplatform">是否上平台</param>
        /// <param name="yntechnologyscene">是否需要技术到现场</param>
        /// <param name="carInfoiscomplete">车辆资料是否齐全</param>
        /// <returns></returns>
        private string GetXTYNExamine(string ontheplatform, bool yntechnologyscene, string carInfoiscomplete)
        {
            if (ontheplatform == "是" && yntechnologyscene == false && carInfoiscomplete == "true")
                return "已审核";

            return "未审核";
        }

        /// <summary>
        /// 新装结单--安装模式为移装、平移、安装、对接+新安装、对接的数据，添加到基础资料表
        /// </summary>
        /// <returns></returns>
        public void AddDateToBasicInformation(string username, InstallEntity entity, CKSIMInfoEntity CKSIMInfo)
        {
            try
            {
                var basicInformationEntity = _context.BasicInformation.OrderByDescending(u => u.CreateDateTime).FirstOrDefault(u => !u.IsDeleted && u.CostomerUnit == entity.Costomerunit);
                string firstSignerId = null; //第一签约人ID
                string firstSigner = null; //第一签约人姓名
                DateTime? firstSigningTime = null; //第一签约时间
                string departmentId = null; //部门ID
                string departmentName = null; //部门名称
                string businessId = null; //业务负责人ID
                string business = entity.Bussiness; //业务负责人姓名

                var userEntity = _context.Users.FirstOrDefault(x => !x.IsDeleted && x.RealName == entity.Bussiness); //获取业务负责人在用户表中的实体数据
                if (null != userEntity)
                {
                    businessId = userEntity.Id;
                    departmentId = userEntity.DepartmentId;
                }

                //客户单位在基础资料中若存在且安装单为行业车，则获取此条数据的第一签约人ID、第一签约人姓名、第一签约时间
                if (null != basicInformationEntity && entity.CarType == "行业车")
                {
                    firstSignerId = basicInformationEntity.FirstSignerId;
                    firstSigner = basicInformationEntity.FirstSigner;
                    firstSigningTime = basicInformationEntity.FirstSigningTime;
                }
                else //若不存在，则第一签约人为安装任务中业务负责人、第一签约时间为此任务中安装日期
                {
                    firstSignerId = businessId;
                    firstSigner = entity.Bussiness;
                    firstSigningTime = entity.PlannedInstallationTime;
                }

                if (!string.IsNullOrEmpty(departmentId))
                {
                    var departmentsEntity = _context.Departments.FirstOrDefault(x => x.Id == departmentId);
                    if (null != departmentsEntity)
                        departmentName = departmentsEntity.Name;
                }
                BasicInformationEntity basicInformation = new();
                basicInformation.Id = Guid.NewGuid().ToString("N");
                basicInformation.CreateDateTime = DateTime.Now;
                basicInformation.Creator = username;
                basicInformation.IsDeleted = false;
                basicInformation.InstallId = entity.Id;
                basicInformation.CKSIMInfoId = CKSIMInfo.Id;
                basicInformation.CarNum = CKSIMInfo.CarNum;
                basicInformation.CarNum_query = CKSIMInfo.CarNum == null ? "" : Regex.Replace(CKSIMInfo.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                basicInformation.SecondCarNum = CKSIMInfo.SecondCarNum;
                basicInformation.SelfMadeNumber = CKSIMInfo.SelfNumbering;
                //去掉客户名称中的空格、回车、tab以及空行
                basicInformation.CostomerUnit = entity.Costomerunit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
                basicInformation.CostomerType = entity.CostomerType;
                basicInformation.SimID = CKSIMInfo.SimNumber;
                basicInformation.TerminalID = CKSIMInfo.EquipmentID;
                basicInformation.FrameNumber = CKSIMInfo.FrameNumber;
                basicInformation.MotorCade = entity.SubjectionMotorcade;
                basicInformation.EquipmentName = CKSIMInfo.CKSimEquipment;
                basicInformation.InstallDate = CKSIMInfo.installTime;
                basicInformation.DepartmentId = departmentId;
                basicInformation.DepartmentName = departmentName;
                basicInformation.BusinessId = businessId;
                basicInformation.Business = business;
                basicInformation.EntryBusinessId = businessId;
                basicInformation.EntryBusiness = business;
                basicInformation.FirstSignerId = firstSignerId;
                basicInformation.FirstSigner = firstSigner;
                basicInformation.FirstSigningTime = firstSigningTime;
                basicInformation.PlatformType = entity.PlatformName;
                basicInformation.ThisTimePayDate = null;
                basicInformation.NextTimePayDate = firstSigningTime;
                basicInformation.LastPayDate = null;
                basicInformation.UseState = "在网";
                basicInformation.UseStateDate = null;
                basicInformation.ContactMode = null;
                basicInformation.MarketFee = null;
                basicInformation.IsRead = false;
                basicInformation.Remarks = "";
                basicInformation.InstallationMode = entity.InstallationMode;//安装模式
                basicInformation.ServiceFee = entity.ServiceFee;//服务费
                basicInformation.ServiceFeeUnit = entity.ServiceFeeUnit;//服务费单位
                basicInformation.PaymentMode = entity.PaymentMode;//缴费方式
                basicInformation.InstallFee = entity.InstallFee;//安装费
                basicInformation.CarType = entity.CarType;
                //数据来源：客户管理系统
                basicInformation.DataSource = DataSourceType.CustomerManage;
                basicInformation.IsOnAccount = true;
                _context.BasicInformation.Add(basicInformation);
                AddDateToInstallAccount(basicInformation);
            }
            catch (Exception ex)
            {
                log.Error("新装自动流转到基础资料：" + ex.Message);
            }
        }

        /// <summary>
        /// 新装结单--状态为已挂帐的数据，添加到新装挂账表
        /// </summary>
        /// <param name="basicInformation">基础资料数据</param>
        /// <returns></returns>
        private void AddDateToInstallAccount(BasicInformationEntity basicInformation)
        {
            var belongingBusinessid = "";
            var belongingBusiness = "";
            //客户单位在客户档案中若存在且安装单为行业车，则获取此条数据的所属业务员
            if (basicInformation.CarType == "行业车")
            {
                var customerInfo = _context.CustomerArchives.FirstOrDefault(b => !b.IsDeleted && b.CustomerUnit == basicInformation.CostomerUnit);
                if (null != customerInfo)
                {
                    belongingBusinessid = customerInfo.BelongingBusinessId;
                    belongingBusiness = customerInfo.BelongingBusiness;
                }
            }
            else
            {
                belongingBusiness = basicInformation.Business;
                belongingBusinessid = basicInformation.BusinessId;
            }

            InstallAccountEntity installAccountEntity = new()
            {
                Creator = basicInformation.Creator,
                BasicInformationId = basicInformation.Id,
                InstallId = basicInformation.InstallId,
                CostomerUnit = basicInformation.CostomerUnit,
                MotorCade = basicInformation.MotorCade,
                CarNum = basicInformation.CarNum,
                CarNum_query = basicInformation.CarNum_query,
                SelfMadeNumber = basicInformation.SelfMadeNumber,
                TerminalID = basicInformation.TerminalID,
                EquipmentName = basicInformation.EquipmentName,
                DepartmentId = basicInformation.DepartmentId,
                DepartmentName = basicInformation.DepartmentName,
                BusinessId = basicInformation.BusinessId,
                Business = basicInformation.Business,
                EntryBusinessId = basicInformation.EntryBusinessId,
                EntryBusiness = basicInformation.EntryBusiness,
                FirstSignerId = basicInformation.FirstSignerId,
                FirstSigner = basicInformation.FirstSigner,
                FirstSigningTime = basicInformation.FirstSigningTime,
                InstallDate = basicInformation.InstallDate,
                PaymentMode = basicInformation.PaymentMode,
                InstallFee = basicInformation.InstallFee,
                ServiceFee = basicInformation.ServiceFee,
                ReceivableAmount = basicInformation.InstallFee,
                MarketFee = basicInformation.MarketFee,
                NotReceivedAmount = basicInformation.InstallFee,
                Remarks = basicInformation.Creator + "审核安装单后并同步信息到基础资料，并挂账了； " + basicInformation.Remarks,
                BelongingBusinessId = belongingBusinessid,
                BelongingBusiness = belongingBusiness
            };
            installAccountEntity.Init();
            //数据来源：客户管理系统
            installAccountEntity.DataSource = DataSourceType.CustomerManage;
            _context.InstallAccount.Add(installAccountEntity);
        }

        /// <summary>
        /// 更新CKSIMInfo
        /// </summary>
        /// <param name="creator"></param>
        /// <param name="item"></param>
        private void UpdateCKSIMInfo(string creator, CKSIMInfoApiEntity item)
        {
            var entities = _context.CKSIMInfo.FirstOrDefault(x => !x.IsDeleted && x.Id == item.entityid);
            if (null != entities)
            {
                entities.UsedCar = item.usedcar;
                entities.CarNum = item.carnum;
                entities.OwnerPhone = item.ownerphone;
                entities.FrameNumber = item.framenumber;
                entities.EquipmentID = item.equipmentid;
                entities.CarInfoISComplete = item.carInfoiscomplete == "true" ? true : false;
                entities.ZLSFBQ = item.zlsfbq == "true" ? true : false;
                entities.Updater = creator;
                entities.UpdateTime = DateTime.Now;
            }
        }

        private bool IsAddDateToCKSIMInfo(CKSIMInfoApiEntity item)
        {
            bool flag = true;
            if (string.IsNullOrEmpty(item.usedcar) && string.IsNullOrEmpty(item.carnum) && string.IsNullOrEmpty(item.carInfoiscomplete) && string.IsNullOrEmpty(item.zlsfbq))
            {
                flag = false;
            }

            return flag;
        }

        private void AddPartsEntity(string creator, List<PartsApiEntity> partsInfos, InstallEntity installEntity)
        {
            var entities = _context.parts.Where(x => !x.IsDeleted && x.InstallID == installEntity.Id);
            entities.ForEach(item => item.IsDeleted = true);

            if (installEntity.YNCKStockUp)
            {
                foreach (var item in partsInfos)
                {
                    if (!string.IsNullOrEmpty(item.partsname) && !string.IsNullOrEmpty(item.partsnum))
                    {
                        _context.parts.Add(new partsEntity
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            CreateDateTime = DateTime.Now,
                            IsDeleted = false,
                            Creator = creator,
                            InstallID = installEntity.Id,
                            PartsName = item.partsname,
                            PartsNum = item.partsnum,
                            PartsType = item.partstype,
                            //数据来源：客户管理系统
                            DataSource = DataSourceType.CustomerManage,
                    });
                    }
                }
            }
        }

        private async Task<InstallEntity> AddInstallEntity(InstallApiEntity dto, string creator, string businessid)
        {
            InstallAddDto installAddDto = new InstallAddDto
            {
                Creator = creator,
                Bussiness = dto.bussiness,
                CostomerName = dto.costomername,
                ContactTel = dto.contacttel,
                Costomerunit = dto.costomerunit,
                InstallArea = dto.installarea,
                InstallAddress = dto.installaddress,
                CostomerType = dto.costomertype,
                InstallationMode = dto.installationmode,
                InstallationStandard = dto.installationstandard,
                SiteRequirements = dto.siterequirements,
                CustomerPayment = dto.customerpayment,
                CollectingAmount = dto.collectingamount,
                IsTakeProve = dto.istakeprove=="是" ? true : false,
                IsTakeContract = dto.istakecontract == "是" ? true : false,
                IsNeedTurnTheNet = dto.isneedturnthenet == "是" ? true : false,
                IsCollectFreightInfo = dto.iscollectfreightinfo == "是" ? true : false,
                PlannedInstallationTime = dto.plannedinstallationtime,
                PlanInstalledQuantity = dto.installedquantity,
                Attention = dto.attention,
                XZRemarks = dto.xzremarks,
                XZISTH = dto.xzisth,
                installLevel = dto.installlevel,
                PlannedCSTime = dto.plannedcstime,
                CompleteStock = dto.completestock,
                ExpectedArrivalTime = dto.expectedarrivaltime,
                CKRemarks = dto.ckremarks,
                CKISTH = dto.ckisth,
                PlatformName = dto.platformname,
                PlatformRequirement = dto.platformrequirement,
                NewAndOldCostomer = dto.newandoldcostomer,
                NewAccount = dto.newaccount,
                JoinAccount = dto.joinaccount,
                VehicleContact = dto.vehiclecontact,
                VehicleOwnerTel = dto.vehiclecontact,
                JoinPlatform = dto.joinplatform,
                SubjectionMotorcade = dto.subjectionmotorcade,
                FrameNumber = dto.framenumber,
                StartInstallationTime = dto.startinstallationtime,
                StartInstallationTimestring = dto.startinstallationtimestring,
                OaOperator = creator,
                //Ordertime = dto.ordertime,
                //Ordertimestring = dto.ordertimestring,
                //JdDistributeLeafletsTime = dto.jddistributeleafletstime,
                //Coordinate = dto.coordinate,
                followup = dto.followup,
                Historicalfollowup = dto.historicalfollowup,
                IsStock = dto.isstock,
                IsdistributeLeaflets = dto.isdistributeleaflets,
                OnThePlatform = dto.ontheplatform,
                PTRemarks = dto.ptremarks,
                PTISTH = dto.ptisth,
                Iscomplete = dto.iscomplete,
                PtTreatment = dto.pttreatment,
                ShStartTime = dto.shstarttime,
                PtStartTime = dto.ptstarttime,
                //SecondCarNum = dto.secondcarnum,
                //SelfMadeNumber = dto.selfmadenumber,
                //TerminalID = dto.terminalid,
                //PlatformType = dto.platformtype,
                ServiceFee = dto.servicefee,
                ServiceFeeUnit = dto.servicefeeunit,
                PaymentMode = dto.paymentmode,
                InstallFee = dto.installfee,
                //EntryAmount = dto.entryamount,
                //NextTimePayDate = dto.nexttimepaydate,
                //EntryDate = dto.entrydate,
                //EntryDate = dto.entrytype,
                xJAreaName = dto.xjareaname,
                //NumberYNAbnormal = dto.numberynabnormal,
                YNConsult = dto.ynconsult,
                YNUnlocking = dto.ynunlocking,
                YNPlatformNameHY = dto.ynplatformnamehy,
                HYZLSFBQ = dto.hyzlsfbq,
                Enclosure = dto.enclosure,
                YNTechnologyScene = dto.yntechnologyscene,
                YNCKStockUp = dto.ynckstockup,
                CarType = dto.cartype,
            //EquipmentID = dto.equipmentid,
            //Equipment = dto.equipment,
            //RegularAccessoriesID = dto.regularaccessoriesid,
            //RegularAccessories = dto.regularaccessories,
            //CameraAccessoriesID = dto.cameraaccessoriesid,
            //CameraAccessories = dto.cameraaccessories,
            //StorageAccessoriesID = dto.storageaccessoriesid,
            //StorageAccessories = dto.storageaccessories,
            //EquipmentNumber = dto.equipmentnumber,
            //RegularAccessoriesNumber = dto.regularaccessoriesnumber,
            //CameraAccessoriesNumber = dto.cameraaccessoriesnumber,
            //StorageAccessoriesNumber = dto.storageaccessoriesnumber
        };
            //var result = await _InstallService.AddAsync(installAddDto).ConfigureAwait(false);
            var installEntity = _mapper.Map<InstallAddDto, InstallEntity>(installAddDto);
            installEntity.Init();
            installEntity.Ordertime = installEntity.CreateDateTime;
            installEntity.BusinessId = businessid;
            installEntity.IsStock = "未备货";
            installEntity.IsdistributeLeaflets = "否";
            //新增单时初始化状态为“未阅”
            installEntity.YNConsult = "未阅";
            //默认数量正常
            installEntity.NumberYNAbnormal = "数量正常";

            var area = await _context.DistributionArea.FirstOrDefaultAsync(x => x.AreaName == installEntity.InstallArea);
            if (area != null)
            {
                installEntity.xJAreaName = area.XJAreaName;
            }

            //是否上平台
            if (installEntity.OnThePlatform == "否")
            {
                installEntity.NewAndOldCostomer = null;
                installEntity.NewAccount = null;
                installEntity.SubjectionMotorcade = null;
                installEntity.VehicleContact = null;
                installEntity.PlatformName = "";
                installEntity.PlatformRequirement = null;
            }
            //数据来源：客户管理系统
            installEntity.DataSource = DataSourceType.CustomerManage;

            _context.Install.Add(installEntity);
            return installEntity;
        }

        private async Task<InstallEntity> EditInstallEntity(InstallApiEntity dto, string creator, string businessid)
        {
            var entity = _context.Install.FirstOrDefault(u => u.Id == dto.id);
            entity.Updater = creator;
            entity.UpdateTime = DateTime.Now;
            entity.BusinessId = businessid;
            entity.Bussiness = dto.bussiness;
            entity.CostomerName = dto.costomername;
            entity.ContactTel = dto.contacttel;
            entity.Costomerunit = dto.costomerunit;
            entity.InstallArea = dto.installarea;
            entity.InstallAddress = dto.installaddress;
            entity.CostomerType = dto.costomertype;
            entity.InstallationMode = dto.installationmode;
            entity.InstallationStandard = dto.installationstandard;
            entity.SiteRequirements = dto.siterequirements;
            entity.CustomerPayment = dto.customerpayment;
            entity.CollectingAmount = dto.collectingamount;
            entity.IsTakeProve = dto.istakeprove == "是" ? true : false;
            entity.IsTakeContract = dto.istakecontract == "是" ? true : false;
            entity.IsNeedTurnTheNet = dto.isneedturnthenet == "是" ? true : false;
            entity.IsCollectFreightInfo = dto.iscollectfreightinfo == "是" ? true : false;
            entity.PlannedInstallationTime = dto.plannedinstallationtime;
            entity.PlanInstalledQuantity = dto.installedquantity;
            entity.Attention = dto.attention;
            entity.XZRemarks = dto.xzremarks;
            entity.XZISTH = dto.xzisth;
            entity.installLevel = dto.installlevel;
            entity.PlannedCSTime = dto.plannedcstime;
            entity.CompleteStock = dto.completestock;
            entity.ExpectedArrivalTime = dto.expectedarrivaltime;
            entity.CKRemarks = dto.ckremarks;
            entity.CKISTH = dto.ckisth;
            entity.PlatformName = dto.platformname;
            entity.PlatformRequirement = dto.platformrequirement;
            entity.NewAndOldCostomer = dto.newandoldcostomer;
            entity.NewAccount = dto.newaccount;
            entity.JoinAccount = dto.joinaccount;
            entity.VehicleContact = dto.vehiclecontact;
            entity.VehicleOwnerTel = dto.vehiclecontact;
            entity.JoinPlatform = dto.joinplatform;
            entity.SubjectionMotorcade = dto.subjectionmotorcade;
            entity.FrameNumber = dto.framenumber;
            entity.StartInstallationTime = dto.startinstallationtime;
            entity.StartInstallationTimestring = dto.startinstallationtimestring;
            //entity.OaOperator = creator;
            entity.followup = dto.followup;
            entity.Historicalfollowup = dto.historicalfollowup;
            //entity.IsStock = dto.isstock;
            //entity.IsdistributeLeaflets = dto.isdistributeleaflets;
            entity.OnThePlatform = dto.ontheplatform;
            entity.PTRemarks = dto.ptremarks;
            entity.PTISTH = dto.ptisth;
            entity.Iscomplete = dto.iscomplete;
            entity.PtTreatment = dto.pttreatment;
            entity.ShStartTime = dto.shstarttime;
            entity.PtStartTime = dto.ptstarttime;
            entity.ServiceFee = dto.servicefee;
            entity.ServiceFeeUnit = dto.servicefeeunit;
            entity.PaymentMode = dto.paymentmode;
            entity.InstallFee = dto.installfee;
            //entity.YNConsult = dto.ynconsult;
            entity.YNUnlocking = dto.ynunlocking;
            entity.YNPlatformNameHY = dto.ynplatformnamehy;
            entity.HYZLSFBQ = dto.hyzlsfbq;
            entity.Enclosure = dto.enclosure;
            entity.YNTechnologyScene = dto.yntechnologyscene;
            entity.YNCKStockUp = dto.ynckstockup;
            entity.CarType = dto.cartype;

            var area = await _context.DistributionArea.FirstOrDefaultAsync(x => x.AreaName == entity.InstallArea);
            if (area != null)
            {
                entity.xJAreaName = area.XJAreaName;
            }

            //是否上平台
            if (entity.OnThePlatform == "否")
            {
                entity.NewAndOldCostomer = null;
                entity.NewAccount = null;
                entity.SubjectionMotorcade = null;
                entity.VehicleContact = null;
                entity.PlatformName = "";
                entity.PlatformRequirement = null;
            }

            _context.Install.Update(entity);
            return entity;
        }

        /// <summary>
        /// 获取配件列表
        /// </summary>
        /// <param name="installID">安装单ID</param>
        /// <param name="type">类型</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取配件列表")]
        public async Task<IActionResult> PostPartsList(string installID, int type)
        {
            var partstype = "设备";
            if (type == 1)
                partstype = "常规配件";
            else if (type == 2)
                partstype = "摄像头配件";
            else if (type == 3)
                partstype = "存储配件";

            List<PartsApiEntity> partsApiList = new List<PartsApiEntity>();
            List<partsEntity> partsList = new List<partsEntity>();
            partsList = await _context.parts.Where(x => !x.IsDeleted && x.InstallID == installID && x.PartsType == partstype).ToListAsync().ConfigureAwait(false);
            foreach (var item in partsList)
            {
                PartsApiEntity partsApiEntity = new PartsApiEntity
                {
                    partsname = item.PartsName,
                    partsnum = item.PartsNum
                };
                partsApiList.Add(partsApiEntity);
            }

            return Json(partsApiList);
        }

        /// <summary>
        /// 获取cksiminfo列表
        /// </summary>
        /// <param name="installID">安装单ID</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取配件列表")]
        public async Task<IActionResult> PostcksiminfoList(string installID)
        {
            List<CKSIMInfoApiEntity> cksiminfoApiList = new List<CKSIMInfoApiEntity>();
            List<CKSIMInfoEntity> cksiminfoList = new List<CKSIMInfoEntity>();
            cksiminfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == installID).ToListAsync().ConfigureAwait(false);
            foreach (var item in cksiminfoList)
            {
                CKSIMInfoApiEntity cksiminfoApiEntity = new CKSIMInfoApiEntity
                {
                    usedcar = item.UsedCar,
                    carnum = item.CarNum,
                    installtime = item.installTime,
                    ownerphone = item.OwnerPhone,
                    framenumber = item.FrameNumber,
                    equipmentid = item.EquipmentID,
                    carInfoiscomplete = item.CarInfoISComplete == true ? "true" : "false",
                    zlsfbq = item.ZLSFBQ == true ? "true" : "false",
                    entityid = item.Id
                };
                cksiminfoApiList.Add(cksiminfoApiEntity);
            }

            return Json(cksiminfoApiList);
        }
    }
}
