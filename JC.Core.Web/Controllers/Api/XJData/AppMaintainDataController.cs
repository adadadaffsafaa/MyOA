using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.XJData;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Models.XJData;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using JC.Core.Infrastructure;
using JC.Core.Interfaces.XJData;
using System.IO;
using System.Drawing;
using JC.Core.Infrastructure.Extentions;
using Newtonsoft.Json;
using JC.Core.Models.SMS;
using JC.Core.Interfaces.SMS;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Interfaces.Notifications;
using Microsoft.Extensions.Options;

namespace JC.Core.Web.Controllers.Api
{
    [IgnoreRightFilter]
    public class AppMaintainDataController : Controller
    {
        private readonly IAppMaintainDataService _appmaintaindataService;
        private readonly IMaintainDataService _maintaindataService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly ITypeGroupService _TypeGroupService;
        private readonly IUserService _userService;
        private readonly ISMSDataService _smsDataService;
        private readonly IDingTalkService _dingTalkService;
        private readonly INotificationConfigService _notificationConfigService;
        private readonly DingTalkSetting _dingTalkSetting;

        public AppMaintainDataController(
            IAppMaintainDataService appmaintaindataService,
            IMaintainDataService maintaindataService, 
            IMapper mapper, 
            MySQLContext context, 
            ITypeGroupService _TypeGroupSvc, 
            IUserService userService, 
            ISMSDataService smsDataService, 
            IDingTalkService dingTalkService,
            INotificationConfigService notificationConfigService, 
            IOptionsSnapshot<DingTalkSetting> opt)
        {
            _maintaindataService = maintaindataService;
            _mapper = mapper;
            _context = context;
            _TypeGroupService = _TypeGroupSvc;
            _userService = userService;
            _appmaintaindataService = appmaintaindataService;
            _smsDataService = smsDataService;
            _dingTalkService = dingTalkService;
            _notificationConfigService = notificationConfigService;
            _dingTalkSetting = opt.Value;
        }

        #region---F7移动端：【我的任务】模块---

        ///<samary>
        ///获取区域内维护任务
        ///</samary>
        ///<returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取区域内维护任务")]
        public async Task<IActionResult> GetMaintainAreaSum(string Time_, string UserID)
        {
            List<TaskAllocationDto> list = new List<TaskAllocationDto>();
            List<MaintainDataDto> CKSIM = new List<MaintainDataDto>();
            //维护单技服负责人
            MaintainDataEntity DutyMan = null;
            MaintainDataEntity WorkMan = null;
            MaintainDataEntity WorkMan1 = null;
            //维护单技服负责人
            var UserData = await _context.Users.Where(y => !y.IsDeleted && y.Id == UserID).FirstOrDefaultAsync().ConfigureAwait(false);//当前登录人
            var realName = UserData.RealName; //当前登录人真实姓名
            var loginName = UserData.LoginName; //当前登录人登录账号
            // 根据当前登录人查到维护单，查看是否存在其他技服人员
            var maintainDataList = await _context.MaintainData.Where(y => !y.IsDeleted).ToListAsync().ConfigureAwait(false);
            if (null != maintainDataList && maintainDataList.Count > 0)
            {
                DutyMan = maintainDataList.Where(a => a.DutyMan == realName).FirstOrDefault();
                WorkMan = maintainDataList.Where(a => a.WorkMan == realName).FirstOrDefault();
                WorkMan1 = maintainDataList.Where(a => a.WorkMan1 == realName).FirstOrDefault();

                //管理员能看到所有维护单
                if (loginName == "admin" || realName == "技服管理员")
                {
                    var maintainDataList0 = maintainDataList.Where(y => (y.Maintainlevel == "立即" || y.Maintainlevel == "当天" || y.Maintainlevel == "常规") && y.MaintainDate == Convert.ToDateTime(Time_) && (y.IsOver == "未完成" || y.IsOver == null)).ToList();
                    if (null != maintainDataList0 && maintainDataList0.Count > 0)
                    {
                        var groupbyArea = maintainDataList0.GroupBy(x => x.Area);
                        foreach (var item in groupbyArea)
                        {
                            MaintainDataDto ckDto = new MaintainDataDto()
                            {
                                Area = item.FirstOrDefault().Area,
                            };
                            CKSIM.Add(ckDto);
                        }

                        foreach (var item_ in CKSIM)
                        {
                            if (item_.Area.IsNotBlank())
                            {
                                var Counts = maintainDataList0.Where(x => x.Area == item_.Area).Count();
                                TaskAllocationDto List_ = new TaskAllocationDto()
                                {
                                    key = item_.Area.ToString(),
                                    count = Counts.ToString()
                                };
                                list.Add(List_);
                            }
                        }
                    }
                }
                else
                {
                    if (DutyMan != null)
                    {
                        var maintainDataList1 = maintainDataList.Where(y => (y.Maintainlevel == "立即" || y.Maintainlevel == "当天" || y.Maintainlevel == "常规") && y.MaintainDate == Convert.ToDateTime(Time_) && y.DutyMan == DutyMan.DutyMan && (y.IsOver == "未完成" || y.IsOver == null)).ToList();

                        if (null != maintainDataList1 && maintainDataList1.Count > 0)
                        {
                            var groupbyArea = maintainDataList1.GroupBy(x => x.Area);
                            foreach (var item in groupbyArea)
                            {
                                MaintainDataDto ckDto = new MaintainDataDto()
                                {
                                    Area = item.FirstOrDefault().Area,
                                };
                                CKSIM.Add(ckDto);
                            }

                            foreach (var item_ in CKSIM)
                            {
                                if (item_.Area.IsNotBlank())
                                {
                                    var Counts = maintainDataList1.Where(x => x.Area == item_.Area).Count();
                                    TaskAllocationDto List_ = new TaskAllocationDto()
                                    {
                                        key = item_.Area.ToString(),
                                        count = Counts.ToString()
                                    };
                                    list.Add(List_);
                                }
                            }
                        }
                    }
                    if (WorkMan != null)
                    {
                        var maintainDataList2 = maintainDataList.Where(y => (y.Maintainlevel == "立即" || y.Maintainlevel == "当天" || y.Maintainlevel == "常规") && y.MaintainDate == Convert.ToDateTime(Time_) && y.WorkMan == WorkMan.WorkMan && (y.IsOver == "未完成" || y.IsOver == null)).ToList();

                        if (null != maintainDataList2 && maintainDataList2.Count > 0)
                        {
                            var groupbyArea = maintainDataList2.GroupBy(x => x.Area);
                            foreach (var item in groupbyArea)
                            {
                                MaintainDataDto ckDto = new MaintainDataDto()
                                {
                                    Area = item.FirstOrDefault().Area,
                                };
                                CKSIM.Add(ckDto);
                            }

                            foreach (var item_ in CKSIM)
                            {
                                if (item_.Area.IsNotBlank())
                                {
                                    var Counts = maintainDataList2.Where(x => x.Area == item_.Area).Count();
                                    TaskAllocationDto List_ = new TaskAllocationDto()
                                    {
                                        key = item_.Area.ToString(),
                                        count = Counts.ToString()
                                    };
                                    list.Add(List_);
                                }
                            }
                        }
                    }
                    if (WorkMan1 != null)
                    {
                        var maintainDataList3 = maintainDataList.Where(y => (y.Maintainlevel == "立即" || y.Maintainlevel == "当天" || y.Maintainlevel == "常规") && y.MaintainDate == Convert.ToDateTime(Time_) && y.WorkMan1 == WorkMan1.WorkMan1 && (y.IsOver == "未完成" || y.IsOver == null)).ToList();

                        if (null != maintainDataList3 && maintainDataList3.Count > 0)
                        {
                            var groupbyArea = maintainDataList3.GroupBy(x => x.Area);
                            foreach (var item in groupbyArea)
                            {
                                MaintainDataDto ckDto = new MaintainDataDto()
                                {
                                    Area = item.FirstOrDefault().Area,
                                };
                                CKSIM.Add(ckDto);
                            }

                            foreach (var item_ in CKSIM)
                            {
                                if (item_.Area.IsNotBlank())
                                {
                                    var Counts = maintainDataList3.Where(x => x.Area == item_.Area).Count();
                                    TaskAllocationDto List_ = new TaskAllocationDto()
                                    {
                                        key = item_.Area.ToString(),
                                        count = Counts.ToString()
                                    };
                                    list.Add(List_);
                                }
                            }
                        }

                    }
                }
            }
            return Json(list);
        }

        /// <summary>
        /// 获得维护任务的数量 
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得维护任务数量")]
        public async Task<IActionResult> GetMaintainTask(string Time_, string UserID)
        {
            var Now = 0;
            //var SameDay = 0;
            var Routine = 0;
            var unFinishedMaintain = 0;
            MaintainDataEntity DutyMan = null;
            MaintainDataEntity WorkMan = null;
            MaintainDataEntity WorkMan1 = null;
            //维护单技服负责人
            var UserData = await _context.Users.Where(y => !y.IsDeleted && y.Id == UserID).FirstOrDefaultAsync().ConfigureAwait(false);//当前登录人
            var realName = UserData.RealName; //当前登录人真实姓名
            var loginName = UserData.LoginName; //当前登录人登录账号
            // 根据当前登录人查到维护单，查看是否存在其他技服人员
            var maintainDataList = await _context.MaintainData.Where(y => !y.IsDeleted).ToListAsync().ConfigureAwait(false);
            if (null != maintainDataList && maintainDataList.Count > 0)
            {
                DutyMan = maintainDataList.Where(a => a.DutyMan == realName).FirstOrDefault();
                WorkMan = maintainDataList.Where(a => a.WorkMan == realName).FirstOrDefault();
                WorkMan1 = maintainDataList.Where(a => a.WorkMan1 == realName).FirstOrDefault();

                //管理员能看到所有维护单
                if (loginName == "admin" || realName == "技服管理员")
                {
                    unFinishedMaintain = maintainDataList.Where(y => !y.IsDeleted && (y.IsOver == "未完成" || y.IsOver == null)).Count();
                    var maintainDataList0 = maintainDataList.Where(y => (y.Maintainlevel == "立即" || y.Maintainlevel == "当天" || y.Maintainlevel == "常规") && y.MaintainDate == Convert.ToDateTime(Time_) && (y.IsOver == "未完成" || y.IsOver == null)).ToList();
                    if (null != maintainDataList0 && maintainDataList0.Count > 0)
                    {
                        Now = maintainDataList0.Where(y => y.Maintainlevel == "立即").Count();
                        //SameDay = maintainDataList0.Where(y => y.Maintainlevel == "当天").Count();
                        Routine = maintainDataList0.Where(y => y.Maintainlevel == "常规").Count();
                    }
                }
                else
                {
                    if (DutyMan != null)
                    {
                        var Now1 = 0;
                        //var SameDay1 = 0;
                        var Routine1 = 0;
                        var unFinishedMaintain1 = 0;

                        unFinishedMaintain1 = maintainDataList.Where(y => !y.IsDeleted && y.DutyMan == DutyMan.DutyMan && (y.IsOver == "未完成" || y.IsOver == null)).Count();
                        var maintainDataList1 = maintainDataList.Where(y => (y.Maintainlevel == "立即" || y.Maintainlevel == "当天" || y.Maintainlevel == "常规") && y.MaintainDate == Convert.ToDateTime(Time_) && y.DutyMan == DutyMan.DutyMan && (y.IsOver == "未完成" || y.IsOver == null)).ToList();

                        if (null != maintainDataList1 && maintainDataList1.Count > 0)
                        {
                            Now1 = maintainDataList1.Where(y => y.Maintainlevel == "立即").Count();
                            //SameDay1 = maintainDataList1.Where(y => y.Maintainlevel == "当天").Count();
                            Routine1 = maintainDataList1.Where(y => y.Maintainlevel == "常规").Count();
                        }

                        Now += Now1;
                        //SameDay += SameDay1;
                        Routine += Routine1;
                        unFinishedMaintain += unFinishedMaintain1;
                    }
                    if (WorkMan != null)
                    {
                        var Now2 = 0;
                        //var SameDay2 = 0;
                        var Routine2 = 0;
                        var unFinishedMaintain2 = 0;

                        unFinishedMaintain2 = maintainDataList.Where(y => !y.IsDeleted && y.WorkMan == WorkMan.WorkMan && (y.IsOver == "未完成" || y.IsOver == null)).Count();
                        var maintainDataList2 = maintainDataList.Where(y => (y.Maintainlevel == "立即" || y.Maintainlevel == "当天" || y.Maintainlevel == "常规") && y.MaintainDate == Convert.ToDateTime(Time_) && y.WorkMan == WorkMan.WorkMan && (y.IsOver == "未完成" || y.IsOver == null)).ToList();

                        if (null != maintainDataList2 && maintainDataList2.Count > 0)
                        {
                            Now2 = maintainDataList2.Where(y => y.Maintainlevel == "立即").Count();
                            //SameDay2 = maintainDataList2.Where(y => y.Maintainlevel == "当天").Count();
                            Routine2 = maintainDataList2.Where(y => y.Maintainlevel == "常规").Count();
                        }

                        Now += Now2;
                        //SameDay += SameDay2;
                        Routine += Routine2;
                        unFinishedMaintain += unFinishedMaintain2;
                    }
                    if (WorkMan1 != null)
                    {
                        var Now3 = 0;
                        //var SameDay3 = 0;
                        var Routine3 = 0;
                        var unFinishedMaintain3 = 0;

                        unFinishedMaintain3 = maintainDataList.Where(y => !y.IsDeleted && y.WorkMan1 == WorkMan1.WorkMan1 && (y.IsOver == "未完成" || y.IsOver == null)).Count();
                        var maintainDataList3 = maintainDataList.Where(y => (y.Maintainlevel == "立即" || y.Maintainlevel == "当天" || y.Maintainlevel == "常规") && y.MaintainDate == Convert.ToDateTime(Time_) && y.WorkMan1 == WorkMan1.WorkMan1 && (y.IsOver == "未完成" || y.IsOver == null)).ToList();

                        if (null != maintainDataList3 && maintainDataList3.Count > 0)
                        {
                            Now3 = maintainDataList3.Where(y => y.Maintainlevel == "立即").Count();
                            //SameDay3 = maintainDataList3.Where(y => y.Maintainlevel == "当天").Count();
                            Routine3 = maintainDataList3.Where(y => y.Maintainlevel == "常规").Count();
                        }

                        Now += Now3;
                        //SameDay += SameDay3;
                        Routine += Routine3;
                        unFinishedMaintain += unFinishedMaintain3;
                    }
                }
            }
            var RWCount = Now + "," + Routine + "," + unFinishedMaintain;//SameDay

            return Json(RWCount);
        }


