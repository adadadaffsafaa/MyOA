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

        public AppMaintainDataController(IAppMaintainDataService appmaintaindataService,IMaintainDataService maintaindataService, IMapper mapper, MySQLContext context, ITypeGroupService _TypeGroupSvc, IUserService userService)
        {
            _maintaindataService = maintaindataService;
            _mapper = mapper;
            _context = context;
            _TypeGroupService = _TypeGroupSvc;
            _userService = userService;
            _appmaintaindataService = appmaintaindataService;
        }

        #region---F7移动端：【我的任务】模块---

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
                if (Maintainlevel == "历史未维护")
                {
                    MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && (y.IsOver == "未完成" || y.IsOver == null)).ToList().GroupBy(x => x.CostomerName);
                }
                else {
                    MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && y.Maintainlevel == Maintainlevel && y.MaintainDate == Convert.ToDateTime(Time_) && (y.IsOver == "未完成" || y.IsOver == null)).ToList().GroupBy(x => x.CostomerName);
                }
                foreach (var item in MaintainDataGroupBy)
                {
                    if (Maintainlevel == "历史未维护")
                    {
                        var MaintainDataCount = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == item.FirstOrDefault().CostomerName && (y.IsOver == "未完成" || y.IsOver == null)).Count();
                        CostName.Add(item.FirstOrDefault().CostomerName + "(" + MaintainDataCount + ")");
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

                if(Maintainlevel == "历史未维护")
                {
                    MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && (y.IsOver == "未完成" || y.IsOver == null)).ToList().GroupBy(x => x.CostomerName).ToList();
                }
                else
                {
                    //与当前登录用户关联且技服“未完成”的单子
                    MaintainDataGroupBy = _context.MaintainData.Where(y => !y.IsDeleted && y.Maintainlevel == Maintainlevel && y.MaintainDate == Convert.ToDateTime(Time_) && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && (y.IsOver == "未完成" || y.IsOver == null)).ToList().GroupBy(x => x.CostomerName).ToList();
                }
                
                foreach (var item in MaintainDataGroupBy)
                {
                    if (Maintainlevel == "历史未维护")
                    {
                        //拼接的数量
                        var MaintainDataCount = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == item.FirstOrDefault().CostomerName && (y.DutyMan == UserData.FirstOrDefault().RealName || y.WorkMan == UserData.FirstOrDefault().RealName || y.WorkMan1 == UserData.FirstOrDefault().RealName) && (y.IsOver == "未完成" || y.IsOver == null)).Count();
                        CostName.Add(item.FirstOrDefault().CostomerName + "(" + MaintainDataCount + ")");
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
            var CostomerName_ = CostomerName.Replace("（", "(").Replace("）", ")");
            CostomerName_ = Regex.Replace(CostomerName_.Replace("（", "(").Replace("）", ")"), @"\([^\(]*\)", "");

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
                List<MaintainDataEntity> MaintainData = null;
                if (Maintainlevel == "历史未维护")
                {
                    MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && y.IsMaintain == "已安排" && (y.IsOver == "未完成" || y.IsOver == null)).ToList();
                }
                else
                {
                    MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && y.Maintainlevel == Maintainlevel && y.MaintainDate == Convert.ToDateTime(Time_) && y.IsMaintain == "已安排" && (y.IsOver == "未完成" || y.IsOver == null)).ToList();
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
                            Remarks = item.Remarks
                        };
                        _List.Add(ab);
                    }


                }

            }
            else
            {
                List<MaintainDataEntity> MaintainData = null;
                if (Maintainlevel == "历史未维护")
                {
                    MaintainData = _context.MaintainData.Where(y => !y.IsDeleted && y.CostomerName == CostomerName_ && (y.DutyMan == Name || y.WorkMan == Name || y.WorkMan1 == Name) && y.IsMaintain == "已安排" && (y.IsOver == "未完成" || y.IsOver == null)).ToList();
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
                            Remarks = item.Remarks
                        };
                        _List.Add(ab);
                    }


                }

            }


            //排序【维护跟进列表中存在的】【新增的维护单的】都显示在列表最上面
            _List = _List.OrderByDescending(p => p.MaintainDate != null).ToList();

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
            var x = await _context.SaveChangesAsync();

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



            //如果异常记录表中已经存在与维护跟进表的关联数据，则在此条数据上更新,不存在则新增
            var entity_AbnormalRecord = await _context.AbnormalRecord.FirstOrDefaultAsync(u => u.MaintainDataID == dto.MaintainDataID);
            if (entity_AbnormalRecord != null)
            {
                //存在则更新
                entity_AbnormalRecord.MaintainDataID = entity_Maintaindata.Id;
                entity_AbnormalRecord.CarNum = dto.CarNum;
                entity_AbnormalRecord.FaultType = dto.FaultType;
                entity_AbnormalRecord.AbnormalType = dto.AbnormalType;
                entity_AbnormalRecord.AbnormalSituation = dto.AbnormalSituation;
                entity_AbnormalRecord.NexTimeOfAppointment = dto.NexTimeOfAppointment;
                entity_AbnormalRecord.TechnicalProposal = dto.TechnicalProposal;
                entity_AbnormalRecord.GPSAddress = dto.GPSAddress;
            }
            else
            {
                //不存在则新增
                var entity = _mapper.Map<AbnormalRecordAddDto, AbnormalRecordEntity>(dto);
                //初始化实体
                entity.Init();
                //在维护单中此车存在的情况下，将与异常记录表关联

                entity.MaintainDataID = entity_Maintaindata.Id;

                _context.AbnormalRecord.Add(entity);

                

            }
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

            var SelectData = _context.MaintainData.Where(m => !m.IsDeleted && m.IsOver == "异常" && m.MaintainDate == Convert.ToDateTime(Time_)).ToList();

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
