using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Api.Install;
using JC.Core.Data.Entity.Install;
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.InstallManage;
using JC.Core.Models;
using JC.Core.Models.AppDto;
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
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public InstallManageService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取未完成的安装任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray"></param>
        /// <param name="startDateStr"></param>
        /// <param name="endDateStr"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<int> GetNotFinishInstallTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            int count;

            var query = await NotFinishInstallTaskListAsync(belongingBusinessIdArray, "", startDateStr, endDateStr, pageIndex, pageSize);

            count = query.records > 0 ? query.records : 0;

            return count;
        }

        /// <summary>
        /// 获取当前小组未完成安装任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppInstallManageDto>> NotFinishInstallTaskListAsync(string[] belongingBusinessIdArray, string searchValue, string startDateStr, string endDateStr, int pageIndex = 1, int pageSize = 10)
        {
            List<InstallEntity> queryInstallList = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();
                queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.Iscomplete != "是").ToListAsync();
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryInstallList = queryInstallList.Where(x => x.Bussiness.Contains(searchValue) || x.Costomerunit.Contains(searchValue)).ToList();
                }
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

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appInstallApiEntitySelect = queryInstallList.Select(item => new AppInstallManageDto
            {
                Id = item.Id,
                ContactTel = item.ContactTel,
                Costomerunit = item.Costomerunit,
                Bussiness = item.Bussiness,
                CostomerName = item.CostomerName,
                PlannedInstallationTimeString = item.PlannedInstallationTime?.ToString("yyyy-MM-dd"),
            }).Skip(skip).Take(pageSize);

            //取出分页数据的主键id数组
            var installIdArray = appInstallApiEntitySelect.Select(x => x.Id).ToArray();

            //查询sim卡表对应新装Id数组的数据
            var queryCKSIMInfoList =await _context.CKSIMInfo.Where(x => !x.IsDeleted && installIdArray.Contains(x.InstallID)).ToListAsync();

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
            }).Skip(skip).Take(pageSize);

            //取出分页数据的主键id数组
            var installIdArray = appInstallApiEntitySelect.Select(x => x.Id).ToArray();

            //查询sim卡表对应新装Id数组的数据
            var queryCKSIMInfoList =await _context.CKSIMInfo.Where(x => !x.IsDeleted && installIdArray.Contains(x.InstallID)).ToListAsync();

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
            }).Skip(skip).Take(pageSize).ToList();

            //取出分页数据的主键id数组
            var installIdArray = appInstallApiEntitySelect.Select(x => x.Id).ToArray();

            //查询sim卡表对应新装Id数组的数据
            var queryCKSIMInfoList =await _context.CKSIMInfo.Where(x => !x.IsDeleted && installIdArray.Contains(x.InstallID)).ToListAsync();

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
            if (installTimeScope == "未完成")
            {
                appInstallManageDtoList = await NotFinishInstallTaskListAsync(belongingBusinessIdArray, searchValue, startDateStr, endDateStr, pageIndex, pageSize);
            }
            else if (installTimeScope == "超一个月未完成")
            {
                appInstallManageDtoList = await SurpassOneMonthNotFinishInstallTaskListAsync(belongingBusinessIdArray, searchValue, pageIndex, pageSize);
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
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness)).ToListAsync();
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
                query = query.Where(x => x.Bussiness.Contains(searchValue) || x.CarNum.Contains(searchValue));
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
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<int> GetNotFinishMaintenanceTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            int count;

            var query = await NotFinishMaintenanceTaskListAsync(belongingBusinessIdArray, "", startDateStr, endDateStr, pageIndex, pageSize);

            count = query.records > 0 ? query.records : 0;

            return count;
        }

        /// <summary>
        /// 获取当前小组未完成维护任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppInstallManageDto>> NotFinishMaintenanceTaskListAsync(string[] belongingBusinessIdArray, string searchValue, string startDateStr, string endDateStr, int pageIndex = 1, int pageSize = 10)
        {
            List<MaintainDataEntity> queryMaintainDataList = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.IsOver == "未完成").ToListAsync();
                if (startDateStr != "" && endDateStr != "")
                {
                    var startDate = DateTime.Parse(startDateStr);
                    var endDate = DateTime.Parse(endDateStr);
                    queryMaintainDataList = queryMaintainDataList.Where(x => Convert.ToDateTime(x.AbnormalTime) >= startDate && Convert.ToDateTime(x.AbnormalTime) <= endDate).ToList();
                }
                else
                {
                    DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                    DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                    DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                    queryMaintainDataList = queryMaintainDataList.Where(x => Convert.ToDateTime(x.AbnormalTime) >= startDate && Convert.ToDateTime(x.AbnormalTime) <= endDate).ToList();
                }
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

                queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.IsOver == "未完成" && x.AbnormalTime.Value.AddDays(15) < DateTime.Now).ToListAsync();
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
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="maintenanceTimeScope">维护任务状态</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        public async Task<PagedResult<AppInstallManageDto>> GetMaintenanceList(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, string searchValue, string maintenanceTimeScope, int pageIndex, int pageSize)
        {
            PagedResult<AppInstallManageDto> appInstallManageDtoList = new();

            if (maintenanceTimeScope == "未完成")
            {
                appInstallManageDtoList = await NotFinishMaintenanceTaskListAsync(belongingBusinessIdArray, searchValue, startDateStr, endDateStr, pageIndex, pageSize);

            }
            else if (maintenanceTimeScope == "超半个月未完成")
            {
                appInstallManageDtoList = await SurpassHalfMonthNotFinishMaintenanceTaskListAsync(belongingBusinessIdArray, searchValue, pageIndex, pageSize);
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
            var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).ToListAsync();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsersName = queryUsers.Select(x => x.RealName).ToList();
                queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsersName.Contains(x.Bussiness)).ToListAsync();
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
        /// 添加安装单,常规任务-获取所有客户信息
        /// </summary>
        public async Task<List<BasicInformationDto>> GetCustomerUnitList()
        {
            List<BasicInformationDto> basicInformationDtoList = new();
            var queryUserList = (await _context.BasicInformation.Where(x => !x.IsDeleted).ToListAsync()).GroupBy(x => x.CostomerUnit).Select(x => x.First());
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
            using (var transaction = _context.Database.BeginTransaction())
            {
                var installEntity = await AddInstallEntity(apiInstallFormFilters);
                if (installEntity.Id != null)
                {
                    var entities = _context.parts.Where(x => !x.IsDeleted && x.InstallID == installEntity.Id);
                    entities.ForEach(item => item.IsDeleted = true);

                    if (apiInstallFormFilters.EquipmentNameStr != "" && apiInstallFormFilters.EquipmentNumStr != "")
                    {
                        AddPartsEntity(installEntity, "设备", apiInstallFormFilters.EquipmentNameStr, apiInstallFormFilters.EquipmentNumStr);
                    }
                    if (apiInstallFormFilters.RoutineFittingsNameStr != "" && apiInstallFormFilters.RoutineFittingsNumStr != "")
                    {
                        AddPartsEntity(installEntity, "常规配件", apiInstallFormFilters.RoutineFittingsNameStr, apiInstallFormFilters.RoutineFittingsNumStr);
                    }
                    if (apiInstallFormFilters.CameraFittingsNameStr != "" && apiInstallFormFilters.CameraFittingsNumStr != "")
                    {
                        AddPartsEntity(installEntity, "摄像头配件", apiInstallFormFilters.CameraFittingsNameStr, apiInstallFormFilters.CameraFittingsNumStr);
                    }
                    if (apiInstallFormFilters.StorageFittingsNameStr != "" && apiInstallFormFilters.StorageFittingsNumStr != "")
                    {
                        AddPartsEntity(installEntity, "存储配件", apiInstallFormFilters.StorageFittingsNameStr, apiInstallFormFilters.StorageFittingsNumStr);
                    }

                    await AddCKSIMInfo(apiInstallFormFilters, installEntity);
                }
                transaction.Commit();
            }
            return await _context.SaveChangesAsync() > 0;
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
        /// <param name="nameStr">配件名字字符串</param>
        /// <param name="numStr">配件数量字符串</param>
        /// <returns></returns>

        private void AddPartsEntity(InstallEntity installEntity, string partsType, string nameStr, string numStr)
        {

            var nameStrArray = nameStr.Split(",");
            var numStrArray = numStr.Split(",");

            List<partsEntity> partsEntityList = new();

            if (installEntity.YNCKStockUp)
            {
                for (var i = 0; i < nameStrArray.Length; i++)
                {
                    partsEntity parts = new();
                    parts.Init();
                    parts.Creator = installEntity.Creator;
                    parts.InstallID = installEntity.Id;
                    parts.PartsName = nameStrArray[i];
                    parts.PartsNum = numStrArray[i];
                    parts.PartsType = partsType;
                    parts.DataSource = DataSourceType.DingTalk;

                    partsEntityList.Add(parts);
                }
                _context.parts.AddRange(partsEntityList);
            }
        }

        /// <summary>
        /// 添加安装单-添加CKSIMInfo
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <param name="installEntity">新装单数据</param>
        /// <returns></returns>
        private async Task AddCKSIMInfo(ApiInstallFormFilters api, InstallEntity installEntity)
        {
            var usedCarArray = api.UsedCarStr.Split(",");
            var carNumArray = api.CarNumStr.Split(",");
            var ownerPhoneArray = api.OwnerPhoneStr.Split(",");
            var frameNumBerArray = api.FrameNumBerStr.Split(",");
            var equipmentIdArray = api.EquipmentIdStr.Split(",");
            var carInfoiscompleteArray = api.CarInfoiscompleteStr.Split(",");
            var zlsfbqArray = api.ZlsfbqStr.Split(",");

            List<CKSIMInfoEntity> cKSIMInfoEntityList = new();

            for (var i = 0; i < usedCarArray.Length; i++)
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

            var basicInformationEntity = await _context.BasicInformation.OrderByDescending(u => u.CreateDateTime).FirstOrDefaultAsync(u => !u.IsDeleted && u.CostomerUnit == installEntity.Costomerunit);
            var userEntity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.RealName == installEntity.Bussiness); //获取业务负责人在用户表中的实体数据
            var departmentsEntityList = await _context.Departments.Where(x => !x.IsDeleted).ToListAsync();

            List<BasicInformationEntity> basicInformationEntityList = new();
            List<InstallAccountEntity> installAccountEntityList = new();
            foreach (var item in cKSIMInfoEntityList)
            {
                if (item.XTYNExamine == "已审核")
                {
                    //安装模式是移装、平移、安装、对接+新安装、对接都进基础资料表
                    if (installEntity.InstallationMode == "移装" || installEntity.InstallationMode == "平移" || installEntity.InstallationMode == "安装" || installEntity.InstallationMode == "对接+新安装" || installEntity.InstallationMode == "对接")
                    {
                        var basicInformation = AddDateToBasicInformation(basicInformationEntity, userEntity, departmentsEntityList, installEntity, item);
                        basicInformationEntityList.Add(basicInformation);
                        if (basicInformation.IsOnAccount)
                        {
                            var installAccount = AddDateToInstallAccount(basicInformation);
                            installAccountEntityList.Add(installAccount);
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
        }

        /// <summary>
        /// 添加安装单-新装结单--安装模式为移装、平移、安装、对接+新安装、对接的数据，添加到基础资料表
        /// </summary>
        /// <param name="basicInformationEntity">基础资料数据</param>
        /// <param name="userEntity">用户表数据</param>
        /// <param name="departmentsEntityList">公司表数据</param>
        /// <param name="installEntity">新装单数据</param>
        /// <param name="CKSIMInfo">仓库SIM数据</param>
        /// <returns></returns>
        private BasicInformationEntity AddDateToBasicInformation(BasicInformationEntity basicInformationEntity, UserEntity userEntity, List<DepartmentEntity> departmentsEntityList, InstallEntity installEntity, CKSIMInfoEntity CKSIMInfo)
        {
            BasicInformationEntity basicInformation = new();
            try
            {
                string firstSignerId = null; //第一签约人ID
                string departmentId = null; //部门ID
                string departmentName = null; //部门名称
                string businessId = null; //业务负责人ID
                string business = installEntity.Bussiness; //业务负责人姓名

                if (null != userEntity)
                {
                    businessId = userEntity.Id;
                    departmentId = userEntity.DepartmentId;
                }

                //第一签约人默认为安装任务中业务负责人、第一签约时默认间为此任务中安装日期
                firstSignerId = businessId;
                string firstSigner = installEntity.Bussiness; //第一签约人姓名
                DateTime? firstSigningTime = installEntity.PlannedInstallationTime; //第一签约时间

                //客户单位在基础资料中若存在且安装单为行业车，则获取此条数据的第一签约人ID、第一签约人姓名、第一签约时间
                if (null != basicInformationEntity && installEntity.CarType == "行业车")
                {
                    firstSignerId = basicInformationEntity.FirstSignerId;
                    firstSigner = basicInformationEntity.FirstSigner;
                    firstSigningTime = basicInformationEntity.FirstSigningTime;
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
                basicInformation.IsOnAccount = true;
                basicInformation.InstallationMode = installEntity.InstallationMode;//安装模式
                basicInformation.ServiceFee = installEntity.ServiceFee;//服务费
                basicInformation.ServiceFeeUnit = installEntity.ServiceFeeUnit;//服务费单位
                basicInformation.PaymentMode = installEntity.PaymentMode;//缴费方式
                basicInformation.InstallFee = installEntity.InstallFee;//安装费
                basicInformation.CarType = installEntity.CarType;
                basicInformation.DataSource = DataSourceType.DingTalk;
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
            List<string> motorCadeInfoIdList = new();
            List<string> xJUserIdList = new();
            List<MaintainDataDto> maintainDataDtoList = new();

            var carAbnormalList = await _context.CarAbnormal.Where(x => !x.IsDeleted).Select(x => new { x.CarNum, x.MotorCadeInfoId }).ToListAsync();

            if (carNumStr.IsNotBlank())
            {
                carAbnormalList = carAbnormalList.Where(x => x.CarNum.Contains(carNumStr)).ToList();
            }

            foreach (var item in carAbnormalList)
            {
                motorCadeInfoIdList.Add(item.MotorCadeInfoId);
            }

            var motorCadeInfoList = await _context.MotorCadeInfo.Where(x => !x.IsDeleted && motorCadeInfoIdList.Contains(x.Id)).Select(x => new { x.Id, x.XJUserId }).ToListAsync();

            foreach (var item in motorCadeInfoList)
            {
                xJUserIdList.Add(item.XJUserId);
            }

            var xJUserList = await _context.XJUser.Where(x => !x.IsDeleted && xJUserIdList.Contains(x.Id)).Select(x => new { x.Id, x.CostomerName }).ToListAsync();

            foreach (var item in carAbnormalList)
            {
                var motorCadeInfo = motorCadeInfoList.Where(x => x.Id == item.MotorCadeInfoId).FirstOrDefault();
                var xJUser = xJUserList.Where(x => x.Id == motorCadeInfo.XJUserId).FirstOrDefault();
                MaintainDataDto maintainDataDto = new();
                maintainDataDto.CarNum = item.CarNum;
                if (xJUser != null)
                {
                    maintainDataDto.CostomerName = xJUser.CostomerName;
                }
                if (customerUnit.IsNotBlank()) //用于前端选择客户后，筛选出该客户名称下的车牌
                {
                    if (maintainDataDto.CostomerName == customerUnit)
                    {
                        maintainDataDtoList.Add(maintainDataDto);
                    }
                }
                else //前端没有选择客户时，查出所有车牌
                {
                    maintainDataDtoList.Add(maintainDataDto);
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

            var carAbnormalList = await _context.CarAbnormal.Where(x => !x.IsDeleted).Select(x => new { x.MotorCadeInfoId }).ToListAsync();

            foreach (var item in carAbnormalList)
            {
                motorCadeInfoIdList.Add(item.MotorCadeInfoId);
            }

            var motorCadeInfoList = await _context.MotorCadeInfo.Where(x => !x.IsDeleted && motorCadeInfoIdList.Contains(x.Id)).Select(x => new { x.Id, x.XJUserId }).ToListAsync();

            foreach (var item in motorCadeInfoList)
            {
                xJUserIdList.Add(item.XJUserId);
            }

            var xJUserList = await _context.XJUser.Where(x => !x.IsDeleted && xJUserIdList.Contains(x.Id)).Select(x => new { x.Id, x.CostomerName }).ToListAsync();

            foreach (var item in carAbnormalList)
            {
                var motorCadeInfo = motorCadeInfoList.Where(x => x.Id == item.MotorCadeInfoId).FirstOrDefault();
                var xJUser = xJUserList.Where(x => x.Id == motorCadeInfo.XJUserId).FirstOrDefault();
                MaintainDataDto maintainDataDto = new();
                if (xJUser != null)
                {
                    maintainDataDto.CostomerName = xJUser.CostomerName;
                }
                maintainDataDtoList.Add(maintainDataDto);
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
        /// <param name="carNumStr">车牌号字符串</param>
        /// <returns></returns>
        public async Task<bool> CarNumIsExistMainTainFormParams(string carNumStr)
        {
            bool isCarNum = false;

            var queryMaintainData = await _context.MaintainData.Where(x => !x.IsDeleted && x.CarNum == carNumStr).FirstOrDefaultAsync();

            if (queryMaintainData != null)
            {
                isCarNum = true;
            }

            return isCarNum;
        }

        /// <summary>
        /// 添加维护单
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        public async Task<bool> AddMainTainForm(ApiInstallFormFilters apiInstallFormFilters)
        {
            var queryMaintainData = await _context.MaintainData.Where(x => !x.IsDeleted && x.Id == apiInstallFormFilters.Id).FirstOrDefaultAsync();

            if (queryMaintainData == null) //防止重复点击多次导致添加多个单
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && x.Id == apiInstallFormFilters.UserId).FirstOrDefaultAsync();
                MaintainDataEntity maintainDataEntity = new();
                maintainDataEntity.Init();
                maintainDataEntity.Id = apiInstallFormFilters.Id;
                if (queryUsers != null)
                {
                    maintainDataEntity.Creator = queryUsers.RealName;
                    maintainDataEntity.Recorder = queryUsers.RealName;
                }
                maintainDataEntity.Area = apiInstallFormFilters.Area;
                maintainDataEntity.CarNum = apiInstallFormFilters.CarNumStr;
                maintainDataEntity.CostomerName = apiInstallFormFilters.CustomerUnit;
                maintainDataEntity.thisDriverTel = apiInstallFormFilters.ThisDriverTel;
                maintainDataEntity.ThisContact = apiInstallFormFilters.ThisContact;
                maintainDataEntity.ThisContactName = apiInstallFormFilters.ThisContactName;
                maintainDataEntity.AbnormalType = apiInstallFormFilters.AbnormalType;
                maintainDataEntity.Remarks = apiInstallFormFilters.Remarks;
                maintainDataEntity.RecorderTime = DateTime.Now.ToString();
                await _context.MaintainData.AddAsync(maintainDataEntity);
            }

            return await _context.SaveChangesAsync() > 0;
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
            return await _context.SaveChangesAsync() > 0;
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
                    appInstallManageDto.Installedcount = GetInstalledCount(id);
                    appInstallManageDto.CostomerName = installEntity.CostomerName;
                    appInstallManageDto.ContactTel = installEntity.ContactTel;
                    appInstallManageDto.CostomerType = installEntity.CostomerType;
                    appInstallManageDto.InstallLevelRegion = installEntity.InstallArea;
                    appInstallManageDto.InstallationMode = installEntity.InstallationMode;
                    appInstallManageDto.InstallationStandard = installEntity.InstallationStandard;
                    appInstallManageDto.PlannedInstallationTimeString = installEntity.PlannedInstallationTime?.ToString("yyyy-MM-dd");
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
                    appInstallManageDto.NewAccount = installEntity.NewAccount;
                    appInstallManageDto.SubjectionMotorcade = installEntity.SubjectionMotorcade;
                    appInstallManageDto.Costomerunit = installEntity.Costomerunit;

                    //查询出设备的信息
                    if (installEntity.YNCKStockUp)
                    {
                        var partsList = await _context.parts.Where(x => !x.IsDeleted && x.InstallID == id).ToListAsync();
                        foreach (var item in partsList)
                        {
                            if (item.PartsType == "设备")
                            {
                                if (string.IsNullOrEmpty(appInstallManageDto.EquipmentShowStr))
                                {
                                    appInstallManageDto.EquipmentShowStr = item.PartsName + "*" + item.PartsNum;
                                }
                                else
                                {
                                    appInstallManageDto.EquipmentShowStr = appInstallManageDto.EquipmentShowStr + ",\n" + item.PartsName + "*" + item.PartsNum;
                                }
                            }
                            else if (item.PartsType == "常规配件")
                            {
                                if (string.IsNullOrEmpty(appInstallManageDto.RoutineFittingsShowStr))
                                {
                                    appInstallManageDto.RoutineFittingsShowStr = item.PartsName + "*" + item.PartsNum;
                                }
                                else
                                {
                                    appInstallManageDto.RoutineFittingsShowStr = appInstallManageDto.RoutineFittingsShowStr + ",\n" + item.PartsName + "*" + item.PartsNum;
                                }
                            }
                            else if (item.PartsType == "摄像头配件")
                            {
                                if (string.IsNullOrEmpty(appInstallManageDto.CameraFittingsShowStr))
                                {
                                    appInstallManageDto.CameraFittingsShowStr = item.PartsName + "*" + item.PartsNum;
                                }
                                else
                                {
                                    appInstallManageDto.CameraFittingsShowStr = appInstallManageDto.CameraFittingsShowStr + ",\n" + item.PartsName + "*" + item.PartsNum;
                                }
                            }
                            else if (item.PartsType == "存储配件")
                            {
                                if (string.IsNullOrEmpty(appInstallManageDto.StorageFittingsShowStr))
                                {
                                    appInstallManageDto.StorageFittingsShowStr = item.PartsName + "*" + item.PartsNum;
                                }
                                else
                                {
                                    appInstallManageDto.StorageFittingsShowStr = appInstallManageDto.StorageFittingsShowStr + ",\n" + item.PartsName + "*" + item.PartsNum;
                                }
                            }
                        }
                    }

                    //查询出车辆的信息
                    var cKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == id).ToListAsync();
                    var num = 1;
                    foreach (var item in cKSIMInfoList)
                    {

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
                        }
                        else
                        {
                            appInstallManageDto.CarMessageStr = appInstallManageDto.CarMessageStr
                                                                + "\n" + "序号：" + num + "\n" + "旧车牌：" + usedCar + "\n" + "车牌：" + carNum
                                                                + "\n" + "车主认证电话号码：" + ownerPhone + "\n" + "车架号：" + frameNumber
                                                                + "\n" + "设备ID：" + equipmentID + "\n" + "车辆资料是否齐全：" + carInfoISComplete
                                                                + "\n" + "货运资料是否备齐：" + zLSFBQ;
                        }
                        num++;
                    }
                }
            }

            return appInstallManageDto;
        }

        /// <summary>
        /// 根据安装主表ID，获取已安装数量
        /// </summary>
        /// <param name="id">安装主表ID</param>
        /// <returns></returns>
        private string GetInstalledCount(string id)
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
                if(queryInstall != null)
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
        /// 查询维护单详情
        /// </summary>
        /// <param name="id">维护id</param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetMaintenanceFromDetails(string id)
        {
            AppInstallManageDto appInstallManageDto = new();

            if (!string.IsNullOrEmpty(id))
            {
                var queryMaintainData =await _context.MaintainData.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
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
    }
}
