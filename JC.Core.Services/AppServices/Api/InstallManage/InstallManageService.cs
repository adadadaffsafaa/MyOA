using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Api.Install;
using JC.Core.Data.Entity.Install;
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Data.Entity.TechnicalServiceCommission;
using JC.Core.Data.Entity.XJData;
using JC.Core.Data.Entity.AbnormalDaily;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.InstallManage;
using JC.Core.Interfaces.Notifications;
using JC.Core.Interfaces.AbnormalDaily;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Api;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.InstallManage
{
    public class InstallManageService : IInstallManageService
    {
        private readonly MySQLContext _context;
        private readonly INotificationConfigService _notificationConfigService;
        private readonly IAbnormalPoolService _abnormalPoolService;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public InstallManageService(MySQLContext context, INotificationConfigService notificationConfigService, IAbnormalPoolService abnormalPoolService)
        {
            _context = context;
            _notificationConfigService = notificationConfigService;
            _abnormalPoolService = abnormalPoolService;
        }

        /// <summary>
        /// 获取未完成的安装任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetNotFinishInstallTaskCount(string[] belongingBusinessIdArray)
        {
            AppInstallManageDto dto = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();
                var queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.Iscomplete != "是").ToListAsync();

                var now = DateTime.Now;

                // 近半月
                var startRecentHalfMonth = now.AddDays(-15).Date;
                var endRecentHalfMonth = now.Date.AddDays(1).AddSeconds(-1); 

                // 超半月到一月
                var startHalfToMonth = now.AddMonths(-1).Date;
                var endHalfToMonth = now.AddDays(-16).Date.AddDays(1).AddSeconds(-1);

                // 超过一月
                var endOverMonth = now.AddMonths(-1).Date.AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);

                dto = new AppInstallManageDto
                {
                    NearHalfMonthNotFinishInstallTaskCount = queryInstallList.Count(x => x.PlannedInstallationTime >= startRecentHalfMonth && x.PlannedInstallationTime <= endRecentHalfMonth),
                    SurpassHalfMonthNotFinishInstallTaskCount = queryInstallList.Count(x => x.PlannedInstallationTime >= startHalfToMonth && x.PlannedInstallationTime <= endHalfToMonth),
                    SurpassOneMonthNotFinishInstallTaskCount = queryInstallList.Count(x => x.PlannedInstallationTime <= endOverMonth),

                };
            }

            return dto;
        }

        /// <summary>
        /// 获取当前小组未完成安装任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="startDate">开始时间</param>
        /// <param name="endDate">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppInstallManageDto>> NotFinishInstallTaskListAsync(string[] belongingBusinessIdArray, string searchValue, DateTime? startDate, DateTime? endDate, int pageIndex = 1, int pageSize = 10)
        {
            List<InstallEntity> queryInstallList = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();
                var queryInstall = _context.Install.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.Iscomplete != "是");
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryInstall = queryInstall.Where(x => x.Bussiness.Contains(searchValue) || x.Costomerunit.Contains(searchValue));
                }

                if (startDate != null)
                {
                    queryInstall = queryInstall.Where(x => x.PlannedInstallationTime >= startDate);
                }

                if(endDate != null)
                {
                    queryInstall = queryInstall.Where(x => x.PlannedInstallationTime <= endDate);
                }

                queryInstallList = await queryInstall.ToListAsync();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appInstallApiEntitySelect = queryInstallList.Select(item => new AppInstallManageDto
            {
                Id = item.Id,
                ContactTel = item.ContactTel,
                Costomerunit = item.Costomerunit,
                Bussiness = item.Bussiness,
                CostomerName = item.CostomerName,
                PlannedInstallationTimeString = item.PlannedInstallationTime?.ToString("yyyy-MM-dd"),
                YNConsult = item.YNConsult,
            }).Skip(skip).Take(pageSize);

            //取出分页数据的主键id数组
            var installIdArray = appInstallApiEntitySelect.Select(x => x.Id).ToArray();

            //查询sim卡表对应新装Id数组的数据
            var queryCKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && installIdArray.Contains(x.InstallID)).ToListAsync();

            foreach (var item in appInstallApiEntitySelect)
            {
                //取出单条新装id对应的sim卡表数据
                var cKSIMInfoList = queryCKSIMInfoList.Where(x => x.InstallID == item.Id).ToList();
                item.Carsdetailext = GetCarsDetailExt(cKSIMInfoList);
            }

            return new PagedResult<AppInstallManageDto>
            {
                rows = appInstallApiEntitySelect.ToList(),
                records = queryInstallList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取当前小组超一个月未完成安装任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<int> GetSurpassOneMonthNotFinishInstallTaskCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            int count;

            var query = await SurpassOneMonthNotFinishInstallTaskListAsync(belongingBusinessIdArray, "", pageIndex, pageSize);

            count = query.records > 0 ? query.records : 0;

            return count;
        }

        /// <summary>
        /// 获取当前小组超一个月未完成安装任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppInstallManageDto>> SurpassOneMonthNotFinishInstallTaskListAsync(string[] belongingBusinessIdArray, string searchValue, int pageIndex = 1, int pageSize = 10)
        {
            List<InstallEntity> queryInstallList = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.Iscomplete != "是" && x.PlannedInstallationTime.Value.AddMonths(1) < DateTime.Now).ToListAsync();
            }
            if (!string.IsNullOrEmpty(searchValue))
            {
                queryInstallList = queryInstallList.Where(x => x.Bussiness.Contains(searchValue) || x.Costomerunit.Contains(searchValue)).ToList();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appInstallApiEntitySelect = queryInstallList.Select(item => new AppInstallManageDto
            {
                Id = item.Id,
                ContactTel = item.ContactTel,
                Costomerunit = item.Costomerunit,
                Bussiness = item.Bussiness,
                CostomerName = item.CostomerName,
                PlannedInstallationTimeString = item.PlannedInstallationTime?.ToString("yyyy-MM-dd"),
                YNConsult = item.YNConsult,
            }).Skip(skip).Take(pageSize);

            //取出分页数据的主键id数组
            var installIdArray = appInstallApiEntitySelect.Select(x => x.Id).ToArray();

            //查询sim卡表对应新装Id数组的数据
            var queryCKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && installIdArray.Contains(x.InstallID)).ToListAsync();

            foreach (var item in appInstallApiEntitySelect)
            {
                //取出单条新装id对应的sim卡表数据
                var cKSIMInfoList = queryCKSIMInfoList.Where(x => x.InstallID == item.Id).ToList();
                item.Carsdetailext = GetCarsDetailExt(cKSIMInfoList);
            }

            return new PagedResult<AppInstallManageDto>
            {
                rows = appInstallApiEntitySelect.ToList(),
                records = queryInstallList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取已完成安装任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<int> GetFinishInstallTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            int count;

            var query = await FinishInstallTaskListAsync(belongingBusinessIdArray, "", startDateStr, endDateStr, pageIndex, pageSize);

            count = query.records > 0 ? query.records : 0;

            return count;
        }

        /// <summary>
        /// 获取当前小组已完成安装任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppInstallManageDto>> FinishInstallTaskListAsync(string[] belongingBusinessIdArray, string searchValue, string startDateStr, string endDateStr, int pageIndex = 1, int pageSize = 10)
        {
            List<InstallEntity> queryInstallList = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.Iscomplete == "是").ToListAsync();
                if (startDateStr != "" && endDateStr != "")
                {
                    var startDate = DateTime.Parse(startDateStr);
                    var endDate = DateTime.Parse(endDateStr);
                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }
                else
                {
                    DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                    DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                    DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }
            }
            if (!string.IsNullOrEmpty(searchValue))
            {
                queryInstallList = queryInstallList.Where(x => x.Bussiness.Contains(searchValue) || x.Costomerunit.Contains(searchValue)).ToList();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appInstallApiEntitySelect = queryInstallList.Select(item => new AppInstallManageDto
            {
                Id = item.Id,
                ContactTel = item.ContactTel,
                Costomerunit = item.Costomerunit,
                Bussiness = item.Bussiness,
                CostomerName = item.CostomerName,
                PlannedInstallationTimeString = item.PlannedInstallationTime?.ToString("yyyy-MM-dd"),
                YNConsult = item.YNConsult,
            }).Skip(skip).Take(pageSize).ToList();

            //取出分页数据的主键id数组
            var installIdArray = appInstallApiEntitySelect.Select(x => x.Id).ToArray();

            //查询sim卡表对应新装Id数组的数据
            var queryCKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && installIdArray.Contains(x.InstallID)).ToListAsync();

            foreach (var item in appInstallApiEntitySelect)
            {
                //取出单条新装id对应的sim卡表数据
                var cKSIMInfoList = queryCKSIMInfoList.Where(x => x.InstallID == item.Id).ToList();
                item.Carsdetailext = GetCarsDetailExt(cKSIMInfoList);
            }

            return new PagedResult<AppInstallManageDto>
            {
                rows = appInstallApiEntitySelect,
                records = queryInstallList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取安装任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员集合</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="installTimeScope">安装任务状态</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppInstallManageDto>> GetInstallList(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, string searchValue, string installTimeScope, int pageIndex, int pageSize)
        {
            PagedResult<AppInstallManageDto> appInstallManageDtoList = new();
            var now = DateTime.Now;

            if (installTimeScope == "近半月未完成")
            {
                var startRecentHalfMonth = now.AddDays(-15).Date;
                var endRecentHalfMonth = now.Date.AddDays(1).AddSeconds(-1);
                appInstallManageDtoList = await NotFinishInstallTaskListAsync(belongingBusinessIdArray, searchValue, startRecentHalfMonth, endRecentHalfMonth, pageIndex, pageSize);
            }
            else if (installTimeScope == "超半月未完成")
            {
                var startHalfToMonth = now.AddMonths(-1).Date;
                var endHalfToMonth = now.AddDays(-16).Date.AddDays(1).AddSeconds(-1);
                appInstallManageDtoList = await NotFinishInstallTaskListAsync(belongingBusinessIdArray, searchValue, startHalfToMonth, endHalfToMonth, pageIndex, pageSize);
            }
            else if (installTimeScope == "超一月未完成")
            {
                var endOverMonth = now.AddMonths(-1).Date.AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);
                appInstallManageDtoList = await NotFinishInstallTaskListAsync(belongingBusinessIdArray, searchValue, null, endOverMonth, pageIndex, pageSize);
            }
            else if (installTimeScope == "已完成")
            {
                appInstallManageDtoList = await FinishInstallTaskListAsync(belongingBusinessIdArray, searchValue, startDateStr, endDateStr, pageIndex, pageSize);
            }
            return appInstallManageDtoList;
        }

        /// <summary>
        /// 获取车辆数合计
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<int> GetInstallCarSumTotal(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            int count;

            var query = await InstallCarSumListAsync(belongingBusinessIdArray, "", startDateStr, endDateStr, pageIndex, pageSize);

            count = query.records > 0 ? query.records : 0;

            return count;
        }

        /// <summary>
        /// 获取安装车辆列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员集合</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppInstallManageDto>> GetInstallCarList(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, string searchValue, int pageIndex, int pageSize)
        {

            return await InstallCarSumListAsync(belongingBusinessIdArray, searchValue, startDateStr, endDateStr, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取单个业务员安装车辆列表
        /// </summary>
        /// <param name="belongingBusinessId">业务员id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppInstallManageDto>> GetBusinessInstallCarList(string belongingBusinessId, string startDateStr, string endDateStr, string searchValue, int pageIndex, int pageSize)
        {
            string[] belongingBusinessIdArray = new string[1];
            belongingBusinessIdArray[0] = belongingBusinessId;
            return await InstallCarSumListAsync(belongingBusinessIdArray, searchValue, startDateStr, endDateStr, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取当前小组车辆总数列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppInstallManageDto>> InstallCarSumListAsync(string[] belongingBusinessIdArray, string searchValue, string startDateStr, string endDateStr, int pageIndex = 1, int pageSize = 10)
        {
            List<InstallEntity> queryInstallList = new();
            List<CKSIMInfoEntity> queryCKSIMInfoList = new();
            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && x.RealName != null && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.InstallationMode != "移装").ToListAsync();
                if (startDateStr != "" && endDateStr != "")
                {
                    var startDate = DateTime.Parse(startDateStr);
                    var endDate = DateTime.Parse(endDateStr);
                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }
                else
                {
                    DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                    DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                    DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }

                var installIdArray = queryInstallList.Select(x => x.Id).ToArray();
                queryCKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && installIdArray.Contains(x.InstallID)).ToListAsync();
            }

            var query = (from i in queryInstallList
                         join c in queryCKSIMInfoList on i.Id equals c.InstallID
                         select new AppInstallManageDto
                         {
                             Id = i.Id,
                             Costomerunit = i.Costomerunit,
                             CarNum = c.CarNum,
                             Bussiness = i.Bussiness,
                             XTDistributeLeafletsTimeString = c.XTDistributeLeafletsTime?.ToString("yyyy-MM-dd"),
                             InstallLevelRegion = c.installLevelRegion,
                             InstallTimeString = c.installTime?.ToString("yyyy-MM-dd"),
                         });
            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Bussiness.Contains(searchValue) || (!string.IsNullOrEmpty(x.CarNum) && x.CarNum.Contains(searchValue)));
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCarInfoApiEntitySelect = query.Skip(skip).Take(pageSize);

            return new PagedResult<AppInstallManageDto>
            {
                rows = appCarInfoApiEntitySelect.ToList(),
                records = query.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取未完成维护任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetNotFinishMaintenanceTaskCount(string[] belongingBusinessIdArray)
        {
            AppInstallManageDto dto = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                var queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && (queryUsers.Contains(x.Bussiness) || queryUsers.Contains(x.Recorder)) && (x.IsOver == "未完成" || x.IsOver == null)).ToListAsync();

                var now = DateTime.Now;

                // 近一周
                var startRecentWeek = now.AddDays(-7).Date;
                var endRecentWeek = now.Date.AddDays(1).AddSeconds(-1);

                // 超一周到半月
                var startOneToHalfMonth = now.AddDays(-15).Date;
                var endOneToHalfMonth = now.AddDays(-8).Date.AddDays(1).AddSeconds(-1);

                // 超半月
                var endOverHalfMonth = now.AddDays(-16).Date.AddHours(23).AddMinutes(59).AddSeconds(59);

                dto = new AppInstallManageDto
                {
                    NearOneWeekNotFinishMaintenanceTaskCount = queryMaintainDataList.Count(x => x.AbnormalTime >= startRecentWeek && x.AbnormalTime <= endRecentWeek),
                    SurpassOneWeekNotFinishMaintenanceTaskCount = queryMaintainDataList.Count(x => x.AbnormalTime >= startOneToHalfMonth && x.AbnormalTime <= endOneToHalfMonth),
                    SurpassHalfMonthNotFinishMaintenanceTaskCount = queryMaintainDataList.Count(x => x.AbnormalTime <= endOverHalfMonth),
                };
            }

            return dto;
        }

        /// <summary>
        /// 获取当前小组未完成维护任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="startDate">开始时间</param>
        /// <param name="endDate">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppInstallManageDto>> NotFinishMaintenanceTaskListAsync(string[] belongingBusinessIdArray, string searchValue, DateTime? startDate, DateTime? endDate, int pageIndex = 1, int pageSize = 10)
        {
            List<MaintainDataEntity> queryMaintainDataList = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                var queryMaintainData = _context.MaintainData.Where(x => !x.IsDeleted && (queryUsers.Contains(x.Bussiness) || queryUsers.Contains(x.Recorder)) && (x.IsOver == "未完成" || x.IsOver == null));
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryMaintainData = queryMaintainData.Where(x => x.CostomerName.Contains(searchValue) || x.Bussiness.Contains(searchValue));
                }
                if (startDate != null)
                {
                    queryMaintainData = queryMaintainData.Where(x => x.AbnormalTime >= startDate);
                }

                if (endDate != null)
                {
                    queryMaintainData = queryMaintainData.Where(x => x.AbnormalTime <= endDate);
                }

                queryMaintainDataList = await queryMaintainData.ToListAsync();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appMaintainDataApiEntitySelect = queryMaintainDataList.Select(item => new AppInstallManageDto
            {
                Id = item.Id,
                Bussiness = item.Bussiness,
                CarNum = item.CarNum,
                CostomerName = item.CostomerName,
                AbnormaltimeString = item.AbnormalTime?.ToString("yyyy-MM-dd"),
                ThisDriverTel = item.thisDriverTel,
                ThisContact = item.ThisContact,

            }).Skip(skip).Take(pageSize);


            return new PagedResult<AppInstallManageDto>
            {
                rows = appMaintainDataApiEntitySelect.ToList(),
                records = queryMaintainDataList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取超过半个月未完成维护任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<int> GetSurpassHalfMonthNotFinishMaintenanceTaskCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            int count;

            var query = await SurpassHalfMonthNotFinishMaintenanceTaskListAsync(belongingBusinessIdArray, "", pageIndex, pageSize);

            count = query.records > 0 ? query.records : 0;

            return count;
        }

        /// <summary>
        /// 获取当前小组半个月未完成维护任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppInstallManageDto>> SurpassHalfMonthNotFinishMaintenanceTaskListAsync(string[] belongingBusinessIdArray, string searchValue, int pageIndex = 1, int pageSize = 10)
        {
            List<MaintainDataEntity> queryMaintainDataList = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && (queryUsers.Contains(x.Bussiness) || queryUsers.Contains(x.Recorder)) && (x.IsOver == "未完成" || x.IsOver == null) && x.AbnormalTime.Value.AddDays(15) < DateTime.Now).ToListAsync();
            }


            if (!string.IsNullOrEmpty(searchValue))
            {
                queryMaintainDataList = queryMaintainDataList.Where(x => x.CostomerName.Contains(searchValue) || x.Bussiness.Contains(searchValue)).ToList();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appMaintainDataApiEntitySelect = queryMaintainDataList.Select(item => new AppInstallManageDto
            {
                Id = item.Id,
                Bussiness = item.Bussiness,
                CarNum = item.CarNum,
                CostomerName = item.CostomerName,
                AbnormaltimeString = item.AbnormalTime?.ToString("yyyy-MM-dd"),
                ThisDriverTel = item.thisDriverTel,
                ThisContact = item.ThisContact,
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppInstallManageDto>
            {
                rows = appMaintainDataApiEntitySelect.ToList(),
                records = queryMaintainDataList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取维护任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员集合</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="maintenanceTimeScope">维护任务状态</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        public async Task<PagedResult<AppInstallManageDto>> GetMaintenanceList(string[] belongingBusinessIdArray, string searchValue, string maintenanceTimeScope, int pageIndex, int pageSize)
        {
            PagedResult<AppInstallManageDto> appInstallManageDtoList = new();

            var now = DateTime.Now;

            if (maintenanceTimeScope == "近一周未完成")
            {
                var startRecentWeek = now.AddDays(-7).Date;
                var endRecentWeek = now.Date.AddDays(1).AddSeconds(-1);
                appInstallManageDtoList = await NotFinishMaintenanceTaskListAsync(belongingBusinessIdArray, searchValue, startRecentWeek, endRecentWeek, pageIndex, pageSize);
            }
            else if (maintenanceTimeScope == "超一周未完成")
            {
                var startOneToHalfMonth = now.AddDays(-15).Date;
                var endOneToHalfMonth = now.AddDays(-8).Date.AddDays(1).AddSeconds(-1);
                appInstallManageDtoList = await NotFinishMaintenanceTaskListAsync(belongingBusinessIdArray, searchValue, startOneToHalfMonth, endOneToHalfMonth, pageIndex, pageSize);
            }
            else if (maintenanceTimeScope == "超半月未完成")
            {
                var endOverHalfMonth = now.AddDays(-16).Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                appInstallManageDtoList = await NotFinishMaintenanceTaskListAsync(belongingBusinessIdArray, searchValue, null, endOverHalfMonth, pageIndex, pageSize);
            }
            return appInstallManageDtoList;
        }

        /// <summary>
        /// 获取未完成常规任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<int> GetNotRoutineTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            var query =  await NotRoutineTaskListAsync(belongingBusinessIdArray,"", startDateStr, endDateStr, pageIndex, pageSize);

            return query.records > 0 ? query.records : 0;
        }

        /// <summary>
        /// 获取未完成的常规任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppInstallManageDto>> NotRoutineTaskListAsync(string[] belongingBusinessIdArray, string searchValue, string startDateStr, string endDateStr, int pageIndex = 1, int pageSize = 10)
        {
            List<RoutineTaskEntity> queryRoutineTaskList = new();


            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryRoutineTaskList = await _context.RoutineTask.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.BusinessId) && x.CustomerHandleState != "已处理").ToListAsync();

                if (startDateStr != "" && endDateStr != "")
                {
                    var startDate = DateTime.Parse(startDateStr);
                    var endDate = DateTime.Parse(endDateStr);
                    queryRoutineTaskList = queryRoutineTaskList.Where(x => x.Ordertime >= startDate && x.Ordertime <= endDate).ToList();
                }
                else
                {
                    DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                    DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                    DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                    queryRoutineTaskList = queryRoutineTaskList.Where(x => x.Ordertime >= startDate && x.Ordertime <= endDate).ToList();
                }
            }


            if (!string.IsNullOrEmpty(searchValue))
            {
                queryRoutineTaskList = queryRoutineTaskList.Where(x => x.CostomerUnit.Contains(searchValue) || x.Bussiness.Contains(searchValue)).ToList();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appMaintainDataApiEntitySelect = queryRoutineTaskList.Select(item => new AppInstallManageDto
            {
                 Id = item.Id,
                 Ordertimestring = item.Ordertime.ToString("yyyy-MM-dd"),
                 Bussiness = item.Bussiness,//业务负责人
                 TaskType = item.TaskType,
                 CostomerUnit = item.CostomerUnit,
                 CostomerName = item.CostomerName,
                 CustomerHandleState = item.CustomerHandleState
             }).Skip(skip).Take(pageSize);

            return new PagedResult<AppInstallManageDto>
            {
                rows = appMaintainDataApiEntitySelect.ToList(),
                records = queryRoutineTaskList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取已完成常规任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<int> GetFinishRoutineTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            var query = await FinishRoutineTaskListAsync(belongingBusinessIdArray, "", startDateStr, endDateStr, pageIndex, pageSize);

            return query.records > 0 ? query.records : 0;
        }

        /// <summary>
        /// 获取已完成的常规任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppInstallManageDto>> FinishRoutineTaskListAsync(string[] belongingBusinessIdArray, string searchValue, string startDateStr, string endDateStr, int pageIndex = 1, int pageSize = 10)
        {
            List<RoutineTaskEntity> queryRoutineTaskList = new();


            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryRoutineTaskList = await _context.RoutineTask.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.BusinessId) && x.CustomerHandleState == "已处理").ToListAsync();

                if (startDateStr != "" && endDateStr != "")
                {
                    var startDate = DateTime.Parse(startDateStr);
                    var endDate = DateTime.Parse(endDateStr).AddDays(1);
                    queryRoutineTaskList = queryRoutineTaskList.Where(x => x.Ordertime >= startDate && x.Ordertime < endDate).ToList();
                }
                else
                {
                    DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                    DateTime startDate = dt.AddDays(1- dt.Day); //本月月初
                    DateTime endDate = startDate.AddMonths(1); //本月月末
                    queryRoutineTaskList = queryRoutineTaskList.Where(x => x.Ordertime >= startDate && x.Ordertime < endDate).ToList();
                }
            }


            if (!string.IsNullOrEmpty(searchValue))
            {
                queryRoutineTaskList = queryRoutineTaskList.Where(x => x.CostomerUnit.Contains(searchValue) || x.Bussiness.Contains(searchValue)).ToList();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appMaintainDataApiEntitySelect = queryRoutineTaskList.Select(item => new AppInstallManageDto
            {
                Id =item.Id,
                Ordertimestring = item.Ordertime.ToString("yyyy-MM-dd"),
                Bussiness = item.Bussiness,//业务负责人
                TaskType = item.TaskType,
                CostomerUnit = item.CostomerUnit,
                CostomerName = item.CostomerName,
                CustomerHandleState = item.CustomerHandleState
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppInstallManageDto>
            {
                rows = appMaintainDataApiEntitySelect.ToList(),
                records = queryRoutineTaskList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取常规任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员集合</param>
        /// <param name="routineTimeScope">常规任务状态</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppInstallManageDto>> GetRoutineList(string[] belongingBusinessIdArray, string routineTimeScope, string searchValue, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            PagedResult<AppInstallManageDto> appInstallManageDtoList = new();

            if (routineTimeScope == "未完成")
            {
                appInstallManageDtoList = await NotRoutineTaskListAsync(belongingBusinessIdArray, searchValue, startDateStr, endDateStr, pageIndex, pageSize);

            }
            else if (routineTimeScope == "已完成")
            {
                appInstallManageDtoList = await FinishRoutineTaskListAsync(belongingBusinessIdArray, searchValue, startDateStr, endDateStr, pageIndex, pageSize);
            }
            return appInstallManageDtoList;
        }

        /// <summary>
        /// 获取当前小组各业务员安装车辆数列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <returns></returns>
        public async Task<List<AppInstallManageDto>> GetBelongingBusinessInstallCarSumList(string[] belongingBusinessIdArray, string startDateStr, string endDateStr)
        {

            List<InstallEntity> queryInstallList = new();
            List<CKSIMInfoEntity> queryCKSIMInfoList = new();
            List<AppInstallManageDto> appInstallManageDtoList = new();
            var queryUsers = await _context.Users.Where(x => belongingBusinessIdArray.Contains(x.Id)).ToListAsync();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsersName = queryUsers.Select(x => x.RealName).ToList();
                queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsersName.Contains(x.Bussiness) && x.InstallationMode != "移装").ToListAsync();
                if (startDateStr != "" && endDateStr != "")
                {
                    var startDate = DateTime.Parse(startDateStr);
                    var endDate = DateTime.Parse(endDateStr);
                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }
                else
                {
                    DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                    DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                    DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }

                var installIdArray = queryInstallList.Select(x => x.Id).ToArray();
                queryCKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && installIdArray.Contains(x.InstallID)).ToListAsync();
            }

            var query = (from i in queryInstallList
                         join c in queryCKSIMInfoList on i.Id equals c.InstallID
                         select new
                         {
                             i.Bussiness,
                             c
                         });

            foreach (var item in belongingBusinessIdArray)
            {
                var RealName = queryUsers.Where(x => x.Id == item).FirstOrDefault().RealName;
                AppInstallManageDto appInstallManageDto = new()
                {
                    Bussiness = RealName,
                    BussinessId = item,
                    InstallCarNum = query.Where(x => x.Bussiness == RealName).Count()
                };

                appInstallManageDtoList.Add(appInstallManageDto);
            }

            return appInstallManageDtoList;
        }

        /// <summary>
        /// 根据安装主表ID，获取车的计划安装数、派单数、安装数
        /// </summary>
        /// <param name="cKSIMInfoEntityList">仓库Sim表集合</param>
        /// <returns></returns>
        private static string GetCarsDetailExt(List<CKSIMInfoEntity> cKSIMInfoEntityList)
        {
            int planInstallCount = 0; //计划安装数
            int distributeLeafletsCount = 0; //派单数
            int InstallCount = 0; //已安装数
            planInstallCount = cKSIMInfoEntityList.Count;
            if (cKSIMInfoEntityList.Count > 0 && planInstallCount > 0)
            {
                distributeLeafletsCount = cKSIMInfoEntityList.Where(a => a.XTYNDistributeLeaflets == "是").Count();
                InstallCount = cKSIMInfoEntityList.Where(a => a.JFSFWCAZ == "已完成").Count();
            }
            return "计划(" + planInstallCount + ")     派单(" + distributeLeafletsCount + ")     安装(" + InstallCount + ")";
        }

        /// <summary>
        /// 添加安装单-获取当前登录用户
        /// <param name="userId">用户id</param>
        /// </summary>
        public async Task<string> GetUsersName(string userId)
        {
            string userName = "";
            var queryUsers = await _context.Users.Where(x => !x.IsDeleted && x.Id == userId).FirstOrDefaultAsync();

            if (queryUsers != null)
            {
                userName = queryUsers.RealName;
            }
            return userName;
        }

        /// <summary>
        /// 添加安装单,常规任务-获取所有用户信息
        /// </summary>
        public async Task<List<UserDto>> GetBusinessNameList()
        {
            List<UserDto> userDtoList = new();
            var queryUserList = await _context.Users.Where(x => !x.IsDeleted).ToListAsync();
            foreach (var item in queryUserList)
            {
                UserDto userDto = new();
                userDto.Id = item.Id;
                userDto.RealName = item.RealName;
                userDtoList.Add(userDto);
            }

            return userDtoList;
        }

        /// <summary>
        /// 添加安装单,常规任务-获取行业客户信息
        /// </summary>
        public async Task<List<BasicInformationDto>> GetIndustryCustomerUnitList()
        {
            List<BasicInformationDto> basicInformationDtoList = new();
            var queryUserList = await _context.CustomerArchives.Where(x => !x.IsDeleted).ToListAsync();
            foreach (var item in queryUserList)
            {
                if (!string.IsNullOrEmpty(item.CustomerUnit))
                {
                    BasicInformationDto basicInformationDto = new();
                    basicInformationDto.Id = item.Id;
                    basicInformationDto.CostomerUnit = item.CustomerUnit;
                    basicInformationDtoList.Add(basicInformationDto);
                }
            }

            return basicInformationDtoList;
        }

        /// <summary>
        /// 添加安装单,常规任务-获取个人客户信息
        /// </summary>
        public async Task<List<BasicInformationDto>> GetPersonalCustomerUnitList()
        {
            List<BasicInformationDto> basicInformationDtoList = new();
            var queryUserList = (await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人车辆").ToListAsync()).GroupBy(x => x.CostomerUnit).Select(x => x.First());
            foreach (var item in queryUserList)
            {
                if (!string.IsNullOrEmpty(item.CostomerUnit))
                {
                    BasicInformationDto basicInformationDto = new();
                    basicInformationDto.Id = item.Id;
                    basicInformationDto.CostomerUnit = item.CostomerUnit;
                    basicInformationDtoList.Add(basicInformationDto);
                }
            }

            return basicInformationDtoList;
        }

        /// <summary>
        /// 添加安装单,常规任务-获取客户信息
        /// <param name="searchValue">前端查询值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// </summary>
        public async Task<List<BasicInformationDto>> GetCustomerUnitList(string searchValue, int pageIndex, int pageSize)
        {
            var skip = Math.Max((pageIndex - 1) * pageSize, 0);
            List<BasicInformationDto> basicInformationDtoList = new();
            var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted);
            if (searchValue.IsNotBlank())
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.CostomerUnit.Contains(searchValue));
            }

            var queryUserList = (await queryBasicInformation.ToListAsync()).GroupBy(x => x.CostomerUnit).Select(x => x.First()).Skip(skip).Take(pageSize).ToList();

            foreach (var item in queryUserList)
            {
                if (!string.IsNullOrEmpty(item.CostomerUnit))
                {
                    BasicInformationDto basicInformationDto = new();
                    basicInformationDto.Id = item.Id;
                    basicInformationDto.CostomerUnit = item.CostomerUnit;
                    basicInformationDtoList.Add(basicInformationDto);
                }
            }

            return basicInformationDtoList;
        }

        /// <summary>
        /// 添加安装单
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        public async Task<bool> AddInstallForm(ApiInstallFormFilters apiInstallFormFilters)
        {
            InstallEntity installEntity = new();
            using (var transaction = _context.Database.BeginTransaction())
            {
                installEntity = await AddInstallEntity(apiInstallFormFilters);
                if (installEntity.Id != null)
                {
                    var entities = _context.parts.Where(x => !x.IsDeleted && x.InstallID == installEntity.Id);
                    entities.ForEach(item => item.IsDeleted = true);

                    if (apiInstallFormFilters.EquipmentNameStr.IsNotBlank() && apiInstallFormFilters.EquipmentNumStr.IsNotBlank())
                    {
                        var nameStrArray = apiInstallFormFilters.EquipmentNameStr.Split(",");
                        var numStrArray = apiInstallFormFilters.EquipmentNumStr.Split(",");
                        AddPartsEntity(installEntity, "设备", nameStrArray, numStrArray);
                    }
                    if (apiInstallFormFilters.RoutineFittingsNameStr.IsNotBlank() && apiInstallFormFilters.RoutineFittingsNumStr.IsNotBlank())
                    {
                        var nameStrArray = apiInstallFormFilters.RoutineFittingsNameStr.Split(",");
                        var numStrArray = apiInstallFormFilters.RoutineFittingsNumStr.Split(",");
                        AddPartsEntity(installEntity, "常规配件", nameStrArray, numStrArray);
                    }
                    if (apiInstallFormFilters.CameraFittingsNameStr.IsNotBlank() && apiInstallFormFilters.CameraFittingsNumStr.IsNotBlank())
                    {
                        var nameStrArray = apiInstallFormFilters.CameraFittingsNameStr.Split(",");
                        var numStrArray = apiInstallFormFilters.CameraFittingsNumStr.Split(",");
                        AddPartsEntity(installEntity, "摄像头配件", nameStrArray, numStrArray);
                    }
                    if (apiInstallFormFilters.StorageFittingsNameStr.IsNotBlank() && apiInstallFormFilters.StorageFittingsNumStr.IsNotBlank())
                    {
                        var nameStrArray = apiInstallFormFilters.StorageFittingsNameStr.Split(",");
                        var numStrArray = apiInstallFormFilters.StorageFittingsNumStr.Split(",");
                        AddPartsEntity(installEntity, "存储配件", nameStrArray, numStrArray);
                    }

                    await AddCKSIMInfo(apiInstallFormFilters, installEntity);
                }
                transaction.Commit();
            }
            var boolFlag = await _context.SaveChangesAsync() > 0;

            if (boolFlag)
            {
                if (installEntity.YNTechnologyScene)
                {
                    // 扫描安装单异常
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

            return boolFlag;
        }

        /// <summary>
        /// 添加安装单-添加新装单
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        private async Task<InstallEntity> AddInstallEntity(ApiInstallFormFilters api)
        {
            var queryInstallList = await _context.Install.Where(x => x.Id == api.Id && !x.IsDeleted).ToListAsync();
            InstallEntity installEntity = new();
            if (queryInstallList.Count == 0)
            {
                var queryUsers = await _context.Users.Where(x => x.Id == api.UserId).FirstOrDefaultAsync();
                string usersName = "";
                if (queryUsers != null)
                {
                    usersName = queryUsers.RealName;
                }

                installEntity.Bussiness = api.Business;
                installEntity.BusinessId = api.BusinessId;
                installEntity.CostomerName = api.CostomerName;
                installEntity.ContactTel = api.ContactTel;
                installEntity.VehicleOwnerTel = api.VehicleOwnerTel;
                installEntity.Costomerunit = api.CustomerUnit;
                installEntity.InstallArea = api.InstallArea;
                installEntity.InstallAddress = api.InstallAddress;
                installEntity.CostomerType = api.CostomerType;
                installEntity.InstallationMode = api.InstallAtionMode;
                installEntity.InstallationStandard = api.InstallAtionStandard;
                installEntity.SiteRequirements = api.SiteRequireMents;
                installEntity.CustomerPayment = api.CustomerPayment;
                if (!string.IsNullOrEmpty(api.CollectingAmount) && !string.IsNullOrEmpty(api.CollectingAmount))
                {
                    installEntity.CollectingAmount = Convert.ToDecimal(api.CollectingAmount);
                }
                installEntity.IsTakeProve = api.IsTakeProve == "是";
                installEntity.IsTakeContract = api.IsTakeContract == "是";
                installEntity.IsNeedTurnTheNet = api.IsNeedTurnThenet == "是";
                installEntity.IsCollectFreightInfo = api.IsCollectFreightInfo == "是";
                installEntity.PlannedInstallationTime = Convert.ToDateTime(api.PlannedInstallAtionTime);
                installEntity.PlanInstalledQuantity = Convert.ToInt32(api.PlanInstalledQuantity);
                installEntity.Attention = api.Attention;
                installEntity.OnThePlatform = api.OnthePlatform;
                installEntity.ServiceFee = Convert.ToDecimal(api.ServiceFee);
                installEntity.ServiceFeeUnit = api.ServiceFeeUnit;
                installEntity.PaymentMode = api.PayMentMode;
                installEntity.InstallFee = Convert.ToDecimal(api.InstallFee);
                installEntity.YNTechnologyScene = api.YnTechnologyScene == "是";
                installEntity.YNCKStockUp = api.YnckStockUp == "是";
                installEntity.CarType = api.CarType;
                installEntity.Init();
                installEntity.Id = api.Id;
                installEntity.OaOperator = usersName;
                installEntity.Creator = usersName;
                installEntity.Ordertime = installEntity.CreateDateTime;
                installEntity.BusinessId = api.UserId;
                installEntity.AmountRemarks = api.AmountRemarks;
                installEntity.FirstServiceTime = api.FirstServiceTime.IsNotBlank() ? Convert.ToDateTime(api.FirstServiceTime) : null;
                installEntity.IsStock = "未备货";
                installEntity.IsdistributeLeaflets = "否";
                //新增单时初始化状态为“未阅”
                installEntity.YNConsult = "未阅";
                //默认数量正常
                installEntity.NumberYNAbnormal = "数量正常";
                //数据来源：钉钉系统
                installEntity.DataSource = DataSourceType.DingTalk;

                var area = await _context.DistributionArea.FirstOrDefaultAsync(x => x.AreaName == installEntity.InstallArea);
                if (area != null)
                {
                    installEntity.xJAreaName = area.XJAreaName;
                }

                //是否上平台
                if (installEntity.OnThePlatform == "是")
                {
                    installEntity.NewAndOldCostomer = api.NewAndOldCostomer;
                    installEntity.NewAccount = api.NewAccount;
                    installEntity.SubjectionMotorcade = api.SubjectionMotoRcade;
                    installEntity.VehicleContact = api.VehicleContact;
                    installEntity.PlatformName = api.PlatFormName;
                    installEntity.PlatformRequirement = api.PlatformRequirement;
                }


                _context.Install.Add(installEntity);
            }
            return installEntity;
        }

        /// <summary>
        /// 添加安装单-添加新装单的配件
        /// </summary>
        /// <param name="partsType">配件类型</param>
        /// <param name="nameStrArray">配件名字数组</param>
        /// <param name="numStrArray">配件数量数组</param>
        /// <returns></returns>

        private void AddPartsEntity(InstallEntity installEntity, string partsType, string[] nameStrArray, string[] numStrArray)
        {

            List<partsEntity> partsEntityList = new();

            var max = nameStrArray == null ? 0 : nameStrArray.Length;
            
            for (var i = 0; i < max; i++)
            {
                partsEntity parts = new();
                parts.Init();
                //当创建人为空时说明该条数据是添加安装单过来的，反之则是编辑安装单过来的，所以配件表创建人应等于安装单的修改人
                parts.Creator = installEntity.Updater ?? installEntity.Creator;
                parts.InstallID = installEntity.Id;
                parts.PartsName = nameStrArray[i];
                parts.PartsNum = numStrArray[i];
                parts.PartsType = partsType;
                parts.DataSource = DataSourceType.DingTalk;
            
                partsEntityList.Add(parts);
            }
            _context.parts.AddRange(partsEntityList);
        }

        /// <summary>
        /// 添加安装单-添加CKSIMInfo
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <param name="installEntity">新装单数据</param>
        /// <returns></returns>
        private async Task AddCKSIMInfo(ApiInstallFormFilters api, InstallEntity installEntity)
        {
            if (api.CarMessageShowStr != "")
            {
                var usedCarArray = api.UsedCarStr?.Split(",");
                var carNumArray = api.CarNumStr?.Split(",");
                var ownerPhoneArray = api.OwnerPhoneStr?.Split(",");
                var frameNumBerArray = api.FrameNumBerStr?.Split(",");
                var equipmentIdArray = api.EquipmentIdStr?.Split(",");
                var carInfoiscompleteArray = api.CarInfoiscompleteStr?.Split(",");
                var zlsfbqArray = api.ZlsfbqStr?.Split(",");

                List<CKSIMInfoEntity> cKSIMInfoEntityList = new();

                var max = usedCarArray == null ? 0 : usedCarArray.Length;

                for (var i = 0; i < max; i++)
                {
                    CKSIMInfoEntity cksiminfo = new();
                    cksiminfo.Init();
                    cksiminfo.Creator = installEntity.Creator;
                    cksiminfo.InstallID = installEntity.Id;
                    cksiminfo.UsedCar = usedCarArray[i] == "空" ? "" : usedCarArray[i];
                    cksiminfo.CarNum = carNumArray[i] == "空" ? "" : carNumArray[i];
                    cksiminfo.OwnerPhone = ownerPhoneArray[i] == "空" ? "" : ownerPhoneArray[i];
                    cksiminfo.FrameNumber = frameNumBerArray[i] == "空" ? "" : frameNumBerArray[i];
                    cksiminfo.EquipmentID = equipmentIdArray[i] == "空" ? "" : equipmentIdArray[i];
                    cksiminfo.CarInfoISComplete = carInfoiscompleteArray[i] == "是";
                    cksiminfo.ZLSFBQ = zlsfbqArray[i] == "是";
                    cksiminfo.JFSFWCAZ = "未完成";
                    cksiminfo.JSYNComplete = "未结单";
                    cksiminfo.XTYNExamine = GetXTYNExamine(api.OnthePlatform, api.YnTechnologyScene, carInfoiscompleteArray[i]);
                    cksiminfo.YNPlatform = "否";
                    cksiminfo.installLevel = "立即";
                    cksiminfo.installTime = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd HH:mm:ss"));
                    cksiminfo.DataSource = DataSourceType.DingTalk;

                    cKSIMInfoEntityList.Add(cksiminfo);
                }

                if (cKSIMInfoEntityList.Count > 0)
                {
                    _context.CKSIMInfo.AddRange(cKSIMInfoEntityList);
                }

                var customerInfo = await _context.CustomerArchives.FirstOrDefaultAsync(b => !b.IsDeleted && b.CustomerUnit == installEntity.Costomerunit);
                var userEntity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.RealName == installEntity.Bussiness); //获取业务负责人在用户表中的实体数据
                var departmentsEntityList = await _context.Departments.Where(x => !x.IsDeleted).ToListAsync();

                //获取该笔安装单中存在基础资料的车辆数据以及新装挂账的数据
                var cKSIMInfoEntityListCarNumArray = cKSIMInfoEntityList.Select(x => x.CarNum).ToArray();
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && cKSIMInfoEntityListCarNumArray.Contains(x.CarNum) && x.UseState != "退网").ToListAsync();
                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && cKSIMInfoEntityListCarNumArray.Contains(x.CarNum)).ToListAsync();

                List<BasicInformationEntity> basicInformationEntityList = new();
                List<BasicInformationEntity> updateBasicInformationEntityList = new();
                List<InstallAccountEntity> installAccountEntityList = new();
                List<InstallAccountEntity> updateInstallAccountEntityList = new();
                foreach (var item in cKSIMInfoEntityList)
                {
                    if (item.XTYNExamine == "已审核")
                    {
                        //安装模式是移装、平移、安装、对接+新安装、对接都进基础资料表
                        //网约车=》1.如果基础资料存在该车牌号数据则更新车载号跟安装时间字段，不存在则添加数据
                        //         2.存在基础资料的情况下同时存在新装挂账数据，则更新新装挂账数据，不存在新装挂账数据，则新增一条新装挂账数据
                        if (installEntity.InstallationMode == "移装" || installEntity.InstallationMode == "平移" || installEntity.InstallationMode == "安装" || installEntity.InstallationMode == "对接+新安装" || installEntity.InstallationMode == "对接")
                        {
                            var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.CarNum == item.CarNum);
                            if (queryBasicInformation != null && installEntity.CostomerType == "网约车") {
                                queryBasicInformation.InstallDate = item.installTime;
                                queryBasicInformation.TerminalID = item.EquipmentID;
                                queryBasicInformation.Updater = item.Creator;
                                queryBasicInformation.UpdateTime = DateTime.Now;
                                queryBasicInformation.InstallId = installEntity.Id;
                                queryBasicInformation.CKSIMInfoId = item.Id;
                                updateBasicInformationEntityList.Add(queryBasicInformation);

                                var queryInstallAccount = queryInstallAccountList.FirstOrDefault(x => x.CarNum == item.CarNum);
                                if (queryInstallAccount == null)
                                {
                                    var installAccount = AddDateToInstallAccount(queryBasicInformation);
                                    installAccountEntityList.Add(installAccount);
                                }
                                else
                                {
                                    queryInstallAccount.InstallDate = item.installTime;
                                    queryInstallAccount.TerminalID = item.EquipmentID;
                                    queryInstallAccount.Updater = item.Creator;
                                    queryInstallAccount.UpdateTime = DateTime.Now;
                                    updateInstallAccountEntityList.Add(queryInstallAccount);
                                }
                            }
                            else
                            {
                                var basicInformation = AddDateToBasicInformation(basicInformationEntityList, customerInfo, userEntity, departmentsEntityList, installEntity, item);
                                basicInformationEntityList.Add(basicInformation);
                                if (basicInformation.IsOnAccount)
                                {
                                    var installAccount = AddDateToInstallAccount(basicInformation);
                                    installAccountEntityList.Add(installAccount);
                                }
                            }
                        }
                    }
                }

                if (basicInformationEntityList.Count > 0)
                {
                    _context.BasicInformation.AddRange(basicInformationEntityList);
                }
                if (installAccountEntityList.Count > 0)
                {
                    _context.InstallAccount.AddRange(installAccountEntityList);
                }
                if (updateBasicInformationEntityList.Count > 0)
                {
                    _context.BasicInformation.UpdateRange(updateBasicInformationEntityList);
                }
                if (updateInstallAccountEntityList.Count > 0)
                {
                    _context.InstallAccount.UpdateRange(updateInstallAccountEntityList);
                }
            }
        }

        /// <summary>
        /// 添加安装单-新装结单--安装模式为移装、平移、安装、对接+新安装、对接的数据，添加到基础资料表
        /// </summary>
        /// <param name="customerInfo">客户档案数据</param>
        /// <param name="userEntity">用户表数据</param>
        /// <param name="departmentsEntityList">公司表数据</param>
        /// <param name="installEntity">新装单数据</param>
        /// <param name="CKSIMInfo">仓库SIM数据</param>
        /// <returns></returns>
        private BasicInformationEntity AddDateToBasicInformation(List<BasicInformationEntity> basicInformationEntityList, CustomerArchivesEntity customerInfo, UserEntity userEntity, List<DepartmentEntity> departmentsEntityList, InstallEntity installEntity, CKSIMInfoEntity CKSIMInfo)
        {
            BasicInformationEntity basicInformation = new();
            try
            {
                string firstSignerId = null; //第一签约人ID
                string departmentId = null; //部门ID
                string departmentName = null; //部门名称
                string businessId = null; //业务负责人ID
                string business = installEntity.Bussiness; //业务负责人姓名
                string belongingBusiness = null;//所属业务员
                string belongingBusinessid = null;//所属业务员ID

                if (null != userEntity)
                {
                    businessId = userEntity.Id;
                    departmentId = userEntity.DepartmentId;
                }

                //第一签约人默认为安装任务中业务负责人、第一签约时默认间为此任务中安装日期
                firstSignerId = businessId;
                string firstSigner = installEntity.Bussiness; //第一签约人姓名
                DateTime? firstSigningTime = installEntity.PlannedInstallationTime; //第一签约时间
                belongingBusiness = installEntity.Bussiness;
                belongingBusinessid = businessId;

                //客户单位在基础资料中若存在且安装单为行业车，则获取此条数据的第一签约人ID、第一签约人姓名、第一签约时间
                if (null != customerInfo && installEntity.CarType == "行业车")
                {
                    firstSignerId = customerInfo.FirstSignerId;
                    firstSigner = customerInfo.FirstSigner;
                    firstSigningTime = customerInfo.FirstSigningTime;
                    belongingBusinessid = customerInfo.BelongingBusinessId;
                    belongingBusiness = customerInfo.BelongingBusiness;
                }

                if (!string.IsNullOrEmpty(departmentId))
                {
                    var departmentsEntity = departmentsEntityList.FirstOrDefault(x => x.Id == departmentId);
                    if (null != departmentsEntity)
                        departmentName = departmentsEntity.Name;
                }

                basicInformation.Init();
                basicInformation.Creator = installEntity.Creator;
                basicInformation.InstallId = installEntity.Id;
                basicInformation.CKSIMInfoId = CKSIMInfo.Id;
                basicInformation.CarNum = CKSIMInfo.CarNum;
                basicInformation.CarNum_query = CKSIMInfo.CarNum == null ? "" : Regex.Replace(CKSIMInfo.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                basicInformation.SecondCarNum = CKSIMInfo.SecondCarNum;
                basicInformation.SelfMadeNumber = CKSIMInfo.SelfNumbering;
                //去掉客户名称中的空格、回车、tab以及空行
                basicInformation.CostomerUnit = installEntity.Costomerunit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
                basicInformation.CostomerType = installEntity.CostomerType;
                basicInformation.SimID = CKSIMInfo.SimNumber;
                basicInformation.TerminalID = CKSIMInfo.EquipmentID;
                basicInformation.FrameNumber = CKSIMInfo.FrameNumber;
                basicInformation.MotorCade = installEntity.SubjectionMotorcade;
                basicInformation.EquipmentName = CKSIMInfo.CKSimEquipment;
                basicInformation.InstallDate = CKSIMInfo.installTime;
                basicInformation.DepartmentId = departmentId;
                basicInformation.DepartmentName = departmentName;
                basicInformation.BusinessId = businessId;
                basicInformation.Business = business;
                basicInformation.BelongingBusinessId = belongingBusinessid;
                basicInformation.BelongingBusiness = belongingBusiness;
                basicInformation.EntryBusinessId = businessId;
                basicInformation.EntryBusiness = business;
                basicInformation.FirstSignerId = firstSignerId;
                basicInformation.FirstSigner = firstSigner;
                basicInformation.FirstSigningTime = firstSigningTime;
                basicInformation.PlatformType = installEntity.PlatformName;
                basicInformation.ThisTimePayDate = null;
                basicInformation.NextTimePayDate = firstSigningTime;
                basicInformation.LastPayDate = null;
                basicInformation.UseState = "在网";
                basicInformation.UseStateDate = null;
                basicInformation.ContactMode = null;
                basicInformation.MarketFee = null;
                basicInformation.IsRead = false;
                basicInformation.Remarks = "";
                basicInformation.InstallationMode = installEntity.InstallationMode;//安装模式
                basicInformation.IsOnAccount = true;
                basicInformation.ServiceFee = installEntity.ServiceFee;//服务费
                basicInformation.ServiceFeeUnit = installEntity.ServiceFeeUnit;//服务费单位
                basicInformation.PaymentMode = installEntity.PaymentMode;//缴费方式
                basicInformation.InstallFee = installEntity.InstallFee;//安装费
                basicInformation.CarType = installEntity.CarType;
                basicInformation.DataSource = DataSourceType.DingTalk;

                if (basicInformation.InstallationMode == "移装")//安装模式为移装的不需要挂新装账
                {
                    basicInformation.IsOnAccount = false;
                }

                if (basicInformationEntityList.Count >0)
                {
                    //basicInformationEntityList为存在基础资料的数据
                    //用于判断同一笔安装单下同一辆车是否有多个设备
                    //多个设备只需要给其中一条数据赋值金额，其他数据金额为0并且不挂帐
                    //单个设备正常流程赋值金额
                    var queryBasicInformation = basicInformationEntityList.OrderByDescending(x => x.ServiceFee).FirstOrDefault(x => x.CarNum == basicInformation.CarNum);
                    if (queryBasicInformation != null && queryBasicInformation.InstallFee != 0)
                    {
                        basicInformation.InstallFee = 0;
                        basicInformation.ServiceFee = 0;
                        basicInformation.IsOnAccount = false;
                        basicInformation.Remarks = "同一笔安装单同一车牌下面存在多个设备，只在其中一个设备挂金额，其他设备金额均为零";
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("新装自动流转到基础资料：" + ex.Message);
            }

            return basicInformation;
        }

        /// <summary>
        /// 添加安装单-已挂账状态添加到新装挂账表
        /// </summary>
        /// <param name="basicInformation">基础资料数据</param>
        /// <returns></returns>
        private InstallAccountEntity AddDateToInstallAccount(BasicInformationEntity basicInformation)
        {
            InstallAccountEntity installAccountEntity = new()
            {
                Creator = basicInformation.Creator,
                BasicInformationId = basicInformation.Id,
                InstallId = basicInformation.InstallId,
                CostomerUnit = basicInformation.CostomerUnit,
                MotorCade = basicInformation.MotorCade,
                CarType = basicInformation.CarType,
                UseState = basicInformation.UseState,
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
                BelongingBusinessId = basicInformation.BelongingBusinessId,
                BelongingBusiness = basicInformation.BelongingBusiness,
                DataSource = DataSourceType.DingTalk,

            };
            installAccountEntity.Init();

            return installAccountEntity;
        }

        /// <summary>
        /// 添加安装单-获取协调审核状态
        /// </summary>
        /// <param name="onthePlatform">是否上平台</param>
        /// <param name="ynTechnologyScene">是否需要技术到现场</param>
        /// <param name="carInfoiscomplete">车辆资料是否齐全</param>
        /// <returns></returns>
        private static string GetXTYNExamine(string onthePlatform, string ynTechnologyScene, string carInfoiscomplete)
        {
            if (onthePlatform == "是" && ynTechnologyScene == "否" && carInfoiscomplete == "是")
                return "已审核";

            return "未审核";
        }

        /// <summary>
        /// 添加维护单-查询异常车辆集合
        /// </summary>        
        /// <param name="carNumStr">车牌号字符串</param>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        public async Task<List<MaintainDataDto>> GetCarNumList(string carNumStr, string customerUnit)
        {
            List<MaintainDataDto> maintainDataDtoList = new();

            var basicInformationList = await _context.BasicInformation.Where(x =>x.CarNum != null && x.CostomerUnit != null && !x.IsDeleted).Select(x => new { x.CarNum, x.CostomerUnit }).ToListAsync();

            if (carNumStr.IsNotBlank())
            {
                basicInformationList = basicInformationList.Where(x => x.CarNum.Contains(carNumStr)).ToList();
            }
            if (customerUnit.IsNotBlank()) //用于前端选择客户后，筛选出该客户名称下的车牌
            {
                basicInformationList = basicInformationList.Where(x => x.CostomerUnit == customerUnit).ToList();
            }

            foreach(var item in basicInformationList)
            {
                MaintainDataDto maintainDataDto = new();
                maintainDataDto.CarNum = item.CarNum;
                maintainDataDto.CostomerName = item.CostomerUnit;

                maintainDataDtoList.Add(maintainDataDto);

                if(maintainDataDtoList.Count > 15) {
                    break;
                }
            }
           
            return maintainDataDtoList;

        }

        /// <summary>
        /// 添加维护单-查询异常车辆的客户集合
        /// </summary>        
        /// <returns></returns>
        public async Task<List<MaintainDataDto>> GetCostomerNameList()
        {
            List<string> motorCadeInfoIdList = new();
            List<string> xJUserIdList = new();
            List<MaintainDataDto> maintainDataDtoList = new();

            var carAbnormalList = await _context.CarAbnormal.Where(x => x.MotorCadeInfoId != null && !x.IsDeleted).Select(x => new { x.MotorCadeInfoId }).ToListAsync();

            foreach (var item in carAbnormalList)
            {
                motorCadeInfoIdList.Add(item.MotorCadeInfoId);
            }

            var motorCadeInfoList = await _context.MotorCadeInfo.Where(x => !x.IsDeleted && x.XJUserId != null && motorCadeInfoIdList.Contains(x.Id)).Select(x => new { x.Id, x.XJUserId }).ToListAsync();

            foreach (var item in motorCadeInfoList)
            {
                xJUserIdList.Add(item.XJUserId);
            }

            var xJUserList = await _context.XJUser.Where(x => !x.IsDeleted && x.CostomerName != null && xJUserIdList.Contains(x.Id)).Select(x => new { x.Id, x.CostomerName }).ToListAsync();

            foreach (var item in carAbnormalList)
            {
                var motorCadeInfo = motorCadeInfoList.Where(x => x.Id == item.MotorCadeInfoId).FirstOrDefault();
                if (motorCadeInfo != null)
                {
                    var xJUser = xJUserList.Where(x => x.Id == motorCadeInfo.XJUserId).FirstOrDefault();
                    MaintainDataDto maintainDataDto = new();
                    if (xJUser != null)
                    {
                        maintainDataDto.CostomerName = xJUser.CostomerName;
                    }
                    maintainDataDtoList.Add(maintainDataDto);
                }
            }

            maintainDataDtoList = maintainDataDtoList.GroupBy(x => x.CostomerName).Select(x => x.First()).ToList();

            return maintainDataDtoList;

        }

        /// <summary>
        /// 添加维护单-异常车牌号对应联系人的联系电话
        /// </summary>
        /// <param name="carNumStr">车牌号字符串</param>
        /// <param name="thisContact">本次联系人</param>
        /// <returns></returns>
        public async Task<string> GetThisDriverTel(string carNumStr, string thisContact)
        {
            var queryList_CarAbnormal = await _context.CarAbnormal.Where(item => !item.IsDeleted && item.CarNum == carNumStr).FirstOrDefaultAsync();

            List<MaintainDataDto> maintainDataDtoList = new();
            //电话号码
            var TelNumber = "";
            if (queryList_CarAbnormal == null)
            {
                //当手机为空时，返回空字符串即可。
                TelNumber = "";

            }
            else
            {
                var queryList__MotorCadeInfo = await _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == queryList_CarAbnormal.MotorCadeInfoId).FirstOrDefaultAsync();
                var queryList__XJUser = await _context.XJUser.Where(item => !item.IsDeleted && item.Id == queryList__MotorCadeInfo.XJUserId).FirstOrDefaultAsync();
                var queryList__CarInfo = await _context.CarInfo.Where(item => !item.IsDeleted && item.CarNum == queryList_CarAbnormal.CarNum).FirstOrDefaultAsync();

                //进行标识判断
                if (thisContact == "车队")
                {
                    if (queryList__MotorCadeInfo != null)
                    {
                        TelNumber = queryList__MotorCadeInfo.MotorCadeTel;
                    }
                }
                if (thisContact == "老板")
                {
                    if (queryList__XJUser != null)
                    {
                        TelNumber = queryList__XJUser.BossTel;
                    }
                }
                if (thisContact == "司机")
                {
                    if (queryList__CarInfo != null)
                    {
                        TelNumber = queryList__CarInfo.DriverTel;
                    }
                }
            }

            return TelNumber;
        }

        /// <summary>
        /// 添加维护单-该车辆是否已经存在维护单了
        /// </summary>
        /// <param name="isCarSum">车牌类型（单条、批量）</param>
        /// <param name="carNumStr">车牌号字符串</param>
        /// <returns></returns>
        public async Task<StatusDto> CarNumIsExistMainTainFormParams(string isCarSum, string carNumStr)
        {
            StatusDto dto = new() { Success = true };

            if (carNumStr.IsBlank())
            {
                return new StatusDto { Success = false, Message = "车牌号为空" };
            }

            String[] notString = { "挂", "中", "曼", "巴", "架", "号" };
            var carNumArray = isCarSum == "单条"
                                          ? new[] { carNumStr }
                                          : StringExtension.GetArraySubString(carNumStr, notString);

            // 判断是否存在重复车牌号数据
            var duplicateCarNums = carNumArray.GroupBy(i => i)
                                              .Where(g => g.Count() > 1)
                                              .Select(g => g.Key)
                                              .ToArray();
            if (duplicateCarNums.Any())
            {
                dto.Success = false;
                dto.Message = string.Join("，", duplicateCarNums) + "车牌号存在多个，请检查好车牌号再重新下单";
                return dto;
            }

            //校验是否已存在维护单
            var maintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum)).Select(x => x.CarNum).ToArrayAsync();
            if (maintainDataList.Any())
            {
                dto.Success = false;
                dto.Message = maintainDataList.Join(",") + "车辆已经存在维护单";
                return dto;
            }

            // 获取存在基础资料表中的车牌号
            var existingCarNums = await _context.BasicInformation
                                                .Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum))
                                                .Select(x => x.CarNum)
                                                .ToArrayAsync();

            // 找出carNumArray中不存在于基础资料表中的车牌号
            var nonExistingCarNums = carNumArray.Except(existingCarNums).ToArray();
            if (nonExistingCarNums.Any())
            {
                dto.Success = false;
                dto.Message = string.Join(",", nonExistingCarNums) + " 不存在基础资料，请检查车牌号是否正确";
                return dto;
            }

            return dto;
        }

        /// <summary>
        /// 添加维护单
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        public async Task<StatusDto> AddMainTainForm(ApiInstallFormFilters apiInstallFormFilters)
        {
            StatusDto statusDto = new();
            try
            {
                String[] notString = new String[] { "挂", "中", "曼", "巴", "架", "号" };

                var carNumArray = apiInstallFormFilters.IsCarSum == "单条"
                                         ? new[] { apiInstallFormFilters.CarNumStr }
                                         : StringExtension.GetArraySubString(apiInstallFormFilters.CarNumStr, notString);

                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && x.Id == apiInstallFormFilters.UserId).FirstOrDefaultAsync();
             
                List<MaintainDataEntity> list = new();
                foreach (var item in carNumArray)
                {
                    MaintainDataEntity maintainDataEntity = new()
                    {
                        Area = apiInstallFormFilters.Area,
                        CarNum = item,
                        Bussiness = apiInstallFormFilters.Bussiness,
                        CostomerName = apiInstallFormFilters.CustomerUnit,
                        thisDriverTel = apiInstallFormFilters.ThisDriverTel,
                        ThisContact = apiInstallFormFilters.ThisContact,
                        ThisContactName = apiInstallFormFilters.ThisContactName,
                        AbnormalType = apiInstallFormFilters.AbnormalType,
                        Remarks = apiInstallFormFilters.Remarks,
                        RecorderTime = DateTime.Now.ToString(),
                        AbnormalTime = DateTime.Now,
                        IsMaintain = "未安排",
                        DataSource = DataSourceType.DingTalk
                    };
                    maintainDataEntity.Init();

                    if (queryUsers != null)
                    {
                        maintainDataEntity.Creator = queryUsers.RealName;
                        maintainDataEntity.Recorder = queryUsers.RealName;
                    }

                    list.Add(maintainDataEntity);
                }

                await _context.MaintainData.AddRangeAsync(list);
                statusDto.Success = await _context.SaveChangesAsync() > 0;

                if (statusDto.Success)
                {
                    // 扫描维护单异常
                    try
                    {
                        await _abnormalPoolService.BatchScanMaintainNewAbnormalAsync(list);
                    }
                    catch (Exception ex)
                    {
                        log.Error("扫描维护单异常失败", ex);
                    }

                    string notificationType = "MaintainAdd";
                    var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                    if (config != null && config.Users != null && config.Users.Any())
                    {
                        string xJAreaName = null;
                        if (!string.IsNullOrWhiteSpace(apiInstallFormFilters.Area))
                        {
                            var distArea = await _context.DistributionArea
                                .FirstOrDefaultAsync(x => !x.IsDeleted && apiInstallFormFilters.Area.Contains(x.AreaName));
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
                                    .Replace("{Bussiness}", apiInstallFormFilters.Bussiness ?? "")
                                    .Replace("{Costomerunit}", apiInstallFormFilters.CustomerUnit ?? "")
                                    .Replace("{Area}", apiInstallFormFilters.Area ?? "");
                        await _notificationConfigService.SendNotificationByMessageAsync(config, message);
                    }
                }
            }
            catch (Exception e)
            {
                statusDto.Success = false;
                statusDto.Message = e.Message;
            }

            return statusDto;
        }

        /// <summary>
        /// 添加常规任务
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        public async Task<bool> AddRoutineTask(ApiInstallFormFilters apiInstallFormFilters)
        {
            var queryRoutineTask = await _context.RoutineTask.Where(x => !x.IsDeleted && x.Id == apiInstallFormFilters.Id).FirstOrDefaultAsync();

            if (queryRoutineTask == null) //防止重复点击多次导致添加多个单
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && x.Id == apiInstallFormFilters.UserId).FirstOrDefaultAsync();
                RoutineTaskEntity routineTaskEntity = new();
                routineTaskEntity.Init();
                routineTaskEntity.Id = apiInstallFormFilters.Id;
                routineTaskEntity.Ordertime = routineTaskEntity.CreateDateTime;
                if (queryUsers != null)
                {
                    routineTaskEntity.Creator = queryUsers.RealName;
                    routineTaskEntity.OaOperator = queryUsers.RealName;
                }
                routineTaskEntity.Bussiness = apiInstallFormFilters.Business;//业务负责人
                routineTaskEntity.BusinessId = apiInstallFormFilters.BusinessId;//业务负责人
                routineTaskEntity.TaskType = apiInstallFormFilters.TaskType;
                routineTaskEntity.CostomerUnit = apiInstallFormFilters.CustomerUnit;
                routineTaskEntity.CostomerName = apiInstallFormFilters.CostomerName;
                routineTaskEntity.ContactTel = apiInstallFormFilters.ContactTel;
                routineTaskEntity.CostomerType = apiInstallFormFilters.CostomerType;
                routineTaskEntity.TaskDescribe = apiInstallFormFilters.TaskDescribe;
                routineTaskEntity.CustomerHandleState = "未处理";
                routineTaskEntity.FinanceHandleState = "未处理";
                _context.RoutineTask.Add(routineTaskEntity);
            }
            var boolFlag = await _context.SaveChangesAsync() > 0;

            if (boolFlag)
            {
                // 从配置中获取通知设置
                var config = await _notificationConfigService.GetByNotificationTypeAsync("RoutineTaskAdd");
                if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                {
                    await _notificationConfigService.SendNotificationError(config, "RoutineTaskAdd");
                }
                else
                {
                    var message = config.MessageTemplate?
                                .Replace("{Bussiness}", apiInstallFormFilters.Business ?? "")
                                .Replace("{TaskType}", apiInstallFormFilters.TaskType ?? "");
                    await _notificationConfigService.SendNotificationByMessageAsync(config, message);
                }
            }

            return boolFlag;
        }

        /// <summary>
        /// 查询安装单详情
        /// </summary>
        /// <param name="id">主键Id</param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetInstallFromDetails(string id)
        {
            AppInstallManageDto appInstallManageDto = new();
            if (!string.IsNullOrEmpty(id))
            {
                var installEntity = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id).ConfigureAwait(false);

                if (installEntity != null)
                {
                    appInstallManageDto.Bussiness = installEntity.Bussiness;
                    appInstallManageDto.Installedcount = GetInstalledJFSFWCAZCount(id);
                    appInstallManageDto.FinishDispatchQuantity = GetInstalledXTYNDistributeLeafletsCount(id);
                    appInstallManageDto.CostomerName = installEntity.CostomerName;
                    appInstallManageDto.ContactTel = installEntity.ContactTel;
                    appInstallManageDto.VehicleOwnerTel = installEntity.VehicleOwnerTel;
                    appInstallManageDto.CostomerType = installEntity.CostomerType;
                    appInstallManageDto.InstallLevelRegion = installEntity.InstallArea;
                    appInstallManageDto.InstallationMode = installEntity.InstallationMode;
                    appInstallManageDto.InstallationStandard = installEntity.InstallationStandard;
                    appInstallManageDto.PlannedInstallationTimeString = installEntity.PlannedInstallationTime?.ToString("yyyy-MM-dd");
                    appInstallManageDto.FirstServiceTimeString = installEntity.FirstServiceTime?.ToString("yyyy-MM-dd");
                    appInstallManageDto.PlanInstalledQuantity = installEntity.PlanInstalledQuantity;
                    appInstallManageDto.InstallFee = installEntity.InstallFee;
                    appInstallManageDto.ServiceFee = installEntity.ServiceFee;
                    appInstallManageDto.PaymentMode = installEntity.PaymentMode;
                    appInstallManageDto.CustomerPayment = installEntity.CustomerPayment;
                    appInstallManageDto.IsTakeProve = installEntity.IsTakeProve == true ? "是" : "否";
                    appInstallManageDto.IsTakeContract = installEntity.IsTakeContract == true ? "是" : "否";
                    appInstallManageDto.IsNeedTurnTheNet = installEntity.IsNeedTurnTheNet == true ? "是" : "否";
                    appInstallManageDto.IsCollectFreightInfo = installEntity.IsCollectFreightInfo == true ? "是" : "否";
                    appInstallManageDto.YNTechnologyScene = installEntity.YNTechnologyScene == true ? "是" : "否";
                    appInstallManageDto.SiteRequirements = installEntity.SiteRequirements;
                    appInstallManageDto.OnThePlatform = installEntity.OnThePlatform;
                    appInstallManageDto.NewAndOldCostomer = installEntity.NewAndOldCostomer;
                    appInstallManageDto.PlatformName = installEntity.PlatformName;
                    appInstallManageDto.PlatformRequirement = installEntity.PlatformRequirement;
                    appInstallManageDto.YNCKStockUp = installEntity.YNCKStockUp == true ? "是" : "否";
                    appInstallManageDto.IsStock = installEntity.IsStock;
                    appInstallManageDto.OaOperator = installEntity.OaOperator;
                    appInstallManageDto.Ordertimestring = installEntity.Ordertime?.ToString("yyyy-MM-dd");
                    appInstallManageDto.CarType = installEntity.CarType;
                    appInstallManageDto.VehicleContact = installEntity.VehicleContact;
                    appInstallManageDto.InstallAddress = installEntity.InstallAddress;
                    appInstallManageDto.ServiceFeeUnit = installEntity.ServiceFeeUnit;
                    appInstallManageDto.CollectingAmount = installEntity.CollectingAmount.ToString();
                    appInstallManageDto.Attention = installEntity.Attention;
                    appInstallManageDto.AmountRemarks = installEntity.AmountRemarks;
                    appInstallManageDto.NewAccount = installEntity.NewAccount;
                    appInstallManageDto.SubjectionMotorcade = installEntity.SubjectionMotorcade;
                    appInstallManageDto.Costomerunit = installEntity.Costomerunit;
                    appInstallManageDto.PTRemarks = installEntity.PTRemarks;
                    if(appInstallManageDto.NewAndOldCostomer == "新客户")
                    {
                        appInstallManageDto.ChebaiRoadAccountNumber = installEntity.NewAccount;
                    }
                    if (appInstallManageDto.NewAndOldCostomer == "老客户")
                    {
                        appInstallManageDto.ChebaiRoadAccountNumber = installEntity.JoinAccount;
                    }

                    //查询出设备的信息
                    var partsList = await _context.parts.Where(x => !x.IsDeleted && x.InstallID == id).ToListAsync();
                    GetEquipmentMessage(appInstallManageDto, partsList);
                    
                    //查询出车辆的信息
                    var cKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == id).ToListAsync();
                    GetCarMessage(appInstallManageDto, cKSIMInfoList);
                }
            }

            return appInstallManageDto;
        }

        /// <summary>
        /// 查询设备信息
        /// <param name="id">安装主表ID</param>
        /// <param name="appInstallManageDto">安装管理Dto</param>
        /// <param name="partsList">常规配件存放表集合</param>
        /// </summary>
        private static void GetEquipmentMessage(AppInstallManageDto appInstallManageDto, List<partsEntity> partsList)
        {

            foreach (var item in partsList)
            {
                if (item.PartsType == "设备")
                {
                    if (string.IsNullOrEmpty(appInstallManageDto.EquipmentShowStr))
                    {
                        appInstallManageDto.EquipmentShowStr = item.PartsName + "*" + item.PartsNum;
                        appInstallManageDto.EquipmentNameStr = item.PartsName;
                        appInstallManageDto.EquipmentNumStr = item.PartsNum;

                    }
                    else
                    {
                        appInstallManageDto.EquipmentShowStr = appInstallManageDto.EquipmentShowStr + ",\n" + item.PartsName + "*" + item.PartsNum;
                        appInstallManageDto.EquipmentNameStr = appInstallManageDto.EquipmentNameStr + "," + item.PartsName;
                        appInstallManageDto.EquipmentNumStr = appInstallManageDto.EquipmentNameStr + "," + item.PartsNum;
                    }
                }
                else if (item.PartsType == "常规配件")
                {
                    if (string.IsNullOrEmpty(appInstallManageDto.RoutineFittingsShowStr))
                    {
                        appInstallManageDto.RoutineFittingsShowStr = item.PartsName + "*" + item.PartsNum;
                        appInstallManageDto.RoutineFittingsNameStr = item.PartsName;
                        appInstallManageDto.RoutineFittingsNumStr = item.PartsNum;
                    }
                    else
                    {
                        appInstallManageDto.RoutineFittingsShowStr = appInstallManageDto.RoutineFittingsShowStr + ",\n" + item.PartsName + "*" + item.PartsNum;
                        appInstallManageDto.RoutineFittingsNameStr = appInstallManageDto.RoutineFittingsNameStr + "," + item.PartsName;
                        appInstallManageDto.RoutineFittingsNumStr = appInstallManageDto.RoutineFittingsNumStr + "," + item.PartsNum;
                    }
                }
                else if (item.PartsType == "摄像头配件")
                {
                    if (string.IsNullOrEmpty(appInstallManageDto.CameraFittingsShowStr))
                    {
                        appInstallManageDto.CameraFittingsShowStr = item.PartsName + "*" + item.PartsNum;
                        appInstallManageDto.CameraFittingsNameStr = item.PartsName;
                        appInstallManageDto.CameraFittingsNumStr = item.PartsNum;
                    }
                    else
                    {
                        appInstallManageDto.CameraFittingsShowStr = appInstallManageDto.CameraFittingsShowStr + ",\n" + item.PartsName + "*" + item.PartsNum;
                        appInstallManageDto.CameraFittingsNameStr = appInstallManageDto.CameraFittingsNameStr + "," + item.PartsName;
                        appInstallManageDto.CameraFittingsNumStr = appInstallManageDto.CameraFittingsNumStr + "," + item.PartsNum;
                    }
                }
                else if (item.PartsType == "存储配件")
                {
                    if (string.IsNullOrEmpty(appInstallManageDto.StorageFittingsShowStr))
                    {
                        appInstallManageDto.StorageFittingsShowStr = item.PartsName + "*" + item.PartsNum;
                        appInstallManageDto.StorageFittingsNameStr = item.PartsName;
                        appInstallManageDto.StorageFittingsNumStr = item.PartsNum;
                    }
                    else
                    {
                        appInstallManageDto.StorageFittingsShowStr = appInstallManageDto.StorageFittingsShowStr + ",\n" + item.PartsName + "*" + item.PartsNum;
                        appInstallManageDto.StorageFittingsNameStr = appInstallManageDto.StorageFittingsNameStr + "," + item.PartsName;
                        appInstallManageDto.StorageFittingsNumStr = appInstallManageDto.StorageFittingsNumStr + "," + item.PartsNum;
                    }
                }
            }
        }

        /// <summary>
        /// 查询车辆信息
        /// <param name="appInstallManageDto">安装管理Dto</param>
        /// <param name="cKSIMInfoList">仓库sim卡表集合</param>
        /// </summary>
        private static void GetCarMessage(AppInstallManageDto appInstallManageDto, List<CKSIMInfoEntity> cKSIMInfoList)
        {
            var num = 1;
            foreach (var item in cKSIMInfoList)
            {

                var cKSIMInfoId = item.Id;
                var usedCar = item.UsedCar ?? "空";
                var carNum = item.CarNum ?? "空";
                var ownerPhone = item.OwnerPhone ?? "空";
                var frameNumber = item.FrameNumber ?? "空";
                var equipmentID = item.EquipmentID ?? "空";
                var carInfoISComplete = item.CarInfoISComplete == true ? "是" : "否";
                var zLSFBQ = item.ZLSFBQ == true ? "是" : "否";
                if (string.IsNullOrEmpty(appInstallManageDto.CarMessageStr))
                {
                    appInstallManageDto.CarMessageStr = "序号：" + num + "\n" + "旧车牌：" + usedCar + "\n" + "车牌：" + carNum
                                                        + "\n" + "车主认证电话号码：" + ownerPhone + "\n" + "车架号：" + frameNumber
                                                        + "\n" + "设备ID：" + equipmentID + "\n" + "车辆资料是否齐全：" + carInfoISComplete
                                                        + "\n" + "货运资料是否备齐：" + zLSFBQ;
                    appInstallManageDto.CKSIMInfoId = cKSIMInfoId;
                    appInstallManageDto.UsedCarStr = usedCar;
                    appInstallManageDto.CarNumStr = carNum;
                    appInstallManageDto.OwnerPhoneStr = ownerPhone;
                    appInstallManageDto.FrameNumBerStr = frameNumber;
                    appInstallManageDto.EquipmentIdStr = equipmentID;
                    appInstallManageDto.CarInfoiscompleteStr = carInfoISComplete;
                    appInstallManageDto.ZlsfbqStr = zLSFBQ;
                }
                else
                {
                    appInstallManageDto.CarMessageStr = appInstallManageDto.CarMessageStr
                                                        + "\n" + "序号：" + num + "\n" + "旧车牌：" + usedCar + "\n" + "车牌：" + carNum
                                                        + "\n" + "车主认证电话号码：" + ownerPhone + "\n" + "车架号：" + frameNumber
                                                        + "\n" + "设备ID：" + equipmentID + "\n" + "车辆资料是否齐全：" + carInfoISComplete
                                                        + "\n" + "货运资料是否备齐：" + zLSFBQ;

                    appInstallManageDto.CKSIMInfoId = appInstallManageDto.CKSIMInfoId + "," + cKSIMInfoId;
                    appInstallManageDto.UsedCarStr = appInstallManageDto.UsedCarStr + "," + usedCar;
                    appInstallManageDto.CarNumStr = appInstallManageDto.CarNumStr + "," + carNum;
                    appInstallManageDto.OwnerPhoneStr = appInstallManageDto.OwnerPhoneStr + "," + ownerPhone;
                    appInstallManageDto.FrameNumBerStr = appInstallManageDto.FrameNumBerStr + "," + frameNumber;
                    appInstallManageDto.EquipmentIdStr = appInstallManageDto.EquipmentIdStr + "," + equipmentID;
                    appInstallManageDto.CarInfoiscompleteStr = appInstallManageDto.CarInfoiscompleteStr + "," + carInfoISComplete;
                    appInstallManageDto.ZlsfbqStr = appInstallManageDto.ZlsfbqStr + "," + zLSFBQ;
                }
                num++;
            }
        }

        /// <summary>
        /// 根据安装主表ID，获取已安装数量
        /// </summary>
        /// <param name="id">安装主表ID</param>
        /// <returns></returns>
        private string GetInstalledJFSFWCAZCount(string id)
        {
            int InstallCount = 0; //已安装数
            var entities = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == id).ToList();
            if (null != entities && entities.Count > 0)
            {
                InstallCount = entities.Where(a => a.JFSFWCAZ == "已完成").Count();
            }
            return InstallCount.ToString();
        }

        /// <summary>
        /// 根据安装主表ID，获取已派单数量
        /// </summary>
        /// <param name="id">安装主表ID</param>
        /// <returns></returns>
        private string GetInstalledXTYNDistributeLeafletsCount(string id)
        {
            int InstallCount = 0; //已安装数
            var entities = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == id).ToList();
            if (null != entities && entities.Count > 0)
            {
                InstallCount = entities.Where(a => a.XTYNDistributeLeaflets == "是").Count();
            }
            return InstallCount.ToString();
        }


        /// <summary>
        /// 查询安装车辆详情
        /// </summary>
        /// <param name="id">主键Id</param>
        /// <param name="carNumStr">车牌号字符串</param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetInstallCarDetails(string id, string carNumStr)
        {
            AppInstallManageDto appInstallManageDto = new();

            if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(carNumStr))
            {
                var queryInstall = await _context.Install.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                var queryCKSIMInfo = await _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == id && x.CarNum == carNumStr).FirstOrDefaultAsync();
                if (queryInstall != null)
                {
                    appInstallManageDto.Bussiness = queryInstall.Bussiness;
                }
                if (queryCKSIMInfo != null)
                {
                    appInstallManageDto.EquipmentId = queryCKSIMInfo.EquipmentID;
                    appInstallManageDto.SimNumber = queryCKSIMInfo.SimNumber;
                    appInstallManageDto.FrameNumber = queryCKSIMInfo.FrameNumber;
                    appInstallManageDto.YNPlatformNameHY = queryCKSIMInfo.YNPlatformNameHY == true ? "是" : "否";
                    appInstallManageDto.ZLSFBQ = queryCKSIMInfo.ZLSFBQ == true ? "是" : "否";
                    appInstallManageDto.XMPerson = queryCKSIMInfo.XMPerson;
                    appInstallManageDto.XTYNDistributeLeaflets = queryCKSIMInfo.XTYNDistributeLeaflets;
                    appInstallManageDto.PdCoordinate = queryCKSIMInfo.PdCoordinate;
                    appInstallManageDto.XTDistributeLeafletsTimeStr = queryCKSIMInfo.XTDistributeLeafletsTime?.ToString("yyyy-MM-dd");
                    appInstallManageDto.InstallLevelRegion = queryCKSIMInfo.installLevelRegion;
                    appInstallManageDto.InstallLevel = queryCKSIMInfo.installLevel;
                    appInstallManageDto.InstallTimeStr = queryCKSIMInfo.installTime?.ToString("yyyy-MM-dd");
                    appInstallManageDto.InstallersPeople = queryCKSIMInfo.InstallersPeople;
                    appInstallManageDto.JSYNComplete = queryCKSIMInfo.JSYNComplete;
                    appInstallManageDto.JFSFWCAZ = queryCKSIMInfo.JFSFWCAZ;
                    appInstallManageDto.JFCompleteTimeStr = queryCKSIMInfo.JFCompleteTime?.ToString("yyyy-MM-dd");
                    appInstallManageDto.XTYNExamine = queryCKSIMInfo.XTYNExamine;
                    appInstallManageDto.ShCoordinate = queryCKSIMInfo.ShCoordinate;
                    appInstallManageDto.ShCompleteTimeStr = queryCKSIMInfo.ShCompleteTime?.ToString("yyyy-MM-dd");
                }
            }
            return appInstallManageDto;
        }

        /// <summary>
        /// 更新安装单-获取字典列表(包括旧设备列表数量)
        /// </summary>
        /// <param name="typeGroupName">字典名称</param>
        /// <param name="id">安装id</param>
        /// 正常查询字典列表，当配件表里存在数据时将数量带出来，没有数据就默认该设备数量为零
        /// <returns></returns>
        public async Task<List<AppInstallManageDto>> Search(string typeGroupName, string id)
        {

            List<AppInstallManageDto> appInstallManageDtoList = new();

            var queryTypeGroupEntity = await _context.TypeGroup.Where(item => !item.IsDeleted && item.TypeGroupName == typeGroupName).OrderByDescending(x => x.CreateDateTime).FirstOrDefaultAsync();

            var queryTypeEntityList = await _context.Type.Where(x => !x.IsDeleted && x.TypeGroupId.Contains(queryTypeGroupEntity.Id)).ToListAsync();

            if (!string.IsNullOrEmpty(id))
            {
                var queryPartsList = await _context.parts.Where(x => !x.IsDeleted && x.InstallID == id).ToListAsync();

                if (typeGroupName == "设备名称")
                {
                    queryPartsList = queryPartsList.Where(x => x.PartsType == "设备").ToList();
                }
                else if (typeGroupName == "安装任务--常规配件")
                {
                    queryPartsList = queryPartsList.Where(x => x.PartsType == "常规配件").ToList();
                }
                else if (typeGroupName == "安装任务--摄像头配件")
                {
                    queryPartsList = queryPartsList.Where(x => x.PartsType == "摄像头配件").ToList();
                }
                else if (typeGroupName == "安装任务--存储配件")
                {
                    queryPartsList = queryPartsList.Where(x => x.PartsType == "存储配件").ToList();
                }

                foreach (var item in queryTypeEntityList)
                {
                    var queryParts = queryPartsList.Where(x => x.PartsName == item.TypeName).FirstOrDefault();

                    AppInstallManageDto appInstallManageDto = new();
                    appInstallManageDto.TypeName = item.TypeName;
                    appInstallManageDto.TypeNum = "0";

                    if (queryParts != null)
                    {
                        appInstallManageDto.TypeNum = queryParts.PartsNum;
                    }

                    appInstallManageDtoList.Add(appInstallManageDto);
                }
            }

            return appInstallManageDtoList;
        }

        /// <summary>
        /// 更新安装单-获取上次入账车辆列表
        /// </summary>
        /// <param name="id">安装id</param>
        /// <returns></returns>
        public async Task<List<AppInstallManageDto>> GetOldCarMessageList(string id)
        {
            List<AppInstallManageDto> appInstallManageDtoList = new();

            if (!string.IsNullOrEmpty(id))
            {
                //查询出车辆的信息
                var queryCKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == id).ToListAsync();

                foreach (var item in queryCKSIMInfoList)
                {
                    AppInstallManageDto appInstallManageDto = new();
                    appInstallManageDto.CKSIMInfoId = item.Id;
                    appInstallManageDto.UsedCarStr = item.UsedCar;
                    appInstallManageDto.CarNumStr = item.CarNum;
                    appInstallManageDto.OwnerPhoneStr = item.OwnerPhone;
                    appInstallManageDto.FrameNumBerStr = item.FrameNumber;
                    appInstallManageDto.EquipmentIdStr = item.EquipmentID;
                    appInstallManageDto.CarInfoiscompleteStr = item.CarInfoISComplete == true ? "是" : "否";
                    appInstallManageDto.ZlsfbqStr = item.ZLSFBQ == true ? "是" : "否";

                    appInstallManageDtoList.Add(appInstallManageDto);
                }
            }

            return appInstallManageDtoList;
        }

        /// <summary>
        /// 查询维护单详情
        /// </summary>
        /// <param name="id">维护id</param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetMaintenanceFromDetails(string id)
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
                }
            }

            return appInstallManageDto;
        }

        /// <summary>
        /// 查询常规单详情
        /// </summary>
        /// <param name="id">维护id</param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetRoutineFromDetails(string id)
        {
            AppInstallManageDto appInstallManageDto = new();

            if (!string.IsNullOrEmpty(id))
            {
                var queryRoutineTask = await _context.RoutineTask.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (queryRoutineTask != null)
                {
                    appInstallManageDto.OaOperator = queryRoutineTask.OaOperator;
                    appInstallManageDto.Ordertimestring = queryRoutineTask.Ordertime.ToString("yyyy-MM-dd");
                    appInstallManageDto.TaskType = queryRoutineTask.TaskType;
                    appInstallManageDto.Bussiness = queryRoutineTask.Bussiness;
                    appInstallManageDto.CostomerUnit = queryRoutineTask.CostomerUnit;
                    appInstallManageDto.CostomerName = queryRoutineTask.CostomerName;
                    appInstallManageDto.CostomerType = queryRoutineTask.CostomerType;
                    appInstallManageDto.ContactTel = queryRoutineTask.ContactTel;
                    appInstallManageDto.TaskDescribe = queryRoutineTask.TaskDescribe;
                    appInstallManageDto.CustomerHandleState = queryRoutineTask.CustomerHandleState;
                    appInstallManageDto.CostomerFollowSituation = queryRoutineTask.CostomerFollowSituation;
                }
            }

            return appInstallManageDto;
        }

        /// <summary>
        /// 更新维护单
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        public async Task<bool> EditMainTainForm(ApiInstallFormFilters apiInstallFormFilters)
        {
            var queryMaintainData = await _context.MaintainData.Where(x => !x.IsDeleted && x.Id == apiInstallFormFilters.Id).FirstOrDefaultAsync();

            if (queryMaintainData != null)
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && x.Id == apiInstallFormFilters.UserId).FirstOrDefaultAsync();
                queryMaintainData.Id = apiInstallFormFilters.Id;
                if (queryUsers != null)
                {
                    queryMaintainData.Updater = queryUsers.RealName;
                }
                queryMaintainData.UpdateTime = DateTime.Now;
                queryMaintainData.Area = apiInstallFormFilters.Area;
                queryMaintainData.thisDriverTel = apiInstallFormFilters.ThisDriverTel;
                queryMaintainData.ThisContact = apiInstallFormFilters.ThisContact;
                queryMaintainData.ThisContactName = apiInstallFormFilters.ThisContactName;
                queryMaintainData.AbnormalType = apiInstallFormFilters.AbnormalType;
                queryMaintainData.Remarks = apiInstallFormFilters.Remarks;
                queryMaintainData.RecorderTime = DateTime.Now.ToString();
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 编辑安装单
        /// </summary>
        /// <param name="apiInstallFormFilters">API数据</param>
        /// <returns></returns>
        public async Task<bool> EditInstallForm(ApiInstallFormFilters apiInstallFormFilters)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                var installEntity = await EditInstallEntity(apiInstallFormFilters);
                if (installEntity.Id != null)
                {
                    var queryPartsEntityList = await _context.parts.Where(x => !x.IsDeleted && x.InstallID == installEntity.Id).ToListAsync();

                    if (apiInstallFormFilters.EquipmentNameStr.IsNotBlank() && apiInstallFormFilters.EquipmentNumStr.IsNotBlank())
                    {
                        var nameStrArray = apiInstallFormFilters.EquipmentNameStr.Split(",");
                        var numStrArray = apiInstallFormFilters.EquipmentNumStr.Split(",");
                        EditPartsEntity(queryPartsEntityList, installEntity, "设备", nameStrArray, numStrArray);
                    }
                    else//前端传过来的设备字符为空时将配件表中该安装单的设备删除
                    {
                        var entities =await _context.parts.Where(x => !x.IsDeleted && x.InstallID == installEntity.Id && x.PartsType == "设备").ToListAsync();
                        if (entities.Count > 0)
                        {
                            entities.ForEach(item => item.IsDeleted = true);
                        }
                    }

                    if (apiInstallFormFilters.RoutineFittingsNameStr.IsNotBlank() && apiInstallFormFilters.RoutineFittingsNumStr.IsNotBlank())
                    {
                        var nameStrArray = apiInstallFormFilters.RoutineFittingsNameStr.Split(",");
                        var numStrArray = apiInstallFormFilters.RoutineFittingsNumStr.Split(",");
                        EditPartsEntity(queryPartsEntityList, installEntity, "常规配件", nameStrArray, numStrArray);
                    }
                    else//前端传过来的常规配件字符为空时将配件表中该安装单的常规配件删除
                    {
                        var entities =await _context.parts.Where(x => !x.IsDeleted && x.InstallID == installEntity.Id && x.PartsType == "常规配件").ToListAsync();
                        if (entities.Count >0)
                        {
                            entities.ForEach(item => item.IsDeleted = true);
                        }
                    }

                    if (apiInstallFormFilters.CameraFittingsNameStr.IsNotBlank() && apiInstallFormFilters.CameraFittingsNumStr.IsNotBlank())
                    {
                        var nameStrArray = apiInstallFormFilters.CameraFittingsNameStr.Split(",");
                        var numStrArray = apiInstallFormFilters.CameraFittingsNumStr.Split(",");
                        EditPartsEntity(queryPartsEntityList, installEntity, "摄像头配件", nameStrArray, numStrArray);
                    }
                    else//前端传过来的摄像头配件字符为空时将配件表中该安装单的摄像头配件删除
                    {
                        var entities =await _context.parts.Where(x => !x.IsDeleted && x.InstallID == installEntity.Id && x.PartsType == "摄像头配件").ToListAsync();
                        if (entities.Count > 0)
                        {
                            entities.ForEach(item => item.IsDeleted = true);
                        }
                    }

                    if (apiInstallFormFilters.StorageFittingsNameStr.IsNotBlank() && apiInstallFormFilters.StorageFittingsNumStr.IsNotBlank())
                    {
                        var nameStrArray = apiInstallFormFilters.StorageFittingsNameStr.Split(",");
                        var numStrArray = apiInstallFormFilters.StorageFittingsNumStr.Split(",");
                        EditPartsEntity(queryPartsEntityList, installEntity, "存储配件", nameStrArray, numStrArray);
                    }
                    else//前端传过来的存储配件字符为空时将配件表中该安装单的存储配件删除
                    {
                        var entities =await _context.parts.Where(x => !x.IsDeleted && x.InstallID == installEntity.Id && x.PartsType == "存储配件").ToListAsync();
                        if (entities.Count > 0)
                        {
                            entities.ForEach(item => item.IsDeleted = true);
                        }
                    }

                    await EditCKSIMInfo(apiInstallFormFilters, installEntity);
                }
                transaction.Commit();
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 编辑安装单-更新安装单数据
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        private async Task<InstallEntity> EditInstallEntity(ApiInstallFormFilters api)
        {
            var installEntity = await _context.Install.Where(x => x.Id == api.Id && !x.IsDeleted).FirstOrDefaultAsync();
            if (installEntity != null)
            {
                var queryUsers = await _context.Users.Where(x => x.Id == api.UserId).FirstOrDefaultAsync();
                string usersName = "";
                if (queryUsers != null)
                {
                    usersName = queryUsers.RealName;
                }

                installEntity.CostomerName = api.CostomerName;
                installEntity.ContactTel = api.ContactTel;
                installEntity.VehicleOwnerTel = api.VehicleOwnerTel;
                installEntity.InstallArea = api.InstallArea;
                installEntity.InstallAddress = api.InstallAddress;
                installEntity.CostomerType = api.CostomerType;
                installEntity.InstallationMode = api.InstallAtionMode;
                installEntity.InstallationStandard = api.InstallAtionStandard;
                installEntity.SiteRequirements = api.SiteRequireMents;
                installEntity.CustomerPayment = api.CustomerPayment;
                if (!string.IsNullOrEmpty(api.CollectingAmount) && !string.IsNullOrEmpty(api.CollectingAmount))
                {
                    installEntity.CollectingAmount = Convert.ToDecimal(api.CollectingAmount);
                }
                installEntity.IsTakeProve = api.IsTakeProve == "是";
                installEntity.IsTakeContract = api.IsTakeContract == "是";
                installEntity.IsNeedTurnTheNet = api.IsNeedTurnThenet == "是";
                installEntity.IsCollectFreightInfo = api.IsCollectFreightInfo == "是";
                installEntity.PlannedInstallationTime = Convert.ToDateTime(api.PlannedInstallAtionTime);
                installEntity.PlanInstalledQuantity = Convert.ToInt32(api.PlanInstalledQuantity);
                installEntity.Attention = api.Attention;
                installEntity.OnThePlatform = api.OnthePlatform;
                installEntity.ServiceFee = Convert.ToDecimal(api.ServiceFee);
                installEntity.ServiceFeeUnit = api.ServiceFeeUnit;
                installEntity.PaymentMode = api.PayMentMode;
                installEntity.InstallFee = Convert.ToDecimal(api.InstallFee);
                installEntity.YNTechnologyScene = api.YnTechnologyScene == "是";
                installEntity.YNCKStockUp = api.YnckStockUp == "是";
                installEntity.Updater = usersName;
                installEntity.UpdateTime = DateTime.Now;
                installEntity.AmountRemarks = api.AmountRemarks;
                installEntity.FirstServiceTime = api.FirstServiceTime.IsNotBlank() ? Convert.ToDateTime(api.FirstServiceTime) : null;

                var area = await _context.DistributionArea.FirstOrDefaultAsync(x => x.AreaName == installEntity.InstallArea);
                if (area != null)
                {
                    installEntity.xJAreaName = area.XJAreaName;
                }

                //是否上平台
                if (installEntity.OnThePlatform == "是")
                {
                    installEntity.NewAndOldCostomer = api.NewAndOldCostomer;
                    installEntity.NewAccount = api.NewAccount;
                    installEntity.SubjectionMotorcade = api.SubjectionMotoRcade;
                    installEntity.VehicleContact = api.VehicleContact;
                    installEntity.PlatformName = api.PlatFormName;
                    installEntity.PlatformRequirement = api.PlatformRequirement;
                }
            }
            return installEntity;
        }

        /// <summary>
        /// 编辑安装单-编辑新装单的配件
        /// </summary>
        /// <param name="queryPartsEntityList">仓库配件表集合</param>
        /// <param name="partsType">配件类型</param>
        /// <param name="nameStrArray">配件名字数组</param>
        /// <param name="numStrArray">配件数量数组</param>
        /// 逻辑思维：
        /// 1.前端跟数据库都存在的则更新
        /// 2.前端存在，数据库不存在的则添加
        /// 3.前端不存在，数据库存在的则删除
        /// 例：前端传过来5个设备，数据库存在5个中的3个，有一个不存在前端传过来的值中，则更新三条数据，删除一条数据，添加两条数据
        /// <returns></returns>
        private void EditPartsEntity(List<partsEntity> queryPartsEntityList, InstallEntity installEntity, string partsType, string[] nameStrArray, string[] numStrArray)
        {

            var partsEntityList = queryPartsEntityList.Where(x => x.PartsType == partsType).ToList();

            //首先将数据库存在的，前端不存在的数据删掉（业务在前端将该设备清除）
            var deletePartsEntityList = partsEntityList.Where(x => !nameStrArray.Contains(x.PartsName)).ToList();
            if (deletePartsEntityList.Count > 0) {
                deletePartsEntityList.ForEach(item => item.IsDeleted = true);
                _context.parts.UpdateRange(deletePartsEntityList);
            }

            //需要添加设备的数量  == 前端传过来的数组 减去 数据库里存在前端传过来数组里的设备数据长度
            //例如：前端传过来5个设备，数据库存在该5个中的3个那么要添加的设备数量就为2
            var addNum = nameStrArray.Length - queryPartsEntityList.Where(x => nameStrArray.Contains(x.PartsName)).ToList().Count;

            //存放需要添加的设备名称跟设备数量数组
            string[] addNameStrArray = new string[addNum];
            string[] addNumStrArray = new string[addNum];
            var num = 0;

            List<partsEntity> updetaPartsEntityList = new();
            for (var i = 0; i < nameStrArray.Length; i++)
            {
                var updataPartsEntity = queryPartsEntityList.Where(x => x.PartsName == nameStrArray[i]).FirstOrDefault();
                //将数据库，前端都存在并且数量改变的数据进行更新数据
                if (updataPartsEntity != null && updataPartsEntity.PartsNum != numStrArray[i])
                {
                    updataPartsEntity.Updater = installEntity.Updater;
                    updataPartsEntity.UpdateTime = DateTime.Now;
                    updataPartsEntity.PartsNum = numStrArray[i];

                    updetaPartsEntityList.Add(updataPartsEntity);
                }
                //将数据库不存在，前端存在的数据进行添加
                else if (addNum > 0 && updataPartsEntity == null)
                {
                    addNameStrArray[num] = nameStrArray[i];
                    addNumStrArray[num] = numStrArray[i];
                    num++;
                }
            }
            _context.parts.UpdateRange(updetaPartsEntityList);

            AddPartsEntity(installEntity, partsType, addNameStrArray, addNumStrArray);
        }

        /// <summary>
        /// 编辑安装单-更新CKSIMInfo表数据
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <param name="installEntity">新装单数据</param>
        /// 逻辑：
        /// 判断前端传过来的数据里cKSIMInfoId是否为空
        /// cKSIMInfoId为空就说明该条数据是在全端添加的，这时候要将该条数据添加到cKSIMInfo表中
        /// cKSIMInfoId不为空时说明该条数据是存在数据库的，但在前端进行了编辑操作，所以要将该条cKSIMInfo数据进行更新
        /// 查询出该表安装单下cKSIMInfo数据里不存在前端传过来的cKSIMInfoId，这些数据是业务在前端进行删除的数据，所以要进行删除
        /// <returns></returns>
        private async Task EditCKSIMInfo(ApiInstallFormFilters api, InstallEntity installEntity)
        {
            var cKSIMInfoIdArray = api.CKSIMInfoIdStr?.Split(",");
            var usedCarArray = api.UsedCarStr?.Split(",");
            var carNumArray = api.CarNumStr?.Split(",");
            var ownerPhoneArray = api.OwnerPhoneStr?.Split(",");
            var frameNumBerArray = api.FrameNumBerStr?.Split(",");
            var equipmentIdArray = api.EquipmentIdStr?.Split(",");
            var carInfoiscompleteArray = api.CarInfoiscompleteStr?.Split(",");
            var zlsfbqArray = api.ZlsfbqStr?.Split(",");

            List<CKSIMInfoEntity> addCKSIMInfoEntityList = new(); //需要添加的CKSIMInfo表数据
            List<CKSIMInfoEntity> updateCKSIMInfoEntityList = new();//需要更新的CKSIMInfo表数据
            List<string> updateCKSIMInfoId = new();//需要更新的CKSIMInfo表数据的Id
            List<CKSIMInfoEntity> deleteCKSIMInfoEntityList = new();//需要删除的CKSIMInfo表数据

            //查看该安装单的CKSIMInfo表数据
            var queryCKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == installEntity.Id).ToListAsync();

            var max = usedCarArray == null ? 0 : usedCarArray.Length;

            for (var i = 0; i < max; i++)
            {
                if (cKSIMInfoIdArray[i] == "空")  // CKSIMInfo表id为空时说明这条数据是在前端新增的数据
                {
                    CKSIMInfoEntity cksiminfo = new();
                    cksiminfo.Init();
                    cksiminfo.Creator = installEntity.Updater;
                    cksiminfo.InstallID = installEntity.Id;
                    cksiminfo.UsedCar = usedCarArray[i] == "空" ? "" : usedCarArray[i];
                    cksiminfo.CarNum = carNumArray[i] == "空" ? "" : carNumArray[i];
                    cksiminfo.OwnerPhone = ownerPhoneArray[i] == "空" ? "" : ownerPhoneArray[i];
                    cksiminfo.FrameNumber = frameNumBerArray[i] == "空" ? "" : frameNumBerArray[i];
                    cksiminfo.EquipmentID = equipmentIdArray[i] == "空" ? "" : equipmentIdArray[i];
                    cksiminfo.CarInfoISComplete = carInfoiscompleteArray[i] == "是";
                    cksiminfo.ZLSFBQ = zlsfbqArray[i] == "是";
                    cksiminfo.JFSFWCAZ = "未完成";
                    cksiminfo.JSYNComplete = "未结单";
                    cksiminfo.XTYNExamine = GetXTYNExamine(api.OnthePlatform, api.YnTechnologyScene, carInfoiscompleteArray[i]);
                    cksiminfo.YNPlatform = "否";
                    cksiminfo.installLevel = "立即";
                    cksiminfo.installTime = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd HH:mm:ss"));
                    cksiminfo.DataSource = DataSourceType.DingTalk;

                    addCKSIMInfoEntityList.Add(cksiminfo);
                }
                else // CKSIMInfo表id不为空时说明这条数据是在存在数据库的，需要进行更新
                {
                    var updateCKSIMInfo = queryCKSIMInfoList.Where(x => x.Id == cKSIMInfoIdArray[i]).FirstOrDefault();
                    if (updateCKSIMInfo != null)
                    {
                        updateCKSIMInfo.Updater = installEntity.Updater;
                        updateCKSIMInfo.UpdateTime = DateTime.Now;
                        updateCKSIMInfo.UsedCar = usedCarArray[i] == "空" ? "" : usedCarArray[i];
                        updateCKSIMInfo.CarNum = carNumArray[i] == "空" ? "" : carNumArray[i];
                        updateCKSIMInfo.OwnerPhone = ownerPhoneArray[i] == "空" ? "" : ownerPhoneArray[i];
                        updateCKSIMInfo.FrameNumber = frameNumBerArray[i] == "空" ? "" : frameNumBerArray[i];
                        updateCKSIMInfo.EquipmentID = equipmentIdArray[i] == "空" ? "" : equipmentIdArray[i];
                        updateCKSIMInfo.CarInfoISComplete = carInfoiscompleteArray[i] == "是";
                        updateCKSIMInfo.ZLSFBQ = zlsfbqArray[i] == "是";
                        updateCKSIMInfo.XTYNExamine = GetXTYNExamine(api.OnthePlatform, api.YnTechnologyScene, carInfoiscompleteArray[i]);

                        updateCKSIMInfoEntityList.Add(updateCKSIMInfo);
                        updateCKSIMInfoId.Add(cKSIMInfoIdArray[i]);
                    }
                }
            }

            //查询存在库但不存在前端的数据，进行删除
            deleteCKSIMInfoEntityList = queryCKSIMInfoList.Where(x => !updateCKSIMInfoId.Contains(x.Id)).ToList();
            foreach (var item in deleteCKSIMInfoEntityList)
            {
                item.XTYNExamine = "未审核"; //用于将基础资料跟新装挂账的数据删除
                item.Updater = installEntity.Updater;
                item.UpdateTime = DateTime.Now;
                item.IsDeleted = true;
            }

            _context.CKSIMInfo.AddRange(addCKSIMInfoEntityList);
            _context.CKSIMInfo.UpdateRange(updateCKSIMInfoEntityList);
            _context.CKSIMInfo.UpdateRange(deleteCKSIMInfoEntityList);


            var customerInfo = await _context.CustomerArchives.FirstOrDefaultAsync(b => !b.IsDeleted && b.CustomerUnit == installEntity.Costomerunit);
            var userEntity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.RealName == installEntity.Bussiness); //获取业务负责人在用户表中的实体数据
            var departmentsEntityList = await _context.Departments.Where(x => !x.IsDeleted).ToListAsync();

            await IsAddBasicInformation(customerInfo, userEntity, departmentsEntityList, addCKSIMInfoEntityList, installEntity);
            await IsAddBasicInformation(customerInfo, userEntity, departmentsEntityList, updateCKSIMInfoEntityList, installEntity);
            await IsAddBasicInformation(customerInfo, userEntity, departmentsEntityList, deleteCKSIMInfoEntityList, installEntity);
        }

        /// <summary>
        /// 编辑安装单-判断是否要添加到基础资料
        /// </summary>
        /// <param name="customerInfo">客户档案数据</param>
        /// <param name="userEntity">用户表数据</param>
        /// <param name="departmentsEntityList">公司表数据</param>
        /// <param name="cKSIMInfoEntityList">cKSIMInfo表数据</param>
        /// <param name="installEntity">新装单数据</param>
        /// 对传进来的cKSIMInfo表数据进行协调是否审核的判断
        /// 已审核就将数据添加到基础资料跟新装挂账里(这个条件下如果基础资料跟新装挂账存在数据了则更新，不存在则是添加) 
        ///       基础资料的安装模式为移装时要将已经存在的新装挂账删除，不为移装时存在新装挂账数据则更新、不存在则添加
        /// 未审核的数据，查询基础资料跟新装挂账表是否存在数据，存在就将他删除（这里主要的数据是1，2）
        /// 1.业务员将原有符合已审核的条件更改为不符合，这时候要将基础资料跟新装挂账表存在的数据删掉
        /// 2.业务员在前端将原有的车辆数据删除，这时候也要将库里基础资料跟新装挂账表存在的数据删掉
        /// <returns></returns>
        private async Task IsAddBasicInformation(CustomerArchivesEntity customerInfo, UserEntity userEntity, List<DepartmentEntity> departmentsEntityList, List<CKSIMInfoEntity> cKSIMInfoEntityList, InstallEntity installEntity)
        {
            List<BasicInformationEntity> basicInformationEntityList = new();
            List<BasicInformationEntity> updateBasicInformationList = new();
            List<BasicInformationEntity> deleteBasicInformationList = new();
            List<InstallAccountEntity> installAccountEntityList = new();
            List<InstallAccountEntity> updateInstallAccountList = new();
            List<InstallAccountEntity> deleteInstallAccountList = new();

            var cKSIMInfoIdArray = cKSIMInfoEntityList.Select(x => x.Id).ToArray();
            var queryBasicInformationList = await _context.BasicInformation.OrderByDescending(u => u.InstallFee).Where(u => !u.IsDeleted && u.CostomerUnit == installEntity.Costomerunit && u.InstallId == installEntity.Id && cKSIMInfoIdArray.Contains(u.CKSIMInfoId)).ToListAsync();

            var basicInformationIdArray = queryBasicInformationList.Select(x => x.Id).ToArray();
            var queryInstallAccountList = await _context.InstallAccount.Where(x => basicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();

            foreach (var item in cKSIMInfoEntityList)
            {
                var queryBasicInformation = queryBasicInformationList.Where(x => x.CKSIMInfoId == item.Id).FirstOrDefault();

                if (item.XTYNExamine == "已审核" && queryBasicInformation == null)
                {
                    //安装模式是移装、平移、安装、对接+新安装、对接都进基础资料表
                    if (installEntity.InstallationMode == "移装" || installEntity.InstallationMode == "平移" || installEntity.InstallationMode == "安装" || installEntity.InstallationMode == "对接+新安装" || installEntity.InstallationMode == "对接")
                    {
                        var basicInformation = AddDateToBasicInformation(queryBasicInformationList, customerInfo, userEntity, departmentsEntityList, installEntity, item);
                        basicInformationEntityList.Add(basicInformation);
                        if (basicInformation.IsOnAccount)
                        {
                            var installAccount = AddDateToInstallAccount(basicInformation);
                            installAccountEntityList.Add(installAccount);
                        }
                    }
                }
                else if (item.XTYNExamine == "已审核" && queryBasicInformation != null)
                {
                    var editBasicInformation = GetEditBasicInformation(queryBasicInformation, item, installEntity);
                    updateBasicInformationList.Add(editBasicInformation);
                    var installAccount = queryInstallAccountList.Where(x => x.BasicInformationId == queryBasicInformation.Id).FirstOrDefault();
                    if (installAccount != null && editBasicInformation.IsOnAccount) //如果存在新装挂账数据，并且需要挂账，则将新装挂账的数据更新
                    {
                        var updateInstallAccount = GetEditInstallAccount(editBasicInformation, installAccount);

                        updateInstallAccountList.Add(updateInstallAccount);
                    }else if (installAccount != null && !editBasicInformation.IsOnAccount) //如果存在新装挂账数据，并且不需要挂账，则将新装挂账的数据删除
                    {
                        installAccount.Updater = installEntity.Updater;
                        installAccount.UpdateTime = DateTime.Now;
                        installAccount.IsDeleted = true;

                        deleteInstallAccountList.Add(installAccount);
                    }
                    else if(installAccount == null && editBasicInformation.IsOnAccount)//如果不存在新装挂账数据，但需要挂账，则新增一条新装挂账数据
                    {
                        var addInstallAccount = AddDateToInstallAccount(editBasicInformation);
                        installAccountEntityList.Add(addInstallAccount);
                    }
                }
                else if (item.XTYNExamine == "未审核" && queryBasicInformation != null) //未审核的状态的数据查询基础资料,新装挂账是否存在数据，存在数据则删除
                {

                    queryBasicInformation.Updater = installEntity.Updater;
                    queryBasicInformation.UpdateTime = DateTime.Now;
                    queryBasicInformation.IsDeleted = true;

                    deleteBasicInformationList.Add(queryBasicInformation);

                    var installAccount = queryInstallAccountList.Where(x => x.BasicInformationId == queryBasicInformation.Id).FirstOrDefault();
                    if (installAccount != null)
                    {
                        installAccount.Updater = installEntity.Updater;
                        installAccount.UpdateTime = DateTime.Now;
                        installAccount.IsDeleted = true;

                        deleteInstallAccountList.Add(installAccount);
                    }

                }
            }

            _context.InstallAccount.UpdateRange(updateInstallAccountList);
            _context.InstallAccount.UpdateRange(deleteInstallAccountList);
            _context.InstallAccount.AddRange(installAccountEntityList);
            _context.BasicInformation.UpdateRange(updateBasicInformationList);
            _context.BasicInformation.UpdateRange(deleteBasicInformationList);
            _context.BasicInformation.AddRange(basicInformationEntityList);
        }

        /// <summary>
        /// 编辑安装单-返回要更新的基础资料数据
        /// </summary>
        /// <param name="queryBasicInformation">基础资料数据</param>
        /// <param name="item">CKSIMInfo表数据</param>
        /// <param name="installEntity">新装单数据</param>
        /// <returns></returns>
        private static BasicInformationEntity GetEditBasicInformation(BasicInformationEntity queryBasicInformation, CKSIMInfoEntity item, InstallEntity installEntity)
        {
            queryBasicInformation.Updater = installEntity.Updater;
            queryBasicInformation.UpdateTime = DateTime.Now;
            queryBasicInformation.CarNum = item.CarNum;
            queryBasicInformation.CarNum_query = item.CarNum == null ? "" : Regex.Replace(item.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
            queryBasicInformation.SecondCarNum = item.SecondCarNum;
            queryBasicInformation.SelfMadeNumber = item.SelfNumbering;
            queryBasicInformation.CostomerType = installEntity.CostomerType;
            queryBasicInformation.SimID = item.SimNumber;
            queryBasicInformation.TerminalID = item.EquipmentID;
            queryBasicInformation.FrameNumber = item.FrameNumber;
            queryBasicInformation.MotorCade = installEntity.SubjectionMotorcade;
            queryBasicInformation.EquipmentName = item.CKSimEquipment;
            queryBasicInformation.InstallDate = item.installTime == null ? installEntity.PlannedInstallationTime : item.installTime ;
            queryBasicInformation.PlatformType = installEntity.PlatformName;
            queryBasicInformation.InstallationMode = installEntity.InstallationMode;//安装模式
            queryBasicInformation.PaymentMode = installEntity.PaymentMode;//缴费方式
            queryBasicInformation.ServiceFeeUnit = installEntity.ServiceFeeUnit;//服务费单位
            queryBasicInformation.CarType = installEntity.CarType;
            queryBasicInformation.IsOnAccount = true;
            //安装模式为移装的不需要挂新装账
            //服务费为零的也不用挂账，服务费为零说明该条数据是多设备数据
            if (queryBasicInformation.InstallationMode == "移装" || queryBasicInformation.InstallFee == 0)
            {
                queryBasicInformation.IsOnAccount = false;
            }

            if (queryBasicInformation.InstallFee != 0)
            {
                queryBasicInformation.ServiceFee = installEntity.ServiceFee;//服务费
                queryBasicInformation.InstallFee = installEntity.InstallFee;//安装费
            }

            return queryBasicInformation;
        }

        /// <summary>
        /// 编辑安装单-返回要更新的新装挂账数据
        /// </summary>
        /// <param name="basicInformation">基础资料数据</param>
        /// <param name="installAccount">新装挂账数据</param>
        /// <returns></returns>
        private static InstallAccountEntity GetEditInstallAccount(BasicInformationEntity basicInformation, InstallAccountEntity installAccount)
        {
            installAccount.Updater = basicInformation.Updater;
            installAccount.UpdateTime = DateTime.Now;
            installAccount.BasicInformationId = basicInformation.Id;
            installAccount.InstallId = basicInformation.InstallId;
            installAccount.CostomerUnit = basicInformation.CostomerUnit;
            installAccount.MotorCade = basicInformation.MotorCade;
            installAccount.CarType = basicInformation.CarType;
            installAccount.UseState = basicInformation.UseState;
            installAccount.CarNum = basicInformation.CarNum;
            installAccount.CarNum_query = basicInformation.CarNum_query;
            installAccount.SelfMadeNumber = basicInformation.SelfMadeNumber;
            installAccount.TerminalID = basicInformation.TerminalID;
            installAccount.EquipmentName = basicInformation.EquipmentName;
            installAccount.DepartmentId = basicInformation.DepartmentId;
            installAccount.DepartmentName = basicInformation.DepartmentName;
            installAccount.BusinessId = basicInformation.BusinessId;
            installAccount.Business = basicInformation.Business;
            installAccount.EntryBusinessId = basicInformation.EntryBusinessId;
            installAccount.EntryBusiness = basicInformation.EntryBusiness;
            installAccount.FirstSignerId = basicInformation.FirstSignerId;
            installAccount.FirstSigner = basicInformation.FirstSigner;
            installAccount.FirstSigningTime = basicInformation.FirstSigningTime;
            installAccount.InstallDate = basicInformation.InstallDate;
            installAccount.PaymentMode = basicInformation.PaymentMode;
            installAccount.InstallFee = basicInformation.InstallFee;
            installAccount.ServiceFee = basicInformation.ServiceFee;
            installAccount.ReceivableAmount = basicInformation.InstallFee;
            installAccount.MarketFee = basicInformation.MarketFee;
            installAccount.NotReceivedAmount = basicInformation.InstallFee;

            return installAccount;
        }

        /// <summary>
        /// 编辑常规单
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        public async Task<bool> EditRoutineTask(ApiInstallFormFilters apiInstallFormFilters)
        {
            var queryRoutineTask = await _context.RoutineTask.Where(x => !x.IsDeleted && x.Id == apiInstallFormFilters.Id).FirstOrDefaultAsync();

            if (queryRoutineTask != null)
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && x.Id == apiInstallFormFilters.UserId).FirstOrDefaultAsync();
                if (queryUsers != null)
                {
                    queryRoutineTask.Updater = queryUsers.RealName;
                }
                queryRoutineTask.UpdateTime = DateTime.Now;
                queryRoutineTask.TaskType = apiInstallFormFilters.TaskType;
                queryRoutineTask.CostomerUnit = apiInstallFormFilters.CustomerUnit;
                queryRoutineTask.CostomerName = apiInstallFormFilters.CostomerName;
                queryRoutineTask.ContactTel = apiInstallFormFilters.ContactTel;
                queryRoutineTask.CostomerType = apiInstallFormFilters.CostomerType;
                queryRoutineTask.TaskDescribe = apiInstallFormFilters.TaskDescribe;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 获取客户负责人以及负责人电话
        /// </summary>
        /// <param name="customerUnit"></param>
        /// <returns></returns>
        public async Task<CustomerArchivesDto> GetCostomerNameAndContactTel(string customerUnit)
        {
            CustomerArchivesDto customerArchivesDto = new();

            var customerArchives = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.CustomerUnit == customerUnit).FirstOrDefaultAsync();

            if (customerArchives != null)
            {
                customerArchivesDto.PrincipalDuty = customerArchives.Principal + "/" + customerArchives.PrincipalDuty;
                customerArchivesDto.PrincipalPhone = customerArchives.PrincipalPhone;
            }

            return customerArchivesDto;
        }

        /// <summary>
        /// 修复基础资料
        /// </summary>
        /// <returns></returns>
        public async Task<bool> RepairBasicInformation()
        {
            var query = await (from i in _context.InstallAccount
                                join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                                where !i.IsDeleted && !b.IsDeleted && i.PaymentState != "已回款" && b.BelongingBusiness != i.BelongingBusiness
                                select new
                                {
                                    i.Id,
                                    i.BasicInformationId
                                }).ToListAsync();

            var ids = query.Select(x => x.Id).ToArray();
            var basicInformationIds = query.Select(x => x.BasicInformationId).ToArray();

            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIds.Contains(x.Id)).ToListAsync();
            var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款" && ids.Contains(x.Id)).ToListAsync();

            foreach(var item in queryInstallAccountList)
            {
                var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId);

                if(queryBasicInformation != null && item.BelongingBusiness != queryBasicInformation.BelongingBusiness)
                {
                    item.BelongingBusiness = queryBasicInformation.BelongingBusiness;
                    item.BelongingBusinessId = queryBasicInformation.BelongingBusinessId;
                }
            }

            return await _context.SaveChangesAsync() > 0;   
        }
    }
}
