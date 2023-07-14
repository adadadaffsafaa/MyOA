using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Interfaces.Api.Harmonize;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Filters.Api;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.Harmonize
{
    public class HarmonizeService : IHarmonizeService
    {
        private readonly MySQLContext _context;

        public HarmonizeService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取当天维护单未派单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetTheDayMaintenanceNoDispatchCountAsync()
        {
            var theDay = DateTime.Now.Date;

            var queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && x.CreateDateTime >= theDay && x.IsMaintain == "未安排").ToListAsync();

            return queryMaintainDataList.Count;
        }

        /// <summary>
        /// 获取历史维护单未派单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetHistoryMaintenanceNoDispatchCountAsync()
        {
            var theDay = DateTime.Now.Date;

            var queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && x.CreateDateTime < theDay && x.IsMaintain == "未安排").ToListAsync();

            return queryMaintainDataList.Count;
        }

        /// <summary>
        /// 获取当天维护单已完成派单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetTheDayMaintenanceFinishDispatchCountAsync()
        {
            var theDay = DateTime.Now.Date;

            var queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && x.DetailsDate >= theDay && x.IsMaintain == "已安排").ToListAsync();

            return queryMaintainDataList.Count;
        }

        /// <summary>
        /// 获取历史维护单已完成派单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetHistoryMaintenanceFinishDispatchCountAsync()
        {
            var theDay = DateTime.Now.Date;

            //DetailsDate要判断为空是因为在2023-07-15号之前没有派单时间的字段，所以以前的时间都为空
            var queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && (x.DetailsDate == null || x.DetailsDate < theDay) && x.IsMaintain == "已安排" && x.IsOver != "异常").ToListAsync();

            return queryMaintainDataList.Count;
        }

        /// <summary>
        /// 获取维护单异常的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetMaintenanceAbnormalCountAsync()
        {
            var queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && x.IsOver == "异常").ToListAsync();

            return queryMaintainDataList.Count;
        }

        /// <summary>
        /// 获取维护单的集合
        /// </summary>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="TimeScope">时间状态</param>
        /// <param name="dispatchScope">派单状态</param>
        /// <param name="page">当前页数</param>
        /// <param name="rows">每页显示数量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppInstallManageDto>> GetMaintenanceListAsync(string searchValue, string TimeScope, string dispatchScope, int page, int rows)
        {
            var date = DateTime.Now.Date;

            var query = _context.MaintainData.Where(x => !x.IsDeleted);
            if (dispatchScope == "未安排") //未安排的按照下单时间查找
            {
                if (TimeScope == "当天")
                {
                    query = query.Where(x => x.CreateDateTime >= date && x.IsMaintain == dispatchScope);
                }
                else
                {
                    query = query.Where(x => x.CreateDateTime < date && x.IsMaintain == dispatchScope);
                }
            }
            else if(dispatchScope == "已安排")//已安排的按照派单时间查找,并且去除异常的单数据
            {
                if (TimeScope == "当天")
                {
                    query = query.Where(x => x.DetailsDate >= date && x.IsMaintain == dispatchScope);
                }
                else
                {
                    //DetailsDate要判断为空是因为在2023-07-18号之前没有派单时间的字段，所以以前的时间都为空
                    query = query.Where(x =>( x.DetailsDate == null || x.DetailsDate < date ) && x.IsMaintain == dispatchScope && x.IsOver != "异常");
                }
            }
            else if(dispatchScope == "异常")
            {
                query = query.Where(x =>x.IsOver == "异常");
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Creator.Contains(searchValue) || x.CostomerName.Contains(searchValue) || x.CarNum.Contains(searchValue));
            }

            query = query.OrderByDescending(x => x.CreateDateTime);

            var skip = Math.Max((page - 1) * rows, 0);

            var queryList = await query.Select(item => new AppInstallManageDto
            {
                Id = item.Id,
                CostomerUnit = item.CostomerName,
                CarNum = item.CarNum,
                Area = item.Area,
                CreateDateTimeString = item.CreateDateTime.ToString("yyyy-MM-dd"),
                MaintainDateStr = item.MaintainDate == null ? "" : item.MaintainDate.Value.ToString("yyyy-MM-dd"),
                DetailsDateStr = item.DetailsDate == null ? "" : item.DetailsDate.Value.ToString("yyyy-MM-dd"),
                DetailsName = item.DetailsName,
                Creator = item.Creator,
                AbnormalType = item.AbnormalType,
                WorkMan = item.WorkMan,
                WorkMan2 = item.WorkMan1,
                DutyMan = item.DutyMan == null ? "空" : item.DutyMan,
                IsOver = item.IsOver
            }).Skip(skip).Take(rows).ToListAsync();

            if(dispatchScope != "未安排")
            {
                foreach (var item in queryList)
                {
                    //拼接责任人跟技服名称，只拼接非空名称
                    if (!string.IsNullOrEmpty(item.WorkMan))
                    {
                        item.DutyMan += "," + item.WorkMan;
                    }

                    if (!string.IsNullOrEmpty(item.WorkMan2))
                    {
                        item.DutyMan += "," + item.WorkMan2;
                    }
                }
            }

            return new PagedResult<AppInstallManageDto>
            {
                rows = queryList,
                records = query.Count(),
                page = page,
                pagesize = rows,
            };
        }

        /// <summary>
        /// 获取岗位为技服的用户列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<UserDto>> GetWorkManListAsync()
        {
            List<UserDto> userDtoList = new();

            var queryList =await _context.Users.Where(item => !item.IsDeleted && (item.PostName == "技服组长" || item.PostName == "技服专员")).ToListAsync();

            foreach(var item in queryList)
            {
                UserDto userDto = new();
                userDto.Id = item.Id;
                userDto.RealName = item.RealName;

                userDtoList.Add(userDto);
            }

            return userDtoList;
        }


        /// <summary>
        /// 返回维护单详情
        /// </summary>
        /// <param name="id">维护id</param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetMaintenanceFromDetailsAsync(string id)
        {
            AppInstallManageDto appInstallManageDto = new();

            if (!string.IsNullOrEmpty(id))
            {
                var queryMaintainData = await _context.MaintainData.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (queryMaintainData != null)
                {
                    appInstallManageDto.CarNum = queryMaintainData.CarNum;
                    appInstallManageDto.CostomerName = queryMaintainData.CostomerName;
                    appInstallManageDto.CarNumber = queryMaintainData.CarNumber;
                    appInstallManageDto.MotorCadeName = queryMaintainData.MotorCadeName;
                    appInstallManageDto.MotorCadeTel = queryMaintainData.MotorCadeTel;
                    appInstallManageDto.ThisContact = queryMaintainData.ThisContact;
                    appInstallManageDto.ThisContactName = queryMaintainData.ThisContactName;
                    appInstallManageDto.ThisDriverTel = queryMaintainData.thisDriverTel;
                    appInstallManageDto.Bussiness = queryMaintainData.Bussiness;
                    appInstallManageDto.AbnormalType = queryMaintainData.AbnormalType;
                    appInstallManageDto.AbnormalTimeStr = queryMaintainData.AbnormalTime?.ToString("yyyy-MM-dd");
                    appInstallManageDto.AbnormalDate = queryMaintainData.AbnormalDate;
                    appInstallManageDto.IsMaintain = queryMaintainData.IsMaintain;
                    appInstallManageDto.DutyMan = queryMaintainData.DutyMan;
                    appInstallManageDto.WorkMan = queryMaintainData.WorkMan;
                    appInstallManageDto.WorkMan2 = queryMaintainData.WorkMan1;
                    appInstallManageDto.IsOver = queryMaintainData.IsOver;
                    appInstallManageDto.Remarks = queryMaintainData.Remarks;
                    appInstallManageDto.CostomerLevel = queryMaintainData.CostomerLevel;
                    appInstallManageDto.CostomerType = queryMaintainData.CostomerType;
                    appInstallManageDto.Area = queryMaintainData.Area;
                    appInstallManageDto.Maintainlevel = queryMaintainData.Maintainlevel;
                    appInstallManageDto.MaintainDateStr = queryMaintainData.MaintainDate?.ToString("yyyy-MM-dd");
                    appInstallManageDto.SBType = queryMaintainData.SBType;
                    appInstallManageDto.SBLX = queryMaintainData.SBLX;
                    appInstallManageDto.Recorder = queryMaintainData.Recorder;
                    appInstallManageDto.RecorderTimeStr = queryMaintainData.RecorderTime;
                    appInstallManageDto.TroubleMess = queryMaintainData.troubleMess;
                    appInstallManageDto.MaintainMatter = queryMaintainData.MaintainMatter;
                    appInstallManageDto.ThisMaintainMess = queryMaintainData.ThisMaintainMess;
                }
            }

            return appInstallManageDto;
        }

        /// <summary>
        /// 返回异常单详情
        /// </summary>
        /// <param name="id">维护id</param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetMainTainAbnormalDetailsAsync(string id)
        {
            AppInstallManageDto appInstallManageDto = new();

            if (!string.IsNullOrEmpty(id))
            {
                var queryMaintainData =await _context.AbnormalRecord.FirstOrDefaultAsync(u => !u.IsDeleted && u.MaintainDataID == id);
                if (queryMaintainData != null)
                {
                    appInstallManageDto.CarNum = queryMaintainData.CarNum;
                    appInstallManageDto.FaultType = queryMaintainData.FaultType;
                    appInstallManageDto.AbnormalType = queryMaintainData.AbnormalType;
                    appInstallManageDto.AbnormalSituation = queryMaintainData.AbnormalSituation;
                    appInstallManageDto.NexTimeOfAppointmentStr = queryMaintainData.NexTimeOfAppointment?.ToString("yyyy-MM-dd");
                    appInstallManageDto.TechnicalProposal = queryMaintainData.TechnicalProposal;
                }
            }

            return appInstallManageDto;
        }

        /// <summary>
        /// 维护单派单
        /// </summary>
        /// <param name="api"></param>
        /// <returns></returns>
        public async Task<bool> MainTainFormDispatchAsync(ApiInstallFormFilters api)
        {
            var isBool = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var query = await _context.MaintainData.FirstOrDefaultAsync(x => x.Id == api.Id);
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == api.UserId);

                query.ThisContact = api.ThisContact;
                query.ThisContactName = api.ThisContactName;
                query.thisDriverTel = api.ThisDriverTel;
                query.AbnormalType = api.AbnormalType;
                query.troubleMess = api.TroubleMess;
                query.MaintainMatter = api.MaintainMatter;
                query.IsMaintain = "已安排";
                query.Area = api.Area;
                query.MaintainDate = Convert.ToDateTime(api.MaintainDate);
                query.Maintainlevel = api.Maintainlevel;
                query.DutyMan = api.DutyMan;
                query.WorkMan = api.WorkManOne;
                query.WorkMan1 = api.WorkManTwo;
                query.Remarks = api.Remarks;
                query.UpdateTime = DateTime.Now;
                query.DetailsDate = DateTime.Now;
                query.IsOver = "未完成";
                if (user != null)
                {
                    query.Updater = user.RealName;
                    query.DetailsName = user.RealName;
                }
                //本次跟进情况，累加到【维护跟进情况】字段
                if (!string.IsNullOrEmpty(api.ThisMaintainMess) && user != null)
                {
                    query.ThisMaintainMess = api.ThisMaintainMess;
                    query.maintainMess = query.maintainMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + api.ThisMaintainMess + "  |  " + user.RealName + "\r\n";//维护跟进情况
                }

                //更新油检异常数据
                var oilabnormalentity = _context.OilAbnormal.FirstOrDefault(x => !x.IsDeleted && x.Id == query.CarAbnormal_ID);
                if (null != oilabnormalentity)
                {
                    oilabnormalentity.MaintainCarefulMatter = query.MaintainMatter;//维护注意事项
                    oilabnormalentity.Area = query.Area;//维护区域
                    oilabnormalentity.Maintainlevel = query.Maintainlevel;//维护级别
                    oilabnormalentity.PersonLiable = query.DutyMan;//责任人
                    oilabnormalentity.JFOne = query.WorkMan;//技服1
                    oilabnormalentity.JFTwo = query.WorkMan1;//技服2
                    oilabnormalentity.MaintainDate = query.MaintainDate;
                    oilabnormalentity.IsMaintain = "已安排";
                }

                //更新异常车辆数据
                var carAbnormalentity = _context.CarAbnormal.FirstOrDefault(x => !x.IsDeleted && x.Id == query.CarAbnormal_ID);
                if (null != carAbnormalentity)
                {
                    carAbnormalentity.IsFollow = "是";
                    carAbnormalentity.IsMaintain = "已安排";
                    carAbnormalentity.CommunicationSituation = query.ThisMaintainMess;
                    carAbnormalentity.MaintainCarefulMatter = query.MaintainMatter;
                    carAbnormalentity.Area = query.Area;
                    carAbnormalentity.Maintainlevel = query.Maintainlevel;
                    carAbnormalentity.PersonLiable = query.DutyMan;
                    carAbnormalentity.JFOne = query.WorkMan;
                    carAbnormalentity.JFTwo = query.WorkMan1;
                    carAbnormalentity.FollowUp = query.maintainMess;//维护跟进情况
                    carAbnormalentity.Remarks = query.Remarks;

                    //此维护处理进行更新时，同时更新历史巡检数据表
                    var entity_HistoryXJData = _context.HistoryXJData.FirstOrDefault(u => !u.IsDeleted && u.CarAbnormal_ID == query.CarAbnormal_ID);
                    if (null != entity_HistoryXJData)
                    {
                        entity_HistoryXJData.AbnormalDate = query.AbnormalDate;
                        entity_HistoryXJData.AbnormalTime = query.AbnormalTime.ToString();
                        entity_HistoryXJData.troubleMess = query.troubleMess;
                        entity_HistoryXJData.XJAreaName = query.Area;
                        entity_HistoryXJData.XJMan = query.DutyMan;
                    }
                }

                isBool = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }
            return isBool;
        }
    }
}