        /// <summary>
        /// 获得组员维护任务的数量 
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得组员维护任务的数量")]
        public async Task<IActionResult> GetTeamMemberTask(string Sameday, string JFName)
        {
            //将时间戳转换为日期
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(Sameday + "0000000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime Time_ = dtStart.Add(toNow);

            var Now = 0;
            var SameDay = 0;
            var Routine = 0;

            //技服管理员-看到所有任务
            if (JFName == "技服管理员")
            {
                Now = _context.MaintainData.Where(y => !y.IsDeleted && y.Maintainlevel == "立即" && y.MaintainDate == Convert.ToDateTime(Time_)).Count();
                SameDay = _context.MaintainData.Where(y => !y.IsDeleted && y.Maintainlevel == "当天" && y.MaintainDate == Convert.ToDateTime(Time_)).Count();
                Routine = _context.MaintainData.Where(y => !y.IsDeleted && y.Maintainlevel == "常规" && y.MaintainDate == Convert.ToDateTime(Time_)).Count();
            }
            else
            {
                Now = _context.MaintainData.Where(y => !y.IsDeleted && y.Maintainlevel == "立即" && y.MaintainDate == Convert.ToDateTime(Time_) && (y.DutyMan == JFName || y.WorkMan == JFName || y.WorkMan1 == JFName)).Count();
                SameDay = _context.MaintainData.Where(y => !y.IsDeleted && y.Maintainlevel == "当天" && y.MaintainDate == Convert.ToDateTime(Time_) && (y.DutyMan == JFName || y.WorkMan == JFName || y.WorkMan1 == JFName)).Count();
                Routine = _context.MaintainData.Where(y => !y.IsDeleted && y.Maintainlevel == "常规" && y.MaintainDate == Convert.ToDateTime(Time_) && (y.DutyMan == JFName || y.WorkMan == JFName || y.WorkMan1 == JFName)).Count();
            }
            //组装任务数量
            var RWCount = Now + "," + SameDay + "," + Routine;

            return Json(RWCount);
        }

        /// <summary>
        /// 组员维护任务维护等级下的车辆
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-组员维护任务维护等级下的车辆")]
        public async Task<IActionResult> GetTeamMemberTaskListCar(string Maintainlevel, string Sameday, string JFName)
        {
            //将时间戳转换为日期
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(Sameday + "0000000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime Time_ = dtStart.Add(toNow);

            //父项数据
            List<IGrouping<string, MaintainDataEntity>> KHData = new List<IGrouping<string, MaintainDataEntity>>();
            //子项数据
            List<TaskAllocationDto> List = new List<TaskAllocationDto>();

            //以客户名称进行分组
            KHData = _context.MaintainData.Where(m => !m.IsDeleted && m.MaintainDate == Convert.ToDateTime(Time_) && m.Maintainlevel == Maintainlevel && (m.DutyMan == JFName || m.WorkMan == JFName || m.WorkMan1 == JFName)).ToList().GroupBy(x => x.CostomerName).ToList();

            //循环父项
            foreach (var item in KHData)
            {
                //查出子项
                var count = _context.MaintainData.Where(x => !x.IsDeleted && x.CostomerName == item.Key && x.MaintainDate == Convert.ToDateTime(Time_) && x.Maintainlevel == Maintainlevel && (x.DutyMan == JFName || x.WorkMan == JFName || x.WorkMan1 == JFName)).ToList();
                //组装子项集合
                TaskAllocationDto List_ = new TaskAllocationDto()
                {
                    key = item.Key,
                    count = count.Count().ToString(),
                    List = count.ToList()

                };
                List.Add(List_);
            }
            return Json(List);
        }

        //①获得当前登录人信息
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得当前登录人，并判断是否是技服组长")]
        public async Task<IActionResult> GetMaintainZF(string UserID)
        {
            var UserData = await _context.Users.FirstOrDefaultAsync(y => !y.IsDeleted && y.Id == UserID);
            UserEntity User = new UserEntity()
            {
                Id = UserData.Id,
                RealName = UserData.RealName,
                PostName = UserData.PostName,
                JFArea = UserData.JFArea
            };

            return Json(User);
        }

        //②判断当前登录人的岗位
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得当前登录人，并判断是否是技服组长")]
        public async Task<IActionResult> GetMaintain(string realName, string postName, string jfArea)
        {
            List<string> User = new List<string>();
            if (realName == "超级管理员")
            {
                var User_1 = _context.Users.Where(y => !y.IsDeleted && (y.PostName == "技服管理员" || y.PostName == "技服组长" || y.PostName == "技服专员")).ToList();
                foreach (var item in User_1)
                {
                    User.Add(item.RealName);
                }
            }
            if (postName == "技服管理员")
            {
                var User_2 = _context.Users.Where(y => !y.IsDeleted && (y.PostName == "技服组长" || y.PostName == "技服专员")).ToList();
                foreach (var item1 in User_2)
                {
                    User.Add(item1.RealName);
                }
            }
            if (postName == "技服组长")
            {
                var User_3 = _context.Users.Where(y => !y.IsDeleted && y.PostName == "技服专员" && y.JFArea == jfArea).ToList();
                foreach (var item2 in User_3)
                {
                    User.Add(item2.RealName);
                }
            }
            //当用户为技服专员时，无下属
            if (postName == "技服专员")
            {
                User.Add("当前用户无关联人员！");
            }

            return Json(User);
        }


        /// <summary>
        /// 维护单-根据客户维护单分组列表
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得客户分组维护单列表")]
        public async Task<IActionResult> GetMaintainTask_GroupByXJuser(string Maintainlevel, string Sameday, string UserID)
        {
            //将时间戳转换为日期
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(Sameday + "0000000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime Time_ = dtStart.Add(toNow);

            List<string> CostName = new List<string>();

            //当前用户
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);

            //管理员能看到所有维护单,其他用户只能看到与自身关联的单子，组长也是一样，只能看到与自身关联的单子
            if (UserData.FirstOrDefault().LoginName == "admin" || UserData.FirstOrDefault().RealName == "技服管理员")
            {
                IEnumerable<IGrouping<string, MaintainDataEntity>> MaintainDataGroupBy = null;
                var areaList = _context.MaintainData.Where(y => !y.IsDeleted && y.Area == Maintainlevel && y.MaintainDate == Convert.ToDateTime(Time_) && (y.IsOver == "未完成" || y.IsOver == null)).ToList().GroupBy(x => x.CostomerName);
                if (Maintainlevel == "历史未维护")
                {
                    MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && (y.IsOver == "未完成" || y.IsOver == null)).ToList().GroupBy(x => x.CostomerName);
                }
                else if (Maintainlevel == "异常维护")
                {
                    MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && y.IsOver == "异常").ToList().GroupBy(x => x.CostomerName);
                }else if(areaList.Count() > 0)
                {
                    MaintainDataGroupBy = areaList;
                }
                else {
                    MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && y.Maintainlevel == Maintainlevel && y.MaintainDate == Convert.ToDateTime(Time_) && (y.IsOver == "未完成" || y.IsOver == null)).ToList().GroupBy(x => x.CostomerName);
                }

                foreach (var item in MaintainDataGroupBy)
                {
                    var areaListCount = _context.MaintainData.Where(y => !y.IsDeleted && y.Area == Maintainlevel && y.CostomerName == item.FirstOrDefault().CostomerName && y.MaintainDate == Convert.ToDateTime(Time_) && (y.IsOver == "未完成" || y.IsOver == null)).Count();
                    if (Maintainlevel == "历史未维护")
                    {
                        var MaintainDataCount = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == item.FirstOrDefault().CostomerName && (y.IsOver == "未完成" || y.IsOver == null)).Count();
                        CostName.Add(item.FirstOrDefault().CostomerName + "(" + MaintainDataCount + ")");
                    }
                    else if (Maintainlevel == "异常维护")
                    {
                        var MaintainDataCount = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == item.FirstOrDefault().CostomerName && y.IsOver == "异常").Count();
                        CostName.Add(item.FirstOrDefault().CostomerName + "(" + MaintainDataCount + ")");
                    }else if (areaListCount > 0)
                    {
                        CostName.Add(item.FirstOrDefault().CostomerName + "(" + areaListCount + ")");
                    }
                    else
                    {
                        var MaintainDataCount = _context.MaintainData.Where(y => !y.IsDeleted && y.Maintainlevel == Maintainlevel && y.CostomerName == item.FirstOrDefault().CostomerName && y.MaintainDate == Convert.ToDateTime(Time_) && (y.IsOver == "未完成" || y.IsOver == null)).Count();
                        CostName.Add(item.FirstOrDefault().CostomerName + "(" + MaintainDataCount + ")");
                    }
                }
            }
            else
            {
                //变量数组
                List<IGrouping<string, MaintainDataEntity>> MaintainDataGroupBy;
                var areaList = _context.MaintainData.Where(y => !y.IsDeleted && y.Area == Maintainlevel && y.MaintainDate == Convert.ToDateTime(Time_) && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && (y.IsOver == "未完成" || y.IsOver == null)).ToList().GroupBy(x => x.CostomerName).ToList();
                if (Maintainlevel == "历史未维护")
                {
                    MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && (y.IsOver == "未完成" || y.IsOver == null)).ToList().GroupBy(x => x.CostomerName).ToList();
                }
                else if (Maintainlevel == "异常维护")
                {
                    MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && y.IsOver == "异常").ToList().GroupBy(x => x.CostomerName).ToList();
                }
                else if (areaList.Count() > 0)
                {
                    MaintainDataGroupBy = areaList;
                }
                else
                {
                    //与当前登录用户关联且技服“未完成”的单子
                    MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && y.Maintainlevel == Maintainlevel && y.MaintainDate == Convert.ToDateTime(Time_) && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && (y.IsOver == "未完成" || y.IsOver == null)).ToList().GroupBy(x => x.CostomerName).ToList();
                }
                
                foreach (var item in MaintainDataGroupBy)
                {
                    var areaListCount = _context.MaintainData.Where(y => !y.IsDeleted && y.Area == Maintainlevel && y.CostomerName == item.FirstOrDefault().CostomerName && y.MaintainDate == Convert.ToDateTime(Time_) && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && (y.IsOver == "未完成" || y.IsOver == null)).Count();
                    if (Maintainlevel == "历史未维护")
                    {
                        //拼接的数量
                        var MaintainDataCount = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == item.FirstOrDefault().CostomerName && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && (y.IsOver == "未完成" || y.IsOver == null)).Count();
                        CostName.Add(item.FirstOrDefault().CostomerName + "(" + MaintainDataCount + ")");
                    }
                    else if (Maintainlevel == "异常维护")
                    {
                        var MaintainDataCount = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == item.FirstOrDefault().CostomerName && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && y.IsOver == "异常").Count();
                        CostName.Add(item.FirstOrDefault().CostomerName + "(" + MaintainDataCount + ")");
                    }
                    else if (areaListCount > 0)
                    {
                        CostName.Add(item.FirstOrDefault().CostomerName + "(" + areaListCount + ")");
                    }
                    else
                    {
                        //拼接的数量
                        var MaintainDataCount = _context.MaintainData.Where(y => !y.IsDeleted && y.Maintainlevel == Maintainlevel && y.CostomerName == item.FirstOrDefault().CostomerName && y.MaintainDate == Convert.ToDateTime(Time_) && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && (y.IsOver == "未完成" || y.IsOver == null)).Count();
                        CostName.Add(item.FirstOrDefault().CostomerName + "(" + MaintainDataCount + ")");
                    }
                }
            }

            return Json(CostName);
        }

        /// <summary>
        /// 维护单-根据客户名称查询维护单名下的车辆
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据客户名称查询维护单名下的车辆")]
        public async Task<IActionResult> GetMaintenanceSheet_Car(string CostomerName, string Maintainlevel, string Sameday, string UserID)
        {
            //当前登录用户
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);
            var Name = UserData.FirstOrDefault().RealName;

            //将时间戳转换为日期
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(Sameday + "0000000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime Time_ = dtStart.Add(toNow);

            //去掉括号及括号内的内容，获得客户名称
            //var CostomerName_ = CostomerName.Replace("（", "(").Replace("）", ")");
            //CostomerName_ = Regex.Replace(CostomerName_.Replace("（", "(").Replace("）", ")"), @"\([^\(]*\)", "");

            var CostomerName_ = Regex.Replace(CostomerName, @"\([^()]*\)(?=[^()]*$)", "");

            //根据客户名称得到数据
            //var XJUserData = _context.XJUser.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_);
            //客户下的车队
            //var MotorCadeInfoData = _context.MotorCadeInfo.Where(y => !y.IsDeleted && y.XJUserId == XJUserData.FirstOrDefault().Id).ToList();

            var MotorCadeInfoData = (from x in _context.XJUser
                                     join m in _context.MotorCadeInfo on x.Id equals m.XJUserId
                                     where !x.IsDeleted && !m.IsDeleted && x.CostomerName == CostomerName_
                                     select new 
                                     {
                                         id = m.Id
                                     }).ToList();

            //循环得到所有车队下所有车，存放所有车
            List<CarAbnormalEntity> CarAbnormalData_List = new List<CarAbnormalEntity>();

            //维护车辆列表数据
            List<MaintainDataDto> _List = new List<MaintainDataDto>();


            //超级管理员可以看全部，其他用户只看到跟自己有关的
            if (UserData.FirstOrDefault().LoginName == "admin")
            {
                var areaList = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && y.Area == Maintainlevel && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsMaintain == "已安排" && (y.IsOver == "未完成" || y.IsOver == null)).ToList();
                List <MaintainDataEntity> MaintainData = null;
                if (Maintainlevel == "历史未维护")
                {
                    MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && y.IsMaintain == "已安排" && (y.IsOver == "未完成" || y.IsOver == null)).ToList();
                }
                else if (Maintainlevel == "异常维护")
                {
                    MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && y.IsMaintain == "已安排" && y.IsOver == "异常").ToList();
                }
                else if (areaList.Count() > 0)
                {
                    MaintainData = areaList;
                }
                else
                {
                    MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && y.Maintainlevel == Maintainlevel && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsMaintain == "已安排" && (y.IsOver == "未完成" || y.IsOver == null)).ToList();
                }

                //循环车队
                foreach (var item in MotorCadeInfoData)
                {
                    var item1 = item;
                    var CarAbnormalData = _context.CarAbnormal.Where(y => !y.IsDeleted && y.MotorCadeInfoId == Convert.ToString(item) && (y.AbnormalType == "不定位" || y.AbnormalType == "离线")).ToList();
                    foreach (var item_ in CarAbnormalData)
                    {
                        //如果维护跟进中已经存在此车，就不加进集合
                        var MaintainData_Car = _context.MaintainData.Where(y => !y.IsDeleted && y.CarNum == item_.CarNum).ToList();
                        if (MaintainData_Car.Count() == 0)
                        {
                            CarAbnormalEntity ab = new CarAbnormalEntity()
                            {
                                Id = item_.Id,
                                CarNum = item_.CarNum,
                                AbnormalType = item_.AbnormalType
                            };
                            CarAbnormalData_List.Add(ab);
                        }

                    }
                }

                var allCarNums = Enumerable.Empty<string>()
                                  .Concat(MaintainData?.Select(x => x.CarNum) ?? Enumerable.Empty<string>())
                                  .Concat(CarAbnormalData_List?.Select(x => x.CarNum) ?? Enumerable.Empty<string>())
                                  .Where(x => !string.IsNullOrWhiteSpace(x))
                                  .Distinct()
                                  .ToList();

                Dictionary<string, string> basicInfoDict = new();

                if (allCarNums.Count > 0)
                {
                    // 查询 BasicInformation 并转换为字典
                    var basicInfoList = await _context.BasicInformation
                                        .Where(x => !x.IsDeleted
                                                 && x.UseState != "退网"
                                                 && allCarNums.Contains(x.CarNum))
                                        .Select(x => new { x.CarNum, x.BelongingBusiness })
                                        .ToListAsync();

                    basicInfoDict = basicInfoList
                                    .GroupBy(x => x.CarNum)
                                    .ToDictionary(g => g.Key, g => g.First().BelongingBusiness);

                }

                //判断此车队下车辆是否属于巡检车队（添加巡检中存在的车，或者直接添加车）
                if (MotorCadeInfoData.Count() > 0)
                {

                    //循环添加维护跟进的车辆
                    foreach (var item in MaintainData)
                    {
                        Match mstr = Regex.Match(item.thisDriverTel, @"(?:1)\d{10}");
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            Id = item.Id,
                            CarNum = item.CarNum,
                            thisDriverTel = mstr.Value,
                            AbnormalType = item.AbnormalType,
                            CarNumber = item.CarNumber,
                            MaintainDateString = Convert.ToDateTime(item.MaintainDate).ToString("yyyy-MM-dd"),
                            BelongingBusiness = basicInfoDict.TryGetValue(item.CarNum, out var biz) ? biz : "",
                            Remarks = item.Remarks
                        };
                        _List.Add(ab);
                    }
                    //循环添加巡检当中【离线或者不定位】的车
                    foreach (var item_ in CarAbnormalData_List)
                    {
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            CarNum = item_.CarNum,
                            AbnormalType = item_.AbnormalType,
                            thisDriverTel = item_.thisDriverTel,
                            CarNumber = item_.CarNumber,
                            MaintainDateString = Convert.ToDateTime(item_.MaintainDate).ToString("yyyy-MM-dd"),
                            BelongingBusiness = basicInfoDict.TryGetValue(item_.CarNum, out var biz) ? biz : "",
                            Remarks = item_.Remarks
                        };
                        _List.Add(ab);
                    }
                }
                else
                {//直接添加的车
                    foreach (var item in MaintainData)
                    {
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            Id = item.Id,
                            CarNum = item.CarNum,
                            thisDriverTel = item.thisDriverTel,
                            AbnormalType = item.AbnormalType,
                            CarNumber = item.CarNumber,
                            MaintainDateString = Convert.ToDateTime(item.MaintainDate).ToString("yyyy-MM-dd"),
                            BelongingBusiness = basicInfoDict.TryGetValue(item.CarNum, out var biz) ? biz : "",
                            Remarks = item.Remarks
                        };
                        _List.Add(ab);
                    }


                }

            }
            else
            {
                List<MaintainDataEntity> MaintainData = null;
                var areaList = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && y.Area == Maintainlevel && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsMaintain == "已安排" && (y.DutyMan == Name || y.WorkMan == Name || y.WorkMan1 == Name) && (y.IsOver == "未完成" || y.IsOver == null)).ToList();
                if (Maintainlevel == "历史未维护")
                {
                    MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && (y.DutyMan == Name || y.WorkMan == Name || y.WorkMan1 == Name) && y.IsMaintain == "已安排" && (y.IsOver == "未完成" || y.IsOver == null)).ToList();
                }
                else if (Maintainlevel == "异常维护")
                {
                    MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && (y.DutyMan == Name || y.WorkMan == Name || y.WorkMan1 == Name) && y.IsMaintain == "已安排" && y.IsOver == "异常").ToList();
                }
                else if (areaList.Count() > 0)
                {
                    MaintainData = areaList;
                }
                else
                {
                    //根据客户名称，维护级别，维护日期  查出维护表数据........查出的是跟当前登录用户有关的维护单
                    MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && y.Maintainlevel == Maintainlevel && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsMaintain == "已安排" && (y.DutyMan == Name || y.WorkMan == Name || y.WorkMan1 == Name) && (y.IsOver == "未完成" || y.IsOver == null)).ToList();
                }

                //循环车队
                foreach (var item in MotorCadeInfoData)
                {
                    var CarAbnormalData = _context.CarAbnormal.Where(y => !y.IsDeleted && y.MotorCadeInfoId == Convert.ToString(item) && (y.AbnormalType == "不定位" || y.AbnormalType == "离线")).ToList();
                    foreach (var item_ in CarAbnormalData)
                    {
                        //如果维护跟进中已经存在此车，就不加进集合
                        var MaintainData_Car = _context.MaintainData.Where(y => !y.IsDeleted && y.CarNum == item_.CarNum).ToList();
                        if (MaintainData_Car.Count() == 0)
                        {
                            CarAbnormalEntity ab = new CarAbnormalEntity()
                            {
                                Id = item_.Id,
                                CarNum = item_.CarNum,
                                AbnormalType = item_.AbnormalType
                            };
                            CarAbnormalData_List.Add(ab);
                        }

                    }
                }

                var allCarNums = Enumerable.Empty<string>()
                                 .Concat(MaintainData?.Select(x => x.CarNum) ?? Enumerable.Empty<string>())
                                 .Concat(CarAbnormalData_List?.Select(x => x.CarNum) ?? Enumerable.Empty<string>())
                                 .Where(x => !string.IsNullOrWhiteSpace(x))
                                 .Distinct()
                                 .ToList();

                Dictionary<string, string> basicInfoDict = new();

                if (allCarNums.Count > 0)
                {
                     // 查询 BasicInformation 并转换为字典
                     var basicInfoList = await _context.BasicInformation
                                         .Where(x => !x.IsDeleted
                                                  && x.UseState != "退网"
                                                  && allCarNums.Contains(x.CarNum))
                                         .Select(x => new { x.CarNum, x.BelongingBusiness })
                                         .ToListAsync();

                     basicInfoDict = basicInfoList
                                     .GroupBy(x => x.CarNum)
                                     .ToDictionary(g => g.Key, g => g.First().BelongingBusiness);
                    
                }

                //判断此车队下车辆是否属于巡检车队（添加巡检中存在的车，或者直接添加车）
                if (MotorCadeInfoData.Count() > 0)
                {
                    //循环添加维护跟进的车辆
                    foreach (var item in MaintainData)
                    {
                        Match mstr = Regex.Match(item.thisDriverTel, @"(?:1)\d{10}");
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            Id = item.Id,
                            CarNum = item.CarNum,
                            thisDriverTel = mstr.Value,
                            AbnormalType = item.AbnormalType,
                            CarNumber = item.CarNumber,
                            MaintainDateString = Convert.ToDateTime(item.MaintainDate).ToString("yyyy-MM-dd"),
                            BelongingBusiness = basicInfoDict.TryGetValue(item.CarNum, out var biz) ? biz : "",
                            Remarks = item.Remarks
                        };
                        _List.Add(ab);
                    }
                    //循环添加巡检当中【离线或者不定位】的车
                    foreach (var item_ in CarAbnormalData_List)
                    {
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            CarNum = item_.CarNum,
                            AbnormalType = item_.AbnormalType,
                            thisDriverTel = item_.thisDriverTel,
                            CarNumber = item_.CarNumber,
                            MaintainDateString = Convert.ToDateTime(item_.MaintainDate).ToString("yyyy-MM-dd"),
                            BelongingBusiness = basicInfoDict.TryGetValue(item_.CarNum, out var biz) ? biz : "",
                            Remarks = item_.Remarks
                        };
                        _List.Add(ab);
                    }
                }
                else
                {//直接添加的车
                    foreach (var item in MaintainData)
                    {
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            Id = item.Id,
                            CarNum = item.CarNum,
                            thisDriverTel = item.thisDriverTel,
                            AbnormalType = item.AbnormalType,
                            CarNumber = item.CarNumber,
                            MaintainDateString = Convert.ToDateTime(item.MaintainDate).ToString("yyyy-MM-dd"),
                            BelongingBusiness = basicInfoDict.TryGetValue(item.CarNum, out var biz) ? biz : "",
                            Remarks = item.Remarks
                        };
                        _List.Add(ab);
                    }


                }

            }


            //排序【维护跟进列表中存在的】【新增的维护单的】都显示在列表最上面
            _List = _List.OrderByDescending(p => p.MaintainDateString).ToList();

            return Json(_List);
        }

        /// <summary>
        /// 维护单置顶块信息栏-查询巡检用户的信息
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-查询巡检用户的信息")]
        public async Task<IActionResult> GetXJUserInfo(string CostomerName)
        {
            //去掉括号及括号内的内容
            var CostomerName_ = CostomerName.Replace("（", "(").Replace("）", ")");
            CostomerName_ = Regex.Replace(CostomerName_.Replace("（", "(").Replace("）", ")"), @"\([^\(]*\)", "");

            var XJUserData = _context.XJUser.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_);


            return Json(XJUserData);
        }

        /// <summary>
        /// 维护单处理-设备配件信息
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-查询配件信息")]
        public async Task<IActionResult> GetPartsInfo()
        {
            //字典单独维护配件信息，方便后期技服人员需要自己添加所需配件信息
            var list =await _appmaintaindataService.GetPartsInfo("PartsInfo");

            return Json(list);
        }

        /// <summary>
        /// 维护单处理-设备配件信息设备下的-设备种类
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-查询配件信息下设备的设备种类")]
        public async Task<IActionResult> GetSBType()
        {
            //字典单独维护配件信息，方便后期技服人员需要自己添加所需配件信息
            var list = await _appmaintaindataService.GetPartsInfo("EquipmentType");

            return Json(list);
        }


        /// <summary>
        /// 维护单处理-根据id查询维护单信息
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据id查询维护单信息")]
        public async Task<IActionResult> GetID_SelectMaintainData(string id)
        {
            //根据id查询维护单
            var dto = await _maintaindataService.FindAsync(id);

            if (dto.ProcessMess != null)
                dto.ProcessMess = Convert.ToString(dto.ProcessMess).Split("  |  ")[1];

            return Json(dto);
        }

        /// <summary>
        /// 维护单处理-修改维护单
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-F7移动端-修改维护单")]
        public async Task<IActionResult> UpdataMaintaindataList(MaintainDataUpdateDto dto)
        {
            //当前登录人ID

            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.UserID);

            //根据id查询维护单
            var Entity_MaintainData = await _context.MaintainData.FirstOrDefaultAsync(m => m.Id == dto.Id);
            Entity_MaintainData.CarNum = dto.CarNum;
            Entity_MaintainData.CarNumber = dto.CarNumber;
            Entity_MaintainData.troubleMess = dto.troubleMess;
            Entity_MaintainData.TechnicalProposal = dto.TechnicalProposal;
            Entity_MaintainData.ThisMaintainMess = dto.ThisMaintainMess;
            Entity_MaintainData.ShareMess = dto.ShareMess;
            Entity_MaintainData.CommunicateExperience = dto.CommunicateExperience;
            Entity_MaintainData.thisDriverTel = dto.thisDriverTel;
            Entity_MaintainData.ThisContact = dto.thisDriverTel;
            Entity_MaintainData.YNArtificialDestruction = dto.YNArtificialDestruction;//是否人为破坏
            Entity_MaintainData.PhotographURL = dto.PhotographURL;//拍照留证
            Entity_MaintainData.MaintainMatter = dto.MaintainMatter;//注意事项

            //录单人
            Entity_MaintainData.Recorder = entity_User.RealName;
            //录单时间
            Entity_MaintainData.RecorderTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            Entity_MaintainData.YNReplacementParts = dto.YNReplacementParts == null ? null : dto.YNReplacementParts;//是否更换配件
            if (dto.YNReplacementParts == "是")
            {
                Entity_MaintainData.PartsInfo = dto.PartsInfo;//配件信息

                Entity_MaintainData.SBType = dto.SBType;//设备种类
                Entity_MaintainData.SBTmodel = dto.SBTmodel;//设备型号
                Entity_MaintainData.SBLX = dto.SBLX;//设备类型

                Entity_MaintainData.SimNumber = dto.SimNumber;//SIM卡号
                Entity_MaintainData.SimOther = dto.SimOther;//sim卡其他情况
            }


            Entity_MaintainData.IsOver = "已完成";

            if (dto.ProcessMess != null)    //处理情况只存最后记录
            {
                Entity_MaintainData.ProcessMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.ProcessMess + "  |  " + entity_User.RealName + "\r\n";//维护跟进情况
            }

            if (Entity_MaintainData.TechnicalServiceSmsNoticeTelephone.IsNotBlank())
            {
                var telephoneList = Entity_MaintainData.TechnicalServiceSmsNoticeTelephone.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();
                foreach (var item in telephoneList)
                {
                    var templateParam = JsonConvert.SerializeObject(new { costomername = Entity_MaintainData.CostomerName, carnum = Entity_MaintainData.CarNum, abnormaltype = Entity_MaintainData.AbnormalType, currenttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                    var content = "尊敬的" + Entity_MaintainData.CostomerName + "，您的" + Entity_MaintainData.CarNum + "关于" + Entity_MaintainData.AbnormalType + "的维护，于" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "已检查维修正常，祝您生活愉快，谢谢！";
                    SMSDataAddDto sMSDataAdd = new();
                    sMSDataAdd.Phone = item;
                    sMSDataAdd.Sign = "佳创天狮";
                    sMSDataAdd.TemplateCode = "SMS_491405397";
                    sMSDataAdd.Content = content;
                    sMSDataAdd.TemplateParamJson = templateParam;
                    sMSDataAdd.Creator = entity_User.RealName;

                    await _smsDataService.AutomaticSendSMSAsync(sMSDataAdd);
                }
            }

            var x = await _context.SaveChangesAsync();

            if (x > 0)
            {
                var dingTalkNotice = await _context.DingTalkNotice.FirstOrDefaultAsync(x => x.AssociationId == Entity_MaintainData.Id && x.Type == 1);
                if (dingTalkNotice == null)
                {
                    var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && x.CarNum == Entity_MaintainData.CarNum && x.UseState == "在网");
                    if (basicInformation != null && basicInformation.BelongingBusinessId.IsNotBlank())
                    {
                        var users = await _context.Users.FirstOrDefaultAsync(x => basicInformation.BelongingBusinessId == x.Id);
                        if (users != null)
                        {
                            if (users.DUserId.IsNotBlank())
                            {
                                var token = _dingTalkService.GetDingTalkAccessToken();
                                string agentId = _dingTalkSetting.AgentId;
                                string content =
                                                $"**车辆维护完成提醒！**\n\n" +
                                                $"客户名称：{Entity_MaintainData.CostomerName}\n\n" +
                                                $"车牌号：{Entity_MaintainData.CarNum}\n\n" +
                                                $"异常类型：{Entity_MaintainData.AbnormalType}。";
                                await _dingTalkService.SendWorkNoticeAsync(token, agentId, users.RealName, users.Id, users.DUserId, Entity_MaintainData.Id, 1, content, "车辆维护完成提醒", true);

                                string content1 =
                                              $"**车辆维护完成提醒！**\n\n" +
                                              $"所属业务员：{users.RealName}\n\n" +
                                              $"客户名称：{Entity_MaintainData.CostomerName}\n\n" +
                                              $"车牌号：{Entity_MaintainData.CarNum}\n\n" +
                                              $"异常类型：{Entity_MaintainData.AbnormalType}。";

                                await _dingTalkService.SendWorkNoticeAsync(token, agentId, "王慧英", "fe73d26053bf45f79806f70570ab3b83", "manager7590", Entity_MaintainData.Id, 1, content1, "车辆维护完成提醒", true);
                                await _dingTalkService.SendWorkNoticeAsync(token, agentId, "董翠环", "eed5db992f984ec4bada1f5a850af914", "024165024433613682", Entity_MaintainData.Id, 1, content1, "车辆维护完成提醒", true);
                            }

                            string notificationType = "MaintainComplete";
                            var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                            if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                            {
                                await _notificationConfigService.SendNotificationError(config, notificationType);
                            }
                            else
                            {
                                var message = config.MessageTemplate?
                                            .Replace("{CarNum}", Entity_MaintainData.CarNum ?? "")
                                            .Replace("{CostomerName}", Entity_MaintainData.CostomerName ?? "")
                                            .Replace("{AbnormalType}", Entity_MaintainData.AbnormalType ?? "")
                                            .Replace("{MaintainData}", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));

                                var message1 = $"所属业务员：{users?.RealName ?? ""}\n" +
                                             config.MessageTemplate?
                                            .Replace("{CarNum}", Entity_MaintainData.CarNum ?? "")
                                            .Replace("{CostomerName}", Entity_MaintainData.CostomerName ?? "")
                                            .Replace("{AbnormalType}", Entity_MaintainData.AbnormalType ?? "")
                                            .Replace("{MaintainData}", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                                await _notificationConfigService.SendNotificationToUserAsync(config, message, users.RealName, users.Id);
                                await _notificationConfigService.SendNotificationToUserAsync(config, message1, "董翠环", "eed5db992f984ec4bada1f5a850af914");
                                await _notificationConfigService.SendNotificationToUserAsync(config, message1, "王慧英", "fe73d26053bf45f79806f70570ab3b83");
                            }
                        }
                    }
                }
            }

            //提交：成功返回true，否则false
            return Json(x);
        }

        /// <summary>
        /// 维护单处理-根据id查到车辆信息
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据id查到车辆信息")]
        public async Task<IActionResult> GetCarandType(string MaintainDataID)
        {
            //根据id查询车辆和故障类型
            var CarAndType = await _context.MaintainData.FirstOrDefaultAsync(m => m.Id == MaintainDataID);

            return Json(CarAndType);
        }

        /// <summary>
        /// 维护单处理-根据车牌查到车辆信息
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据车牌查到车辆信息")]
        public async Task<IActionResult> GetCarNumandType(string CarNum)
        {
            //根据id查询车辆和故障类型
            var CarAndType = await _context.CarAbnormal.FirstOrDefaultAsync(m => m.CarNum == CarNum);

            return Json(CarAndType);
        }

        /// <summary>
        /// 维护单处理-添加维护单
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-F7移动端-添加维护单")]
        public async Task<IActionResult> AddMaintaindataList(MaintainDataAddDto dto)
        {
            //当前登录人ID
            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.UserID);

            //根据车牌查车队
            var entity_carabnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.CarNum == dto.CarNum);
            if (null != entity_carabnormal)
            {
                var entity_motorcadeinfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == entity_carabnormal.MotorCadeInfoId);
                //巡检用户
                var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_motorcadeinfo.XJUserId);

                var entity = _mapper.Map<MaintainDataAddDto, MaintainDataEntity>(dto);
                //初始化实体
                entity.Init();

                //__________________________移动端表单字段________________________________________
                entity.CarNum = dto.CarNum;
                entity.troubleMess = dto.troubleMess;//故障类型
                entity.TechnicalProposal = dto.TechnicalProposal;//技术建议

                entity.YNArtificialDestruction = dto.YNArtificialDestruction;//是否人为破坏
                if (dto.YNArtificialDestruction == "是")
                {
                    entity.PhotographURL = dto.PhotographURL;
                }

                entity.YNReplacementParts = dto.YNReplacementParts;//是否更换配件
                if (dto.YNReplacementParts == "是")
                {
                    entity.PartsInfo = dto.PartsInfo;
                }

                entity.ThisContact = dto.ThisContact;//本次联系人
                if (dto.ThisContact != null)
                {
                    entity.thisDriverTel = dto.thisDriverTel;
                }

                //entity.ProcessMess = dto.ProcessMess;//维护情况（拼接维护的时间和当前登录人）
                if (dto.ProcessMess != null)    //处理情况只存最后记录
                {

                    entity.ProcessMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.ProcessMess + "  |  " + entity_User.RealName + "\r\n";//维护跟进情况
                }

                entity.ShareMess = dto.ShareMess;//维护心得
                entity.CommunicateExperience = dto.CommunicateExperience;//沟通心得
                                                                         //___________________________自动填充字段_________________________________________
                entity.MotorCadeName = entity_motorcadeinfo.MotorCadeName;//车队名称
                entity.CostomerType = entity_XJUser.UserType;//客户类型
                entity.CostomerName = entity_XJUser.CostomerName;//客户名称
                entity.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                entity.MaintainDate = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));//维护日期
                entity.AbnormalTime = entity_carabnormal.AbnormalDate;//异常的时间
                entity.AbnormalDate = entity_carabnormal.AbnormalDuration.ToString();//异常时常
                entity.Bussiness = entity_XJUser.Business;//业务负责人
                entity.Maintainlevel = "常规";// 维护级别
                entity.AbnormalType = entity_carabnormal.AbnormalType;//异常类型
                entity.IsMaintain = "已安排";//是否安排维护
                entity.IsOver = "已完成";//技服是否完成
                                      //entity.ISNYStatement = "是";//是否结单

                //判断责任人是否为技服人员
                if (entity_User.PostName == "技服组长" || entity_User.PostName == "技服专员")
                {
                    entity.DutyMan = entity_User.RealName;
                }

                //录单人
                entity.Recorder = entity_User.RealName;
                //录单时间
                entity.RecorderTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                _context.MaintainData.Add(entity);
                var x = await _context.SaveChangesAsync();

                return Json(x);
            }
            else{
                return Json(false);
            }
           
        }

        /// <summary>
        /// 添加车辆异常记录
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-F7移动端-添加车辆异常记录")]
        public async Task<IActionResult> AddAbnormalRecord(AbnormalRecordAddDto dto)
        {
            var entity_Maintaindata = await _context.MaintainData.FirstOrDefaultAsync(u => u.Id == dto.MaintainDataID);
            //var url = Base64ToImage(dto.Image,"", Guid.NewGuid().ToString("N"));            

            //如果异常记录表中已经存在与维护跟进表的关联数据，则在此条数据上更新,不存在则新增
            //var entity_AbnormalRecord = await _context.AbnormalRecord.FirstOrDefaultAsync(u => u.MaintainDataID == dto.MaintainDataID);
            //if (entity_AbnormalRecord != null)
            //{
            //    //存在则更新
            //    entity_AbnormalRecord.MaintainDataID = entity_Maintaindata.Id;
            //    entity_AbnormalRecord.CarNum = dto.CarNum;
            //    entity_AbnormalRecord.FaultType = dto.FaultType;
            //    entity_AbnormalRecord.AbnormalType = dto.AbnormalType;
            //    entity_AbnormalRecord.AbnormalSituation = dto.AbnormalSituation;
            //    entity_AbnormalRecord.NexTimeOfAppointment = dto.NexTimeOfAppointment;
            //    entity_AbnormalRecord.TechnicalProposal = dto.TechnicalProposal;
            //    entity_AbnormalRecord.GPSAddress = dto.GPSAddress;
            //    entity_AbnormalRecord.ImgUrl = dto.Image;

            //}
            //else
            //{
                //不存在则新增
                var entity = _mapper.Map<AbnormalRecordAddDto, AbnormalRecordEntity>(dto);
                //初始化实体
                entity.Init();
                //在维护单中此车存在的情况下，将与异常记录表关联
                entity.ImgUrl = dto.Image;
                entity.MaintainDataID = entity_Maintaindata.Id;

                _context.AbnormalRecord.Add(entity);

                

            //}
            //油针坏
            if (dto.AbnormalSituation == "油针坏")
            {
                var oilabnorentity = await _context.OilAbnormal.FirstOrDefaultAsync(m => !m.IsDeleted && m.CarNum == entity_Maintaindata.CarNum && m.Type == (entity_Maintaindata.AbnormalType == "OΩ" ? "1" : entity_Maintaindata.AbnormalType == "车跑直线" ? "2" : entity_Maintaindata.AbnormalType == "曲线凌乱" ? "5" : ""));
                if (oilabnorentity != null)
                {
                    oilabnorentity.HandleType = 3;
                    oilabnorentity.Reply = oilabnorentity.Reply + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + "油针坏" + "  |  " + "技服" + "\r\n";//沟通情况
                    var yjcarentity = await _context.YjCar.FirstOrDefaultAsync(n => !n.IsDeleted && n.CarNum == oilabnorentity.CarNum);
                    if (yjcarentity != null) { yjcarentity.IsNeedle = false; }
                }
                
            }
            //更新任务维护日期
            entity_Maintaindata.MaintainDate = dto.NexTimeOfAppointment;
            //修改为异常的同时改变维护跟进表的【技服是否完成】状态为异常
            entity_Maintaindata.IsOver = "异常";


            var x = await _context.SaveChangesAsync();

            return Json(x);
        }


        /// <param name="strbase64">64Base码</param>
        /// <param name="path">保存路径</param>
        /// <param name="filename">文件名称</param>
        /// <returns></returns>
        public static string Base64ToImage(string strbase64, string path, string filename)
        {
            string Flag = "";
            var current = System.IO.Directory.GetCurrentDirectory() + "\\wwwroot\\app\\img";
            path = current + "\\" + DateTime.Now.ToString("yyyyMMdd");
            filename = filename + ".png";
            try
            {
                //base64编码的文本 转为 图片
                //图片名称
                //var aaa = "data:image/png;base64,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";
                string dummyData = strbase64.Split(",")[1].Trim().Replace("%", "").Replace(",", "").Replace(" ", "+");
                if (dummyData.Length % 4 > 0)
                {
                    dummyData = dummyData.PadRight(dummyData.Length + 4 - dummyData.Length % 4, '=');
                }
                byte[] arr = Convert.FromBase64String(dummyData);//将指定的字符串（它将二进制数据编码为 Base64 数字）转换为等效的 8 位无符号整数数组。
                using (MemoryStream ms = new MemoryStream(arr))
                {
                    Bitmap bmp = new Bitmap(ms);//加载图像
                    if (!Directory.Exists(path))//判断保存目录是否存在
                    {
                        Directory.CreateDirectory(path);
                    }
                    bmp.Save((path + "\\" + filename), System.Drawing.Imaging.ImageFormat.Png);//将图片以JPEG格式保存在指定目录(可以选择其他图片格式)
                    ms.Close();//关闭流并释放
                    Flag = "\\wwwroot\\app\\img\\" + DateTime.Now.ToString("yyyyMMdd") +"\\"+ filename;
                }
            }
            catch (Exception ex)
            {
                Flag = "error:" + ex.Message;
            }
            return Flag;
        }


        //添加维护单-表单【根据联系人获取联系人电话】
        public async Task<IActionResult> GetTelNumber(string id, string value)
        {
            var queryList_CarAbnormal = _context.CarAbnormal.Where(item => !item.IsDeleted && item.CarNum == id).ToList();
            //电话号码
            var TelNumber = "";
            if (queryList_CarAbnormal.Count == 0)
            {
                //查询维护单是否存在联系电话
                var queryList_Maintaindata = _context.MaintainData.Where(item => !item.IsDeleted && item.CarNum == id).ToList();
                if (queryList_Maintaindata.Count() != 0)
                {
                    TelNumber = queryList_Maintaindata.FirstOrDefault().thisDriverTel;
                }
                else
                {
                    TelNumber = null;
                }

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
                    else
                    {
                        TelNumber = null;
                    }
                }
                if (value == "车队")
                {
                    if (queryList__MotorCadeInfo.Count() > 0)
                    {
                        TelNumber = queryList__MotorCadeInfo.FirstOrDefault().MotorCadeTel;
                    }
                    else
                    {
                        TelNumber = null;
                    }
                }
                if (value == "司机")
                {
                    if (queryList__CarInfo.Count() > 0)
                    {
                        TelNumber = queryList__CarInfo.FirstOrDefault().DriverTel;
                    }
                    else
                    {
                        TelNumber = null;
                    }
                }
            }

            return Json(TelNumber);
        }

        //表单校验车辆维护单是否已经存在
        public async Task<IActionResult> GetCarCheck(string Carnum)
        {
            var Mess = "";
            var MaintainDataList = _context.MaintainData.Where(x => x.CarNum == Carnum).ToList();
            if (MaintainDataList.Count() > 0)
            {
                Mess = "此车辆已经存在维护单！";
            }
            else
            {
                Mess = null;
            }

            return Json(Mess);
        }

        //------------------------数据加载调用的方法-------------------------
        /// <summary>
        /// 查询维护区域信息
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-查询维护区域信息")]
        public async Task<IActionResult> GetWHRegion()
        {
            //查询维护区域
            var Region = _context.DistributionArea.Where(m => !m.IsDeleted).ToList();
            List<string> list = new List<string>();
            foreach (var item in Region)
            {
                list.Add(item.AreaName);
            }
            return Json(list);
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
            var q = "客户异常情况";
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
            var q = "内部异常情况";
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


        #region---------------------我的任务首页-【异常汇总】---------------------
        /// <summary>
        /// 获得异常维护单数量 
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得异常维护单数量")]
        public async Task<IActionResult> AbnormalSum(string Time_, string UserID)
        {
            //当前用户
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);

           

            //变量
            var AbnormalCount = 0;

            //var SelectData = _context.MaintainData.Where(m => !m.IsDeleted && m.IsOver == "异常" && m.MaintainDate == Convert.ToDateTime(Time_)).ToList();
            var SelectData = _context.MaintainData.Where(m => !m.IsDeleted && m.IsOver == "异常").ToList();

            //判断当前用户是否是管理员
            if (UserData.FirstOrDefault().LoginName == "admin")
            {
                AbnormalCount = SelectData.Count();
            }
            else
            {
                SelectData = SelectData.Where(m => (m.DutyMan == UserData.FirstOrDefault().RealName || m.WorkMan == UserData.FirstOrDefault().RealName || m.WorkMan1 == UserData.FirstOrDefault().RealName)).ToList();
                AbnormalCount = SelectData.Count();
            }

            return Json(AbnormalCount);
        }

        /// <summary>
        /// 异常汇总列表-根据客户异常维护单分组列表
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得客户分组异常维护单列表")]
        public async Task<IActionResult> GetAbnormal_GroupByXJuser(string Sameday, string UserID)
        {
            //将时间戳转换为日期
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(Sameday + "0000000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime Time_ = dtStart.Add(toNow);

            List<string> CostName = new List<string>();

            //当前用户
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);

            //管理员能看到所有维护单,其他用户只能看到与自身关联的单子，组长也是一样，只能看到与自身关联的单子
            if (UserData.FirstOrDefault().LoginName == "admin")
            {
                var MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsOver == "异常").ToList().GroupBy(x => x.CostomerName);
                foreach (var item in MaintainDataGroupBy)
                {
                    var MaintainDataCount = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == item.FirstOrDefault().CostomerName && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsOver == "异常").Count();
                    CostName.Add(item.FirstOrDefault().CostomerName + "(" + MaintainDataCount + ")");
                }
            }
            else
            {
                //变量数组
                List<IGrouping<string, MaintainDataEntity>> MaintainDataGroupBy;

                //与当前登录用户关联且技服“未完成”的单子
                MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && y.MaintainDate == Convert.ToDateTime(Time_) && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && y.IsOver == "异常").ToList().GroupBy(x => x.CostomerName).ToList();

                foreach (var item in MaintainDataGroupBy)
                {
                    //拼接的数量
                    var MaintainDataCount = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == item.FirstOrDefault().CostomerName && y.MaintainDate == Convert.ToDateTime(Time_) && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && y.IsOver == "异常").Count();
                    CostName.Add(item.FirstOrDefault().CostomerName + "(" + MaintainDataCount + ")");
                }
            }

            return Json(CostName);
        }

        /// <summary>
        /// 异常维护单列表-根据客户名称查询异常维护单的车辆
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据客户名称查询异常维护单的车辆")]
        public async Task<IActionResult> GetAbnormal_Car(string CostomerName, string Sameday, string UserID)
        {
            //当前登录用户
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);
            var Name = UserData.FirstOrDefault().RealName;

            var Time = DateTime.Now;
            var Time_ = Time.ToString("yyyy-MM-dd");
            if (Sameday == "次日任务")
            {
                Time_ = Time.AddDays(1).ToShortDateString();
            }

            //去掉括号及括号内的内容，获得客户名称
            var CostomerName_ = CostomerName.Replace("（", "(").Replace("）", ")");
            CostomerName_ = Regex.Replace(CostomerName_.Replace("（", "(").Replace("）", ")"), @"\([^\(]*\)", "");

            //根据客户名称得到数据
            var XJUserData = _context.XJUser.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_);
            //客户下的车队
            var MotorCadeInfoData = _context.MotorCadeInfo.Where(y => !y.IsDeleted && y.XJUserId == XJUserData.FirstOrDefault().Id).ToList();

            //维护车辆列表数据
            List<MaintainDataDto> _List = new List<MaintainDataDto>();

            //超级管理员可以看全部，其他用户只看到跟自己有关的
            if (UserData.FirstOrDefault().LoginName == "admin")
            {
                var MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsMaintain == "已安排" && y.IsOver == "异常").ToList();

                //判断此车队下车辆是否属于巡检车队（添加巡检中存在的车，或者直接添加车）
                if (MotorCadeInfoData.Count() > 0)
                {
                    //循环添加维护跟进的车辆
                    foreach (var item in MaintainData)
                    {
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            Id = item.Id,
                            CarNum = item.CarNum,
                            thisDriverTel = item.thisDriverTel,
                            AbnormalType = item.AbnormalType
                        };
                        _List.Add(ab);
                    }
                }
                else
                {//直接添加的车
                    foreach (var item in MaintainData)
                    {
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            Id = item.Id,
                            CarNum = item.CarNum,
                            thisDriverTel = item.thisDriverTel,
                            AbnormalType = item.AbnormalType
                        };
                        _List.Add(ab);
                    }
                }
            }
            else
            {
                //根据客户名称，维护级别，维护日期  查出维护表数据........查出的是跟当前登录用户有关的维护单
                var MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsMaintain == "已安排" && (y.DutyMan == Name || y.WorkMan == Name || y.WorkMan1 == Name) && y.IsOver == "异常").ToList();

                //判断此车队下车辆是否属于巡检车队（添加巡检中存在的车，或者直接添加车）
                if (MotorCadeInfoData.Count() > 0)
                {
                    //循环添加维护跟进的车辆
                    foreach (var item in MaintainData)
                    {
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            Id = item.Id,
                            CarNum = item.CarNum,
                            thisDriverTel = item.thisDriverTel,
                            AbnormalType = item.AbnormalType
                        };
                        _List.Add(ab);
                    }
                }
                else
                {//直接添加的车
                    foreach (var item in MaintainData)
                    {
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            Id = item.Id,
                            CarNum = item.CarNum,
                            thisDriverTel = item.thisDriverTel,
                            AbnormalType = item.AbnormalType
                        };
                        _List.Add(ab);
                    }
                }
            }


            //排序【维护跟进列表中存在的】【新增的维护单的】都显示在列表最上面
            _List = _List.OrderByDescending(p => p.MaintainDate != null).ToList();

            return Json(_List);
        }
        #endregion

        #region---------------------我的任务首页-【完成情况】---------------------
        /// <summary>
        /// 获得异常维护单数量 
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得异常维护单数量")]
        public async Task<IActionResult> CompletedMaintainSum(string Time_, string UserID)
        {
            //当前用户
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);

            //var Time = DateTime.Now;
            //var Time_ = Time.ToString("yyyy-MM-dd");
            //if (Sameday == "次日任务")
            //{
            //    Time_ = Time.AddDays(1).ToShortDateString(); ;
            //}

            //变量
            var AbnormalCount = 0;

            var SelectData = _context.MaintainData.Where(m => !m.IsDeleted && m.IsOver == "已完成" && m.MaintainDate == Convert.ToDateTime(Time_)).ToList();

            //判断当前用户是否是管理员
            if (UserData.FirstOrDefault().LoginName == "admin")
            {
                AbnormalCount = SelectData.Count();
            }
            else
            {
                SelectData = SelectData.Where(m => (m.DutyMan == UserData.FirstOrDefault().RealName || m.WorkMan == UserData.FirstOrDefault().RealName || m.WorkMan1 == UserData.FirstOrDefault().RealName)).ToList();
                AbnormalCount = SelectData.Count();
            }

            return Json(AbnormalCount);
        }

        /// <summary>
        /// 完成情况列表-根据客户【已完成】维护单分组列表
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获得客户已完成维护单分组列表")]
        public async Task<IActionResult> GetCompletedMaintain_GroupByXJuser(string Sameday, string UserID)
        {
            //将时间戳转换为日期
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(Sameday + "0000000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime Time_ = dtStart.Add(toNow);

            List<string> CostName = new List<string>();

            //当前用户
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);

            //管理员能看到所有维护单,其他用户只能看到与自身关联的单子，组长也是一样，只能看到与自身关联的单子
            if (UserData.FirstOrDefault().LoginName == "admin")
            {
                var MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsOver == "已完成").ToList().GroupBy(x => x.CostomerName);
                foreach (var item in MaintainDataGroupBy)
                {
                    var MaintainDataCount = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == item.FirstOrDefault().CostomerName && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsOver == "已完成").Count();
                    CostName.Add(item.FirstOrDefault().CostomerName + "(" + MaintainDataCount + ")");
                }
            }
            else
            {
                //变量数组
                List<IGrouping<string, MaintainDataEntity>> MaintainDataGroupBy;

                //与当前登录用户关联且技服“未完成”的单子
                MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && y.MaintainDate == Convert.ToDateTime(Time_) && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && y.IsOver == "已完成").ToList().GroupBy(x => x.CostomerName).ToList();

                foreach (var item in MaintainDataGroupBy)
                {
                    //拼接的数量
                    var MaintainDataCount = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == item.FirstOrDefault().CostomerName && y.MaintainDate == Convert.ToDateTime(Time_) && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && y.IsOver == "已完成").Count();
                    CostName.Add(item.FirstOrDefault().CostomerName + "(" + MaintainDataCount + ")");
                }
            }

            return Json(CostName);
        }

        /// <summary>
        /// 已完成维护单列表-根据客户名称查询异常维护单的车辆
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据客户名称查询已完成维护单的车辆")]
        public async Task<IActionResult> GetMaintainCompletion_Car(string CostomerName, string Sameday, string UserID)
        {
            //当前登录用户
            var UserData = _context.Users.Where(y => !y.IsDeleted && y.Id == UserID);
            var Name = UserData.FirstOrDefault().RealName;

            //将时间戳转换为日期
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(Sameday + "0000000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime Time_ = dtStart.Add(toNow);

            //去掉括号及括号内的内容，获得客户名称
            var CostomerName_ = CostomerName.Replace("（", "(").Replace("）", ")");
            CostomerName_ = Regex.Replace(CostomerName_.Replace("（", "(").Replace("）", ")"), @"\([^\(]*\)", "");

            //根据客户名称得到数据
            var XJUserData = _context.XJUser.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_);
            //客户下的车队
            var MotorCadeInfoData = _context.MotorCadeInfo.Where(y => !y.IsDeleted && y.XJUserId == XJUserData.FirstOrDefault().Id).ToList();

            //维护车辆列表数据
            List<MaintainDataDto> _List = new List<MaintainDataDto>();

            //超级管理员可以看全部，其他用户只看到跟自己有关的
            if (UserData.FirstOrDefault().LoginName == "admin")
            {
                var MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsMaintain == "已安排" && y.IsOver == "已完成").ToList();

                //判断此车队下车辆是否属于巡检车队（添加巡检中存在的车，或者直接添加车）
                if (MotorCadeInfoData.Count() > 0)
                {
                    //循环添加维护跟进的车辆
                    foreach (var item in MaintainData)
                    {
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            Id = item.Id,
                            CarNum = item.CarNum,
                            thisDriverTel = item.thisDriverTel,
                            AbnormalType = item.AbnormalType
                        };
                        _List.Add(ab);
                    }
                }
                else
                {//直接添加的车
                    foreach (var item in MaintainData)
                    {
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            Id = item.Id,
                            CarNum = item.CarNum,
                            thisDriverTel = item.thisDriverTel,
                            AbnormalType = item.AbnormalType
                        };
                        _List.Add(ab);
                    }
                }
            }
            else
            {
                //根据客户名称，维护级别，维护日期  查出维护表数据........查出的是跟当前登录用户有关的维护单
                var MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsMaintain == "已安排" && (y.DutyMan == Name || y.WorkMan == Name || y.WorkMan1 == Name) && y.IsOver == "已完成").ToList();

                //判断此车队下车辆是否属于巡检车队（添加巡检中存在的车，或者直接添加车）
                if (MotorCadeInfoData.Count() > 0)
                {
                    //循环添加维护跟进的车辆
                    foreach (var item in MaintainData)
                    {
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            Id = item.Id,
                            CarNum = item.CarNum,
                            thisDriverTel = item.thisDriverTel,
                            AbnormalType = item.AbnormalType
                        };
                        _List.Add(ab);
                    }
                }
                else
                {//直接添加的车
                    foreach (var item in MaintainData)
                    {
                        MaintainDataDto ab = new MaintainDataDto()
                        {
                            Id = item.Id,
                            CarNum = item.CarNum,
                            thisDriverTel = item.thisDriverTel,
                            AbnormalType = item.AbnormalType
                        };
                        _List.Add(ab);
                    }
                }
            }


            //排序【维护跟进列表中存在的】【新增的维护单的】都显示在列表最上面
            _List = _List.OrderByDescending(p => p.MaintainDate != null).ToList();

            return Json(_List);
        }
        #endregion

        #endregion

        #region---F7移动端：【任务分配】模块---
        //_____________后台模块分割线_______________________________________________________________________________________________________________________________________________________________________________________________________
        /// <summary>
        /// 任务分配
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-任务分配首页数据")]
        public async Task<IActionResult> GetTaskAllocation(string jfArea, string realName, string postName)
        {
            //当天
            var Time = DateTime.Now;
            var Time_ = Time.ToString("yyyy-MM-dd");

            List<TaskAllocationDto> List = new List<TaskAllocationDto>();
            List<MaintainDataDto> jfAreaData = new List<MaintainDataDto>();

            //判断岗位，如果为超级管理员与技服管理员，则显示全部区域
            if (realName == "超级管理员" || postName == "技服管理员")
            {
                var MaintainData = _context.MaintainData.Where(m => !m.IsDeleted && m.Area != null && m.MaintainDate >= Convert.ToDateTime(Time_)).ToList().GroupBy(x => x.Area);
                foreach (var item in MaintainData)
                {
                    MaintainDataDto JFQY = new MaintainDataDto()
                    {
                        Area = item.FirstOrDefault().Area,
                    };
                    jfAreaData.Add(JFQY);
                }
            }
            else if (postName == "技服组长")
            {
                //每一个组长负责一区域，每一块区域下有很多市县
                //根据区域【例如：东线，西线】查询市县
                var GetRegionData = _context.DistributionArea.Where(x => x.JFAreaName == jfArea).ToList();
                foreach (var item in GetRegionData)
                {
                    //根据区域分组
                    var MaintainData = _context.MaintainData.Where(m => !m.IsDeleted && m.Area == item.AreaName && (m.DutyMan == realName || m.WorkMan == realName || m.WorkMan1 == realName) && m.MaintainDate >= Convert.ToDateTime(Time_)).ToList().GroupBy(x => x.Area);
                    foreach (var item_ in MaintainData)
                    {
                        MaintainDataDto JFQY = new MaintainDataDto()
                        {
                            Area = item_.FirstOrDefault().Area,
                        };
                        jfAreaData.Add(JFQY);
                    }
                }
            }

            //市县车数量
            foreach (var item in jfAreaData)
            {
                //判断岗位，如果为超级管理员与技服管理员，则显示所有任务
                List<MaintainDataEntity> count = new List<MaintainDataEntity>();
                //判断岗位，如果为超级管理员与技服管理员，则显示全部区域
                if (realName == "超级管理员" || postName == "技服管理员")
                {
                    count = _context.MaintainData.Where(x => !x.IsDeleted && x.IsMaintain == "已安排" && x.Area == item.Area && x.MaintainDate >= Convert.ToDateTime(Time_)).ToList();
                }
                else if (postName == "技服组长")
                {
                    //每一个组长负责一区域，每一块区域下有很多市县

                    count = _context.MaintainData.Where(x => !x.IsDeleted && x.IsMaintain == "已安排" && x.Area == item.Area && (x.DutyMan == realName || x.WorkMan == realName || x.WorkMan1 == realName) && x.MaintainDate >= Convert.ToDateTime(Time_)).ToList();
                }

                TaskAllocationDto List_ = new TaskAllocationDto()
                {
                    key = item.Area,
                    count = count.Count().ToString()
                };
                List.Add(List_);
            }

            return Json(List);
        }

        /// <summary>
        /// 区域下的客户任务数
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-区域下的客户任务数")]
        public async Task<IActionResult> GetTaskAllocationList(string jfArea, string realName, string postName)
        {
            //当天
            var Time = DateTime.Now;
            var Time_ = Time.ToString("yyyy-MM-dd");

            List<TaskAllocationDto> List = new List<TaskAllocationDto>();
            List<MaintainDataDto> jfAreaData = new List<MaintainDataDto>();

            //判断岗位，如果为超级管理员与技服管理员，则显示全部区域
            if (realName == "超级管理员" || postName == "技服管理员")
            {
                //区域下客户分组
                var jfAreaDataGroup = _context.MaintainData.Where(m => !m.IsDeleted && m.Area == jfArea).ToList().GroupBy(x => x.CostomerName);
                foreach (var item in jfAreaDataGroup)
                {
                    MaintainDataDto CostGroup = new MaintainDataDto()
                    {
                        CostomerName = item.FirstOrDefault().CostomerName,
                        Area = item.FirstOrDefault().Area,
                        MaintainDate = item.FirstOrDefault().MaintainDate,
                    };
                    jfAreaData.Add(CostGroup);
                }

            }
            else if (postName == "技服组长")
            {
                //区域下客户分组
                var jfAreaDataGroup = _context.MaintainData.Where(m => !m.IsDeleted && m.Area == jfArea && (m.DutyMan == realName || m.WorkMan == realName || m.WorkMan1 == realName)).ToList().GroupBy(x => x.CostomerName);
                foreach (var item in jfAreaDataGroup)
                {
                    MaintainDataDto CostGroup = new MaintainDataDto()
                    {
                        CostomerName = item.FirstOrDefault().CostomerName,
                        Area = item.FirstOrDefault().Area,
                        MaintainDate = item.FirstOrDefault().MaintainDate,
                    };
                    jfAreaData.Add(CostGroup);
                }
            }

            //客户下车辆
            foreach (var item in jfAreaData)
            {
                //判断是否是admin或者技服管理员
                IQueryable<MaintainDataEntity> count;
                if (realName == "超级管理员" || postName == "技服管理员")
                {
                    //只显示维护日期为今天及以后的单
                    count = _context.MaintainData.Where(x => !x.IsDeleted && x.Area == item.Area && x.CostomerName == item.CostomerName && x.MaintainDate >= Convert.ToDateTime(Time_));
                }
                else
                {
                    //只显示维护日期为今天及以后的单
                    count = _context.MaintainData.Where(x => !x.IsDeleted && x.Area == item.Area && x.CostomerName == item.CostomerName && (x.DutyMan == realName || x.WorkMan == realName || x.WorkMan1 == realName) && x.MaintainDate >= Convert.ToDateTime(Time_));
                }

                //判断为空就不添加到集合
                if (count.Count() != 0)
                {
                    //组装要显示的数据
                    TaskAllocationDto List_ = new TaskAllocationDto()
                    {
                        key = item.CostomerName,
                        count = count.Count().ToString(),
                        MaintainDataString = Convert.ToDateTime(count.FirstOrDefault().MaintainDate).ToString("yyyy-MM-dd"),
                        List = count.ToList()
                    };
                    List.Add(List_);
                }
            }



            return Json(List);
        }

        /// <summary>
        /// 客户下的车辆
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-客户下的车辆")]
        public async Task<IActionResult> GetTaskAllocationListCar(string jfArea, string realName, string postName, string costomerName)
        {
            //去掉括号及括号内的内容,得到客户名称
            var CostomerName_ = costomerName.Replace("（", "(").Replace("）", ")");
            CostomerName_ = Regex.Replace(CostomerName_.Replace("（", "(").Replace("）", ")"), @"\([^\(]*\)", "");

            List<TaskAllocationDto> List = new List<TaskAllocationDto>();

            List<IGrouping<string, MaintainDataEntity>> jfAreaData = new List<IGrouping<string, MaintainDataEntity>>();
            //判断岗位，如果为超级管理员与技服管理员，则显示全部区域
            if (realName == "超级管理员" || postName == "技服管理员")
            {
                jfAreaData = _context.MaintainData.Where(m => !m.IsDeleted && m.Area == jfArea && m.CostomerName == CostomerName_).ToList().GroupBy(x => x.CostomerName).ToList();
            }
            else if (postName == "技服组长")
            {
                //客户分组
                jfAreaData = _context.MaintainData.Where(m => !m.IsDeleted && m.Area == jfArea && m.CostomerName == CostomerName_ && m.DutyMan == realName || m.WorkMan == realName || m.WorkMan1 == realName).ToList().GroupBy(x => x.CostomerName).ToList();
            }

            foreach (var item in jfAreaData)
            {
                var count = _context.MaintainData.Where(x => !x.IsDeleted && x.Area == jfArea && x.CostomerName == item.Key);


                TaskAllocationDto List_ = new TaskAllocationDto()
                {
                    id = count.FirstOrDefault().Id,
                    key = count.FirstOrDefault().CarNum,
                };
                List.Add(List_);
            }

            return Json(List);
        }


        /// <summary>
        /// 编辑维护分配任务
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-将任务分配给技服人员")]
        public async Task<IActionResult> TaskAllocationListEdit(MaintainDataUpdateDto dto)
        {
            var MaintainDataEntity = await _context.MaintainData.FirstOrDefaultAsync(m => !m.IsDeleted);

            //次日
            var Time = DateTime.Now;
            var Time_ = Time.ToString("yyyy-MM-dd");
            Time_ = Time.AddDays(1).ToShortDateString();

            //判断车辆数
            //当为多辆车时
            if (dto.CarNum.IndexOf(',') != -1)
            {
                string[] strArr_Car = dto.CarNum.Split(",");
                for (int i = 0; i < strArr_Car.Count(); i++)
                {

                    MaintainDataEntity = await _context.MaintainData.FirstOrDefaultAsync(m => !m.IsDeleted && m.CarNum == strArr_Car[i]);
                    MaintainDataEntity.thisDriverTel = dto.thisDriverTel;
                    //MaintainDataEntity.DutyMan = dto.DutyMan;//负责人
                    //MaintainDataEntity.MaintainDate = Convert.ToDateTime(Time_);//第二天
                }
            }
            else
            {
                //单个车时
                MaintainDataEntity = await _context.MaintainData.FirstOrDefaultAsync(m => !m.IsDeleted && m.CarNum == dto.CarNum);
                MaintainDataEntity.thisDriverTel = dto.thisDriverTel;
                //MaintainDataEntity.DutyMan = dto.DutyMan;
                //MaintainDataEntity.MaintainDate = Convert.ToDateTime(Time_);//第二天
            }


            //当选择多个技服人员时
            if (dto.DutyMan.IndexOf(',') != -1)
            {
                string[] strArr_Car = dto.CarNum.Split(",");
                for (int i = 0; i < strArr_Car.Count(); i++)
                {
                    MaintainDataEntity = await _context.MaintainData.FirstOrDefaultAsync(m => !m.IsDeleted && m.CarNum == strArr_Car[i]);

                    //将技服人员分开分别赋值
                    string[] strArr_DutyMan = dto.DutyMan.Split(",");
                    if (strArr_DutyMan.Count() == 2)
                    {
                        MaintainDataEntity.DutyMan = strArr_DutyMan[0];
                        MaintainDataEntity.WorkMan = strArr_DutyMan[1];
                    }
                    if (strArr_DutyMan.Count() == 3)
                    {
                        MaintainDataEntity.DutyMan = strArr_DutyMan[0];
                        MaintainDataEntity.WorkMan = strArr_DutyMan[1];
                        MaintainDataEntity.WorkMan1 = strArr_DutyMan[2];
                    }
                }
            }
            else
            {
                //单个技服人员时，作为此条维护任务负责人
                string[] strArr_Car = dto.CarNum.Split(",");
                for (int i = 0; i < strArr_Car.Count(); i++)
                {
                    MaintainDataEntity = await _context.MaintainData.FirstOrDefaultAsync(m => !m.IsDeleted && m.CarNum == strArr_Car[i]);
                    MaintainDataEntity.DutyMan = dto.DutyMan;
                }
            }





            var x = await _context.SaveChangesAsync();

            return Json(x);
        }


        /// <summary>
        /// 查询所有技服人员
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-查询所有技服人员")]
        public async Task<IActionResult> GetJFperson()
        {
            //查询技服所有人员
            var JF = _context.Users.Where(x => !x.IsDeleted && (x.PostName == "技服组长" || x.PostName == "技服专员"));
            return Json(JF);
        }

        #endregion

        /// <summary>
        /// 获取当前小组维护任务数  董晓凤20210301添加
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Description("App-获取当前小组维护任务数")]
        public async Task<IActionResult> GetGroupMaintainCount(string querytime, string groupmembers)
        {
            return await _appmaintaindataService.GetGroupMaintainCountAsync(querytime, groupmembers).ConfigureAwait(false);
        }

        /// <summary>
        /// 根据id获取安装实体数据
        /// </summary>
        /// <param name="Id">安装表Id</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取当前业务员维护任务数")]
        public async Task<IActionResult> PostMaintainEntity(string Id)
        {
            MaintainDataEntity maintainEntity = new MaintainDataEntity();
            if (!string.IsNullOrEmpty(Id))
                maintainEntity = await _context.MaintainData.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == Id).ConfigureAwait(false);

            MaintainDataApiEntity maintainApiEntity = new MaintainDataApiEntity
            {
                id = maintainEntity.Id,
                createdatetime = maintainEntity.CreateDateTime,
                creator = maintainEntity.Creator,
                updater = maintainEntity.Updater,
                updatetime = maintainEntity.UpdateTime,
                isdeleted = maintainEntity.IsDeleted,
                //       businessid = item.BusinessId,
                bussiness = maintainEntity.Bussiness,
                costomername = maintainEntity.CostomerName,
                motorcadetel = maintainEntity.MotorCadeTel,
                motorcadename = maintainEntity.MotorCadeName,
                area = maintainEntity.Area,
                costomertype = maintainEntity.CostomerType,
                ismaintain = maintainEntity.IsMaintain,
                isover = maintainEntity.IsOver,
                bosstel = maintainEntity.BossTel,
                processmess = maintainEntity.ProcessMess,
                dutyman = maintainEntity.DutyMan,
                workman = maintainEntity.WorkMan,
                workman1 = maintainEntity.WorkMan1,
                carnum = maintainEntity.CarNum,
                carnumber = maintainEntity.CarNumber,
                drivertel = maintainEntity.DriverTel,
                abnormaltype = maintainEntity.AbnormalType,
                abnormaltime = maintainEntity.AbnormalTime,
                abnormaldate = maintainEntity.AbnormalDate,
                maintainmatter = maintainEntity.MaintainMatter,
                q5maintainmess = maintainEntity.Q5maintainMess,
                remarks = maintainEntity.Remarks,
                carAbnormal_id = maintainEntity.CarAbnormal_ID,
                isnystatement = maintainEntity.ISNYStatement,
                khautograph = maintainEntity.KHAutograph,
                sharemess = maintainEntity.ShareMess,
                thismaintainmess = maintainEntity.ThisMaintainMess,
                maintainlevel = maintainEntity.Maintainlevel,
                takesharemess = maintainEntity.TakeShareMess,
                reason = maintainEntity.Reason,
                technicalproposal = maintainEntity.TechnicalProposal,
                maintaindate = maintainEntity.MaintainDate,
                thiscontact = maintainEntity.ThisContact,
                thisdrivertel = maintainEntity.thisDriverTel,
                costomerlevel = maintainEntity.CostomerLevel,
                communicateexperience = maintainEntity.CommunicateExperience,
                gpsaddress = maintainEntity.GPSAddress,
                partsinfo = maintainEntity.PartsInfo,
                photographurl = maintainEntity.PhotographURL,
                ynartificialdestruction = maintainEntity.YNArtificialDestruction,
                ynreplacementparts = maintainEntity.YNReplacementParts,
                sblx = maintainEntity.SBLX,
                sbtmodel = maintainEntity.SBTmodel,
                sbtype = maintainEntity.SBType,
                simnumber = maintainEntity.SimNumber,
                simother = maintainEntity.SimOther,
                recorder = maintainEntity.Recorder,
                recordertime = maintainEntity.RecorderTime
            };           

            return Json(maintainApiEntity);
        }

        /// <summary>
        /// 根据id获取安装实体数据,用于显示，不做编辑使用
        /// </summary>
        /// <param name="Id">安装表Id</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取当前业务员维护任务数")]
        public async Task<IActionResult> PostMaintainDisplayEntity(string Id)
        {
            MaintainDataEntity maintainEntity = new MaintainDataEntity();
            if (!string.IsNullOrEmpty(Id))
                maintainEntity = await _context.MaintainData.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == Id).ConfigureAwait(false);

            MaintainDataApiEntity maintainApiEntity = new MaintainDataApiEntity
            {
                id = maintainEntity.Id,
                createdatetime = maintainEntity.CreateDateTime,
                creator = maintainEntity.Creator,
                updater = maintainEntity.Updater,
                updatetime = maintainEntity.UpdateTime,
                isdeleted = maintainEntity.IsDeleted,
                //       businessid = item.BusinessId,
                bussiness = maintainEntity.Bussiness,
                costomername = maintainEntity.CostomerName,
                motorcadetel = maintainEntity.MotorCadeTel,
                motorcadename = maintainEntity.MotorCadeName,
                area = maintainEntity.Area,
                costomertype = maintainEntity.CostomerType,
                ismaintain = maintainEntity.IsMaintain,
                isover = maintainEntity.IsOver,
                bosstel = maintainEntity.BossTel,
                processmess = maintainEntity.ProcessMess,
                dutyman = maintainEntity.DutyMan,
                workman = maintainEntity.WorkMan,
                workman1 = maintainEntity.WorkMan1,
                carnum = maintainEntity.CarNum,
                carnumber = maintainEntity.CarNumber,
                drivertel = maintainEntity.DriverTel,
                abnormaltype = maintainEntity.AbnormalType,
                abnormaltime = maintainEntity.AbnormalTime,
                abnormaldate = maintainEntity.AbnormalDate,
                maintainmatter = maintainEntity.MaintainMatter,
                q5maintainmess = maintainEntity.Q5maintainMess,
                remarks = maintainEntity.Remarks,
                carAbnormal_id = maintainEntity.CarAbnormal_ID,
                isnystatement = maintainEntity.ISNYStatement,
                khautograph = maintainEntity.KHAutograph,
                sharemess = maintainEntity.ShareMess,
                thismaintainmess = maintainEntity.ThisMaintainMess,
                maintainlevel = maintainEntity.Maintainlevel,
                takesharemess = maintainEntity.TakeShareMess,
                reason = maintainEntity.Reason,
                technicalproposal = maintainEntity.TechnicalProposal,
                maintaindate = maintainEntity.MaintainDate,
                thiscontact = maintainEntity.ThisContact,
                thisdrivertel = maintainEntity.thisDriverTel,
                costomerlevel = maintainEntity.CostomerLevel,
                communicateexperience = maintainEntity.CommunicateExperience,
                gpsaddress = maintainEntity.GPSAddress,
                partsinfo = maintainEntity.PartsInfo,
                photographurl = maintainEntity.PhotographURL,
                ynartificialdestruction = maintainEntity.YNArtificialDestruction,
                ynreplacementparts = maintainEntity.YNReplacementParts,
                sblx = maintainEntity.SBLX,
                sbtmodel = maintainEntity.SBTmodel,
                sbtype = maintainEntity.SBType,
                simnumber = maintainEntity.SimNumber,
                simother = maintainEntity.SimOther,
                recorder = maintainEntity.Recorder,
                recordertime = maintainEntity.RecorderTime
            };

            return Json(maintainApiEntity);
        }

        /// <summary>
        /// 根据id判断安装实体数据
        /// </summary>
        /// <param name="Id">安装表Id</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Description("App-获取当前业务员维护任务数")]
        public async Task<IActionResult> IsExist(string Id)
        {
            int count = 0;
            if (!string.IsNullOrEmpty(Id))
                count = await _context.MaintainData.Where(x => !x.IsDeleted && x.Id == Id).CountAsync().ConfigureAwait(false);

            return Json(count > 0 ? true : false);
        }

        /// <summary>
        /// 维护添加操作
        /// </summary>
        /// <param name="dto">维护数据</param>
        /// <param name="creator">创建者</param>
        /// <param name="partsData">常规配件存放表</param>
        /// <param name="cksiminfoData">仓库sim卡表</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        [Description("APP-维护添加操作")]
        public async Task<IActionResult> AddMaintainEntity(MaintainDataApiEntity dto, string creator)
        {           
            string id = string.Empty;
            var businessid = "";
            using (var transaction = _context.Database.BeginTransaction())
            {
                MaintainDataEntity maintainEntity = new MaintainDataEntity();
                var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.RealName == dto.bussiness).ConfigureAwait(false);
                if (null != user)
                    businessid = user.Id;
                if (!string.IsNullOrEmpty(dto.id) && dto.id != "0")
                    maintainEntity = await EditMaintainEntity(dto, creator, businessid);
                else
                    maintainEntity = await AddMaintainEntity(dto, creator, businessid);
                id = maintainEntity.Id;
                
                id = await _context.SaveChangesAsync() > 0 ? id : string.Empty;

                transaction.Commit();
            }
            return Json(id);
        }

        private async Task<MaintainDataEntity> AddMaintainEntity(MaintainDataApiEntity dto, string creator, string businessid)
        {
            MaintainDataAddDto maintainAddDto = new MaintainDataAddDto
            {
                Creator = creator,                
                Bussiness = dto.bussiness,
                CostomerName = dto.costomername,
                MotorCadeTel = dto.motorcadetel,
                MotorCadeName = dto.motorcadename,
                Area = dto.area,                
                CostomerType = dto.costomertype,
                BossTel = dto.bosstel,   
                ThisContact = dto.thiscontact,
                thisDriverTel = dto.thisdrivertel,
                CarNum = dto.carnum,
                CarNumber = dto.carnumber,
                DriverTel = dto.drivertel,
                AbnormalType = dto.abnormaltype,
                AbnormalTime = dto.abnormaltime,
                troubleMess = dto.troubleMess,
                Remarks = dto.remarks,
                CostomerLevel = dto.costomerlevel,
                Recorder = dto.recorder,
                RecorderTime = dto.recordertime                
            };

            var maintainEntity = _mapper.Map<MaintainDataAddDto, MaintainDataEntity>(maintainAddDto);
            maintainEntity.Init();
            maintainEntity.CreateDateTime = DateTime.Now;

            _context.MaintainData.Add(maintainEntity);
            return maintainEntity;
        }

        private async Task<MaintainDataEntity> EditMaintainEntity(MaintainDataApiEntity dto, string creator, string businessid)
        {
            var entity = _context.MaintainData.FirstOrDefault(u => u.Id == dto.id);
            entity.Updater = creator;
            entity.UpdateTime = DateTime.Now;            
            entity.Bussiness = dto.bussiness;
            entity.CostomerName = dto.costomername;
            entity.MotorCadeName = dto.motorcadename;
            entity.MotorCadeTel = dto.motorcadetel;
            entity.Area = dto.area;


            entity.CostomerType = dto.costomertype;
            entity.BossTel = dto.bosstel;
            entity.ThisContact = dto.thiscontact;
            entity.thisDriverTel = dto.thisdrivertel;
            entity.CarNum = dto.carnum;
            entity.CarNumber = dto.carnumber;
            entity.DriverTel = dto.drivertel;
            entity.AbnormalType = dto.abnormaltype;
            entity.AbnormalTime = dto.abnormaltime;
            entity.troubleMess = dto.troubleMess;
            entity.Remarks = dto.remarks;
            entity.CostomerLevel = dto.costomerlevel;
            entity.Recorder = dto.recorder;
            entity.RecorderTime = dto.recordertime;

            _context.MaintainData.Update(entity);
            return entity;
        }

        /// <summary>
        /// 获取当前小组未完成维护任务列表 董晓凤20210301添加
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取当前小组未完成维护任务列表")]
        public async Task<IActionResult> PostMaintainTaskList(string querytime, string groupmembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            return await _appmaintaindataService.PostMaintainTaskListAsync(querytime, groupmembers, pageIndex, pageSize, key).ConfigureAwait(false);
        }

        /// <summary>
        /// 维护单处理-批量修改维护单
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-F7移动端-批量修改维护单")]
        public async Task<IActionResult> BatchUpdataMaintaindataList(string selectedIds, string userId, string technicalProposal, 
            string ynArtificialDestruction, string photographURL, string ynReplacementParts, string partsInfo, 
            string sbType, string sbtmodel, string sblx, string simNumber, string simOther, 
            string maintainMatter, string processMess, 
            string shareMess, string communicateExperience)
        {
            if (string.IsNullOrEmpty(selectedIds))
            {
                return Json(0);
            }

            var idList = selectedIds.Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (idList.Length == 0)
            {
                return Json(0);
            }

            //当前登录人ID
            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (entity_User == null)
            {
                return Json(0);
            }

            int successCount = 0;

            var Entity_MaintainDataList = await _context.MaintainData.Where(m => idList.Contains(m.Id)).ToListAsync();

            // 批量更新每个维护单
            foreach (var Entity_MaintainData in Entity_MaintainDataList)
            {
                // 更新共同字段
                if (!string.IsNullOrEmpty(technicalProposal))
                    Entity_MaintainData.TechnicalProposal = technicalProposal;
                
                Entity_MaintainData.YNArtificialDestruction = ynArtificialDestruction;
                
                if (!string.IsNullOrEmpty(photographURL))
                    Entity_MaintainData.PhotographURL = photographURL;
                
                Entity_MaintainData.MaintainMatter = maintainMatter;
                
                //录单人
                Entity_MaintainData.Recorder = entity_User.RealName;
                //录单时间
                Entity_MaintainData.RecorderTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                Entity_MaintainData.YNReplacementParts = ynReplacementParts == null ? null : ynReplacementParts;
                if (ynReplacementParts == "是")
                {
                    Entity_MaintainData.PartsInfo = partsInfo;
                    Entity_MaintainData.SBType = sbType;
                    Entity_MaintainData.SBTmodel = sbtmodel;
                    Entity_MaintainData.SBLX = sblx;
                    Entity_MaintainData.SimNumber = simNumber;
                    Entity_MaintainData.SimOther = simOther;
                }

                Entity_MaintainData.ShareMess = shareMess;
                Entity_MaintainData.CommunicateExperience = communicateExperience;
                Entity_MaintainData.IsOver = "已完成";

                if (!string.IsNullOrEmpty(processMess))
                {
                    Entity_MaintainData.ProcessMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + processMess + "  |  " + entity_User.RealName + "\r\n";
                }

                // 发送短信通知（如果需要）
                if (Entity_MaintainData.TechnicalServiceSmsNoticeTelephone.IsNotBlank())
                {
                    var telephoneList = Entity_MaintainData.TechnicalServiceSmsNoticeTelephone.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();
                    foreach (var item in telephoneList)
                    {
                        var templateParam = JsonConvert.SerializeObject(new { costomername = Entity_MaintainData.CostomerName, carnum = Entity_MaintainData.CarNum, abnormaltype = Entity_MaintainData.AbnormalType, currenttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                        var content = "尊敬的" + Entity_MaintainData.CostomerName + "，您的" + Entity_MaintainData.CarNum + "关于" + Entity_MaintainData.AbnormalType + "的维护，于" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "已检查维修正常，祝您生活愉快，谢谢！";
                        SMSDataAddDto sMSDataAdd = new();
                        sMSDataAdd.Phone = item;
                        sMSDataAdd.Sign = "佳创天狮";
                        sMSDataAdd.TemplateCode = "SMS_491405397";
                        sMSDataAdd.Content = content;
                        sMSDataAdd.TemplateParamJson = templateParam;
                        sMSDataAdd.Creator = entity_User.RealName;

                        await _smsDataService.AutomaticSendSMSAsync(sMSDataAdd);
                    }
                }

                _context.Entry(Entity_MaintainData).State = EntityState.Modified;
                successCount++;
            }

            var entityIdList = Entity_MaintainDataList.Select(x => x.Id).ToList();
            var noticedIdSet = (await _context.DingTalkNotice
                        .Where(x => x.Type == 1
                                    && x.AssociationId != null
                                    && entityIdList.Contains(x.AssociationId))
                        .Select(x => x.AssociationId)
                        .Distinct()
                        .ToListAsync())
                        .ToHashSet();

            var entityListNotInNotice = Entity_MaintainDataList
                                        .Where(e => !noticedIdSet.Contains(e.Id))
                                        .ToList();
            var carNumList = entityListNotInNotice.Select(x => x.CarNum).ToList();

            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && carNumList.Contains( x.CarNum ) && x.UseState == "在网").ToListAsync();
            var belongingBusinessList = queryBasicInformationList
                            .Select(x => x.BelongingBusinessId)
                            .Distinct()
                            .ToList();
            var usersList = await _context.Users.Where(x => belongingBusinessList.Contains(x.Id)).ToListAsync();

            var token = _dingTalkService.GetDingTalkAccessToken();
            string agentId = _dingTalkSetting.AgentId;
            foreach (var users in usersList)
            {
                var basicInformationCarNumList = queryBasicInformationList.Where(x => x.BelongingBusinessId == users.Id).Select(x => x.CarNum).ToList();
                var maintainDataList = Entity_MaintainDataList.Where(x => basicInformationCarNumList.Contains(x.CarNum)).ToList();

                var costomerName = maintainDataList.Select(x => x.CostomerName).FirstOrDefault();
                var carNumStr = string.Join(",", maintainDataList
                            .Select(x => $"{x.CarNum} - {x.AbnormalType}"));

                if (users.DUserId.IsNotBlank())
                {
                    string content =
                                    $"**车辆维护完成提醒！**\n\n" +
                                    $"客户名称：{costomerName}\n\n" +
                                    $"车牌号以及异常类型：{carNumStr}\n\n";

                    await _dingTalkService.SendWorkNoticeAsync(token, agentId, users.RealName, users.Id, users.DUserId, "", 1, content, "车辆维护完成提醒", true);

                    string content1 =
                                    $"**车辆维护完成提醒！**\n\n" +
                                    $"所属业务员：{users.RealName}\n\n" +
                                    $"客户名称：{costomerName}\n\n" +
                                    $"车牌号以及异常类型：{carNumStr}\n\n";

                    await _dingTalkService.SendWorkNoticeAsync(token, agentId, "王慧英", "fe73d26053bf45f79806f70570ab3b83", "manager7590", "", 1, content1, "车辆维护完成提醒", true);
                    await _dingTalkService.SendWorkNoticeAsync(token, agentId, "董翠环", "eed5db992f984ec4bada1f5a850af914", "024165024433613682", "", 1, content1, "车辆维护完成提醒", true);
                }

                string notificationType = "MaintainComplete";
                var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                {
                    await _notificationConfigService.SendNotificationError(config, notificationType);
                }
                else
                {
                    var message = config.MessageTemplate?
                                .Replace("{CarNum}", carNumStr ?? "")
                                .Replace("{CostomerName}", costomerName ?? "")
                                .Replace("{MaintainData}", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));

                    var message1 = $"所属业务员：{users?.RealName ?? ""}\n" +
                                 config.MessageTemplate?
                                .Replace("{CarNum}", carNumStr ?? "")
                                .Replace("{CostomerName}", costomerName ?? "")
                                .Replace("{MaintainData}", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    await _notificationConfigService.SendNotificationToUserAsync(config, message, users.RealName, users.Id);
                    await _notificationConfigService.SendNotificationToUserAsync(config, message1, "董翠环", "eed5db992f984ec4bada1f5a850af914");
                    await _notificationConfigService.SendNotificationToUserAsync(config, message1, "王慧英", "fe73d26053bf45f79806f70570ab3b83");
                }
            }

            var result = await _context.SaveChangesAsync();
            return Json(successCount);
        }

        /// <summary>
        /// 获取当前小组超半月未完成维护的任务列表  董晓凤20210301添加
        /// </summary>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取当前小组超半月未完成维护的任务列表")]
        public async Task<IActionResult> PostOverMaintainTaskList(string groupmembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            return await _appmaintaindataService.PostOverMaintainTaskListAsync(groupmembers, pageIndex, pageSize, key).ConfigureAwait(false);
        }
    }
}
