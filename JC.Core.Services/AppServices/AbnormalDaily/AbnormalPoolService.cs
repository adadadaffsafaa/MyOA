using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity.AbnormalDaily;
using JC.Core.Data.Entity.Sys;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.AbnormalDaily;
using JC.Core.Interfaces.Sys;
using JC.Core.Models;
using JC.Core.Models.AbnormalDaily;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.AbnormalDaily;
using JC.CoreInterfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace JC.Core.Services.AppServices.AbnormalDaily
{
    /// <summary>
    /// 异常池服务实现
    /// </summary>
    public class AbnormalPoolService : IAbnormalPoolService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;
        private readonly ILogger<AbnormalPoolService> _logger;

        public AbnormalPoolService(
            MySQLContext context,
            IMapper mapper,
            IRoleService roleService,
            IUserService userService,
            ILogger<AbnormalPoolService> logger)
        {
            _context = context;
            _mapper = mapper;
            _roleService = roleService;
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// 扫描异常（定时任务调用）
        /// </summary>
        public async Task<StatusDto> ScanAbnormalAsync()
        {
            try
            {
                var now = DateTime.Now;
                var enabledRules = await _context.WarningRule
                    .Where(r => r.IsEnabled)
                    .OrderByDescending(r => r.Priority)
                    .ThenBy(r => r.WarningLevel)
                    .ToListAsync();

                // 扫描安装单
                await ScanInstallAbnormalAsync(now, enabledRules);

                // 扫描维护单
                await ScanMaintainAbnormalAsync(now, enabledRules);

                return new StatusDto { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "扫描异常失败");
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 扫描安装单异常
        /// </summary>
        private async Task ScanInstallAbnormalAsync(DateTime now, List<WarningRuleEntity> rules)
        {
            var installs = await _context.Install
                .Where(i => !i.IsDeleted && i.Iscomplete != "是" && i.YNTechnologyScene)
                .ToListAsync();

            var installIdList = installs.Select(x => x.Id).ToList();
            var cKSIMInfos = await _context.CKSIMInfo.Where(x => !x.IsDeleted && installIdList.Contains(x.InstallID) && x.JSYNComplete == "已结单").ToListAsync();

            var bussinessList = installs.GroupBy(x => x.Bussiness).Select(x => x.Key).ToList();
            var userList = await _context.Users.Where(x=>!x.IsDeleted && bussinessList.Contains(x.RealName)).ToListAsync();

            foreach (var install in installs)
            {
                var user = userList.FirstOrDefault(x => x.RealName == install.Bussiness);
                var businessId = user?.Id;

                var cKSIMInfoCount = cKSIMInfos.Where(x => x.InstallID == install.Id).Count();

                var bizId = install.Id;
                var dispatchStatus = install.IsdistributeLeaflets == "是" ? "Assigned" : "Unassigned";
                var overdueDays = CalculateOverdueDays(install.CreateDateTime, now);
                var warningLevel = MatchWarningLevel(rules, "Install", dispatchStatus, overdueDays);
                var currentStatus = cKSIMInfoCount >= install.PlanInstalledQuantity ? "未结单" : "未安装完"; 
                var abnormal = await _context.AbnormalPool
                    .FirstOrDefaultAsync(a => a.BizId == bizId);

                if (abnormal == null)
                {
                    // 场景A：业务未完成 + 不存在异常 - 新增
                    abnormal = new AbnormalPoolEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        BizId = bizId,
                        BizType = "Install",
                        WarningLevel = warningLevel,
                        OverdueDays = overdueDays,
                        CurrentStatus = currentStatus,
                        DispatchStatus = dispatchStatus,
                        ExplainStatus = "PendingExplain",
                        FirstAbnormalTime = now,
                        LastScanTime = now,
                        IsClosed = false,
                        Area = install.InstallArea,
                        UserId = businessId,
                        UserName = install.Bussiness,
                        BizInfo = install.Costomerunit, // 客户名称
                        CreatedTime = now,
                        UpdatedTime = now
                    };
                    await _context.AbnormalPool.AddAsync(abnormal);
                }
                else if (!abnormal.IsClosed)
                {
                    // 场景B：异常存在 + 业务未完成 - 仅Update
                    abnormal.WarningLevel = warningLevel;
                    abnormal.OverdueDays = overdueDays;
                    abnormal.CurrentStatus = currentStatus;
                    abnormal.DispatchStatus = dispatchStatus;
                    abnormal.LastScanTime = now;
                    abnormal.UpdatedTime = now;
                    // 更新区域和用户信息（可能发生变化）
                    abnormal.Area = install.InstallArea;
                    abnormal.UserId = businessId;
                    abnormal.UserName = install.Bussiness;
                    abnormal.BizInfo = install.Costomerunit; // 客户名称
                    _context.AbnormalPool.Update(abnormal);
                }
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 扫描维护单异常
        /// </summary>
        private async Task ScanMaintainAbnormalAsync(DateTime now, List<WarningRuleEntity> rules)
        {
            var maintains = await _context.MaintainData
                .Where(m => !m.IsDeleted)
                .ToListAsync();

            var maintainIds = maintains.Select(x => x.Id).ToList();
            var abnormals = await _context.AbnormalPool
                    .Where(a => maintainIds.Contains(a.BizId)).ToListAsync();

            var bussinessList = maintains.GroupBy(x => x.Creator).Select(x => x.Key).ToList();
            var userList = await _context.Users.Where(x => !x.IsDeleted && bussinessList.Contains(x.RealName)).ToListAsync();

            foreach (var maintain in maintains)
            {
                var user = userList.FirstOrDefault(x => x.RealName == maintain.Creator);
                var businessId = user?.Id;

                var bizId = maintain.Id;
                var dispatchStatus = maintain.IsMaintain == "已安排" ? "Assigned" : "Unassigned";
                var overdueDays = CalculateOverdueDays(maintain.CreateDateTime, now);
                var warningLevel = MatchWarningLevel(rules, "Maintain", dispatchStatus, overdueDays);
                var currentStatus = maintain.IsOver == "已完成" ? "未结单" : "未完成";
                var abnormal = abnormals.FirstOrDefault(a => a.BizId == bizId);

                if (abnormal == null)
                {
                    if (warningLevel != null)
                    {
                        // 场景A：业务未完成 + 不存在异常 - 新增
                        abnormal = new AbnormalPoolEntity
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            BizId = bizId,
                            BizType = "Maintain",
                            WarningLevel = warningLevel,
                            OverdueDays = overdueDays,
                            CurrentStatus = currentStatus,
                            DispatchStatus = dispatchStatus,
                            ExplainStatus = "PendingExplain",
                            FirstAbnormalTime = now,
                            LastScanTime = now,
                            IsClosed = false,
                            Area = maintain.Area,
                            UserId = businessId,
                            UserName = maintain.Creator,
                            BizInfo = maintain.CarNum, // 车牌号
                            CreatedTime = now,
                            UpdatedTime = now
                        };
                        await _context.AbnormalPool.AddAsync(abnormal);
                    }
                }
                else if (!abnormal.IsClosed)
                {
                    // 场景B：异常存在 + 业务未完成 - 仅Update
                    abnormal.WarningLevel = warningLevel;
                    abnormal.OverdueDays = overdueDays;
                    abnormal.DispatchStatus = dispatchStatus;
                    abnormal.CurrentStatus = currentStatus;
                    abnormal.LastScanTime = now;
                    abnormal.UpdatedTime = now;
                    // 更新区域和用户信息（可能发生变化）
                    abnormal.Area = maintain.Area;
                    abnormal.UserId = businessId;
                    abnormal.UserName = maintain.Creator;
                    abnormal.BizInfo = maintain.CarNum; // 车牌号
                    _context.AbnormalPool.Update(abnormal);
                }
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 计算超期天数
        /// </summary>
        private int CalculateOverdueDays(DateTime? startTime, DateTime now)
        {
            if (!startTime.HasValue)
                return 0;

            return (int)(now - startTime.Value).TotalDays;
        }

        /// <summary>
        /// 计算超期天数（从字符串时间）
        /// </summary>
        private int CalculateOverdueDays(string timeStr, DateTime now)
        {
            if (string.IsNullOrWhiteSpace(timeStr))
                return 0;

            if (DateTime.TryParse(timeStr, out var time))
                return (int)(now - time).TotalDays;

            return 0;
        }

        /// <summary>
        /// 匹配预警级别
        /// </summary>
        private int? MatchWarningLevel(List<WarningRuleEntity> rules, string bizType, string dispatchStatus, int overdueDays)
        {
            var matchedRule = rules
                .Where(r => r.BizType == bizType 
                    && r.DispatchStatus == dispatchStatus 
                    && r.OverdueDays <= overdueDays)
                .OrderByDescending(r => r.Priority)
                .ThenBy(r => r.WarningLevel)
                .FirstOrDefault();

            return matchedRule?.WarningLevel;
        }

        /// <summary>
        /// 实时纠偏：派单成功
        /// </summary>
        public async Task<StatusDto> OnDispatchSuccessAsync(string bizId, string bizType)
        {
            try
            {
                var abnormal = await _context.AbnormalPool
                    .FirstOrDefaultAsync(a => a.BizId == bizId);

                if (abnormal == null)
                    return new StatusDto { Success = false, Message = "未找到异常记录" };

                // 场景C：异常存在 + 当天被派单
                var now = DateTime.Now;
                var rules = await _context.WarningRule
                    .Where(r => r.IsEnabled && r.BizType == bizType)
                    .OrderByDescending(r => r.Priority)
                    .ThenBy(r => r.WarningLevel)
                    .ToListAsync();

                abnormal.DispatchStatus = "Assigned";
                abnormal.CurrentStatus = "Assigned";
                abnormal.WarningLevel = MatchWarningLevel(rules, bizType, "Assigned", abnormal.OverdueDays);
                abnormal.LastScanTime = now;
                abnormal.UpdatedTime = now;

                _context.AbnormalPool.Update(abnormal);
                await _context.SaveChangesAsync();

                return new StatusDto { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "派单成功纠偏失败");
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 实时纠偏：技服完成
        /// </summary>
        public async Task<StatusDto> OnServiceCompleteAsync(string bizId, string bizType)
        {
            try
            {
                var abnormal = await _context.AbnormalPool
                    .FirstOrDefaultAsync(a => a.BizId == bizId);

                if (abnormal == null)
                    return new StatusDto { Success = false, Message = "未找到异常记录" };

                // 场景D：业务完成
                abnormal.IsClosed = true;
                abnormal.CloseReason = "AutoComplete";
                abnormal.UpdatedTime = DateTime.Now;

                _context.AbnormalPool.Update(abnormal);
                await _context.SaveChangesAsync();

                return new StatusDto { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "技服完成纠偏失败");
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 实时纠偏：派单取消/重派
        /// </summary>
        public async Task<StatusDto> OnDispatchCancelAsync(string bizId, string bizType)
        {
            try
            {
                var abnormal = await _context.AbnormalPool
                    .FirstOrDefaultAsync(a => a.BizId == bizId);

                if (abnormal == null)
                    return new StatusDto { Success = false, Message = "未找到异常记录" };

                var now = DateTime.Now;
                var rules = await _context.WarningRule
                    .Where(r => r.IsEnabled && r.BizType == bizType)
                    .OrderByDescending(r => r.Priority)
                    .ThenBy(r => r.WarningLevel)
                    .ToListAsync();

                abnormal.DispatchStatus = "Unassigned";
                abnormal.WarningLevel = MatchWarningLevel(rules, bizType, "Unassigned", abnormal.OverdueDays);
                abnormal.LastScanTime = now;
                abnormal.UpdatedTime = now;

                _context.AbnormalPool.Update(abnormal);
                await _context.SaveChangesAsync();

                return new StatusDto { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "派单取消纠偏失败");
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 获取异常工作台数据（带权限过滤）
        /// </summary>
        public async Task<PagedResult<AbnormalPoolDto>> GetAbnormalWorkbenchAsync(AbnormalPoolFilters filters)
        {
            var query = await BuildFilteredQueryAsync(filters);
            return await query
                   .OrderByDescending(a => a.WarningLevel)
                   .ThenByDescending(a => a.OverdueDays)
                   .Select(a => _mapper.Map<AbnormalPoolDto>(a))
                   .PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 获取维护异常工作台数据（带权限过滤）
        /// </summary>
        public async Task<PagedResult<AbnormalPoolDto>> GetMaintainAbnormalWorkbenchAsync(AbnormalPoolFilters filters)
        {
            var baseQuery = await BuildFilteredQueryAsync(filters);
           
            var query =
                from a in baseQuery
                join m in _context.MaintainData on a.BizId equals m.Id
                where !m.IsDeleted
                select new AbnormalPoolDto
                {
                    Id = a.Id,
                    BizId = a.BizId,
                    BizType = a.BizType,
                    CurrentStatus = a.CurrentStatus,
                    DispatchStatus = a.DispatchStatus,
                    ExplainStatus = a.ExplainStatus,
                    WarningLevel = a.WarningLevel,
                    OverdueDays = a.OverdueDays,
                    FirstAbnormalTime = a.FirstAbnormalTime,
                    LastScanTime = a.LastScanTime,
                    IsClosed = a.IsClosed,
                    CloseReason = a.CloseReason,
                    Area = string.IsNullOrWhiteSpace(m.Area) ? a.Area : m.Area,
                    UserId = a.UserId,
                    UserName = a.UserName,
                    CarNum = m.CarNum,
                    AbnormalType = m.AbnormalType,
                    CostomerName = m.CostomerName,
                    CostomerType = m.CostomerType,
                    CostomerLevel = m.CostomerLevel,
                    TroubleMess = m.troubleMess,
                    CreateTime = m.CreateDateTime,
                    MaintainMess = m.maintainMess,
                    DutyMan = m.DutyMan,
                };

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            var queryList = query.OrderByDescending(a => a.WarningLevel).ThenByDescending(a => a.OverdueDays).Skip(skip).Take(filters.rows).ToList();

            var areaList = queryList.GroupBy(x => x.Area).Select(x => x.Key).ToList();
            var distributionAreaList = await _context.DistributionArea
                              .Where(x => !x.IsDeleted && areaList.Contains(x.AreaName)).ToListAsync();
            var distAreas = distributionAreaList.GroupBy(x => x.XJAreaName).Select(x => x.Key).ToList();
            var userListRaw = await _context.Users
                              .Where(x => !x.IsDeleted && x.NotificationArea != null)
                              .ToListAsync();

            foreach (var item in queryList)
            {
                if (item.MaintainMess != null && item.MaintainMess != "")
                {
                    string[] strArr_FollowUp = item.MaintainMess.Split("\r\n");
                    var strArray = strArr_FollowUp.Where(s => !string.IsNullOrEmpty(s)).ToArray();//去掉最后一个空元素
                    int length = strArray.Length;
                    string str = strArray[length - 1];
                    item.MaintainMess = str;
                }
                item.DispatchStatus = item.DispatchStatus == "Assigned" ? "已派单" : (item.DispatchStatus == "Unassigned" ? "未派单" : item.DispatchStatus);
                if (item.DutyMan.IsNotBlank())
                {
                    item.DispatchStatus = item.DispatchStatus + "/" + item.DutyMan;
                }

                var distArea = distributionAreaList.FirstOrDefault(x => x.AreaName == item.Area);
                var user = userListRaw.FirstOrDefault(u =>
                    u.NotificationArea
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Any(a => a.Trim() == distArea?.XJAreaName));

                item.Coordinate = user?.RealName;
            }

            return new PagedResult<AbnormalPoolDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 获取安装异常工作台数据（带权限过滤）
        /// </summary>
        public async Task<PagedResult<AbnormalPoolDto>> GetInstallAbnormalWorkbenchAsync(AbnormalPoolFilters filters)
        {
            var baseQuery = await BuildFilteredQueryAsync(filters);

            var query =
                from a in baseQuery
                join i in _context.Install on a.BizId equals i.Id
                where !i.IsDeleted
                select new AbnormalPoolDto
                {
                    Id = a.Id,
                    BizId = a.BizId,
                    BizType = a.BizType,
                    CurrentStatus = a.CurrentStatus,
                    DispatchStatus = a.DispatchStatus,
                    ExplainStatus = a.ExplainStatus,
                    WarningLevel = a.WarningLevel,
                    OverdueDays = a.OverdueDays,
                    FirstAbnormalTime = a.FirstAbnormalTime,
                    LastScanTime = a.LastScanTime,
                    IsClosed = a.IsClosed,
                    CloseReason = a.CloseReason,
                    Area = string.IsNullOrWhiteSpace(i.InstallArea) ? a.Area : i.InstallArea,
                    UserId = a.UserId,
                    UserName = a.UserName,
                    CostomerName = i.Costomerunit,
                    CostomerType = i.CostomerType,
                    IsStock = i.IsStock,
                    Historicalfollowup = i.Historicalfollowup,
                    CreateTime = i.CreateDateTime,
                    PlanInstalledQuantity = i.PlanInstalledQuantity,
                };

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            var queryList = query.OrderByDescending(a => a.WarningLevel).ThenByDescending(a => a.OverdueDays).Skip(skip).Take(filters.rows).ToList();

            var areaList = queryList.GroupBy(x => x.Area).Select(x => x.Key).ToList();
            var distributionAreaList = await _context.DistributionArea
                              .Where(x => !x.IsDeleted && areaList.Contains(x.AreaName)).ToListAsync();
            var distAreas = distributionAreaList.GroupBy(x => x.XJAreaName).Select(x => x.Key).ToList();
            var userListRaw = await _context.Users
                              .Where(x => !x.IsDeleted && x.NotificationArea != null)
                              .ToListAsync();

            var installIdList = queryList.Select(x => x.BizId).ToList();
            var cKSIMInfoCountDict = await _context.CKSIMInfo
                                     .Where(x => !x.IsDeleted && installIdList.Contains(x.InstallID) && x.JSYNComplete == "已结单")
                                     .GroupBy(x => x.InstallID)
                                     .Select(g => new { InstallID = g.Key, Count = g.Count() })
                                     .ToDictionaryAsync(g => g.InstallID, g => g.Count);

            foreach (var item in queryList)
            {
                if (item.Historicalfollowup != null && item.Historicalfollowup != "")
                {
                    string[] strArr_FollowUp = item.Historicalfollowup.Split("\r\n");
                    var strArray = strArr_FollowUp.Where(s => !string.IsNullOrEmpty(s)).ToArray();//去掉最后一个空元素
                    int length = strArray.Length;
                    string str = strArray[length - 1];
                    item.Historicalfollowup = str;
                }

                var distArea = distributionAreaList.FirstOrDefault(x => x.AreaName == item.Area);
                var user = userListRaw.FirstOrDefault(u =>
                    u.NotificationArea
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Any(a => a.Trim() == distArea?.XJAreaName));

                item.Coordinate = user?.RealName;

                cKSIMInfoCountDict.TryGetValue(item.BizId, out int alreadyInstalled);
                item.AlreadyInstalledQuantity = alreadyInstalled;
                item.NotYetInstalledQuantity = item.PlanInstalledQuantity - alreadyInstalled;
            }

            return new PagedResult<AbnormalPoolDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 构建权限过滤后的查询
        /// </summary>
        private async Task<IQueryable<AbnormalPoolEntity>> BuildFilteredQueryAsync(AbnormalPoolFilters filters)
        {
            var userId = filters.UserId;

            var user = await _context.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

            if (user == null)
                return _context.AbnormalPool.Where(a => false);

            IQueryable<AbnormalPoolEntity> query = _context.AbnormalPool.Where(a => !a.IsClosed);

            // 权限判断
            bool isSuperAdmin = user.IsSuperMan || await _roleService.IsPossessRoleNameAsync(userId, "超级管理员");

            if (!isSuperAdmin)
            {
                // 协调：根据InstallMaintainArea过滤
                if (!string.IsNullOrWhiteSpace(user.InstallMaintainArea))
                {
                    var areas = user.InstallMaintainArea.Split(',', StringSplitOptions.RemoveEmptyEntries);

                    var distAreas = await _context.DistributionArea
                               .Where(x => !x.IsDeleted && areas.Contains(x.XJAreaName)).Select(x=>x.AreaName).ToListAsync();

                    // 使用异常表中存储的区域字段进行过滤
                    query = query.Where(a => a.Area != null && distAreas.Contains(a.Area));
                }
                else
                {
                    // 其他角色：根据用户ID过滤（只能看到自己负责的异常）
                    query = query.Where(a => filters.UserIdIdArray.Contains(a.UserId));
                }
            }

            // 应用业务过滤条件
            if (!string.IsNullOrWhiteSpace(filters.BizType))
                query = query.Where(a => a.BizType == filters.BizType);

            if (!string.IsNullOrWhiteSpace(filters.DispatchStatus))
                query = query.Where(a => a.DispatchStatus == filters.DispatchStatus);

            if (!string.IsNullOrWhiteSpace(filters.CurrentStatus))
                query = query.Where(a => a.CurrentStatus == filters.CurrentStatus);

            if (!string.IsNullOrWhiteSpace(filters.ExplainStatus))
                query = query.Where(a => a.ExplainStatus == filters.ExplainStatus);

            if (filters.WarningLevel.HasValue)
                query = query.Where(a => a.WarningLevel == filters.WarningLevel.Value);

            if (!string.IsNullOrWhiteSpace(filters.BizId))
                query = query.Where(a => a.BizId.Contains(filters.BizId));

            if (!string.IsNullOrWhiteSpace(filters.BizInfo))
                query = query.Where(a => a.BizInfo.Contains(filters.BizInfo));

            if (!string.IsNullOrWhiteSpace(filters.BusinessId))
                query = query.Where(a => filters.BusinessId.Equals(a.UserId));

            if (!string.IsNullOrWhiteSpace(filters.AreaCode))
            {
                var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.AreaCode);
                query = query.Where(a => type_areaName.AreaName.Equals(a.Area));
            }

            return query;
        }

        /// <summary>
        /// 获取异常统计（预警级别数量）
        /// </summary>
        public async Task<AbnormalStatisticsDto> GetAbnormalStatisticsAsync(AbnormalPoolFilters filters)
        {
            var query = await BuildFilteredQueryAsync(filters);

            // 先按 WarningLevel 分组并聚合统计
            var groupedStats = await query
                .GroupBy(a => a.WarningLevel)
                .Select(g => new
                {
                    Level = g.Key,
                    Count = g.Count(),
                    InstallCount = g.Count(a => a.BizType == "Install"),
                    MaintainCount = g.Count(a => a.BizType == "Maintain"),
                    DispatchedCount = g.Count(a => a.DispatchStatus == "Unassigned"),
                    NotDispatchedCount = g.Count(a => a.DispatchStatus == "Assigned"),
                    InstallDispatchedCount = g.Count(a => a.BizType == "Install" && a.DispatchStatus == "Assigned"),
                    InstallNotDispatchedCount = g.Count(a => a.BizType == "Install" && a.DispatchStatus == "Unassigned"),
                    MaintainDispatchedCount = g.Count(a => a.BizType == "Maintain" && a.DispatchStatus == "Assigned"),
                    MaintainNotDispatchedCount = g.Count(a => a.BizType == "Maintain" && a.DispatchStatus == "Unassigned")
                })
                .ToListAsync();

            // 总计
            var totalStats = await query
                .GroupBy(a => 1) // 把所有数据分为一组
                .Select(g => new
                {
                    Count = g.Count(),
                    InstallCount = g.Count(a => a.BizType == "Install"),
                    MaintainCount = g.Count(a => a.BizType == "Maintain"),
                    DispatchedCount = g.Count(a => a.DispatchStatus == "Unassigned"),
                    NotDispatchedCount = g.Count(a => a.DispatchStatus == "Assigned"),
                    InstallDispatchedCount = g.Count(a => a.BizType == "Install" && a.DispatchStatus == "Assigned"),
                    InstallNotDispatchedCount = g.Count(a => a.BizType == "Install" && a.DispatchStatus == "Unassigned"),
                    MaintainDispatchedCount = g.Count(a => a.BizType == "Maintain" && a.DispatchStatus == "Assigned"),
                    MaintainNotDispatchedCount = g.Count(a => a.BizType == "Maintain" && a.DispatchStatus == "Unassigned")
                })
                .FirstOrDefaultAsync() ?? new { Count = 0, InstallCount = 0, MaintainCount = 0, DispatchedCount = 0, NotDispatchedCount = 0, InstallDispatchedCount = 0, InstallNotDispatchedCount = 0, MaintainDispatchedCount = 0, MaintainNotDispatchedCount = 0 };

            AbnormalStatisticsDto stats = new()
            {
                TotalCount = totalStats.Count,
                TotalInstallAbnormal = totalStats.InstallCount,
                TotalMaintainAbnormal = totalStats.MaintainCount,
                TotalDispatched = totalStats.DispatchedCount,
                TotalNotDispatched = totalStats.NotDispatchedCount,
                TotalInstallDispatched = totalStats.InstallDispatchedCount,
                TotalInstallNotDispatched = totalStats.InstallNotDispatchedCount,
                TotalMaintainDispatched = totalStats.MaintainDispatchedCount,
                TotalMaintainNotDispatched = totalStats.MaintainNotDispatchedCount,

                Level1Count = groupedStats.FirstOrDefault(x => x.Level == 1)?.Count ?? 0,
                Level1InstallAbnormal = groupedStats.FirstOrDefault(x => x.Level == 1)?.InstallCount ?? 0,
                Level1MaintainAbnormal = groupedStats.FirstOrDefault(x => x.Level == 1)?.MaintainCount ?? 0,
                Level1Dispatched = groupedStats.FirstOrDefault(x => x.Level == 1)?.DispatchedCount ?? 0,
                Level1NotDispatched = groupedStats.FirstOrDefault(x => x.Level == 1)?.NotDispatchedCount ?? 0,
                Level1InstallDispatched = groupedStats.FirstOrDefault(x => x.Level == 1)?.InstallDispatchedCount ?? 0,
                Level1InstallNotDispatched = groupedStats.FirstOrDefault(x => x.Level == 1)?.InstallNotDispatchedCount ?? 0,
                Level1MaintainDispatched = groupedStats.FirstOrDefault(x => x.Level == 1)?.MaintainDispatchedCount ?? 0,
                Level1MaintainNotDispatched = groupedStats.FirstOrDefault(x => x.Level == 1)?.MaintainNotDispatchedCount ?? 0,

                Level2Count = groupedStats.FirstOrDefault(x => x.Level == 2)?.Count ?? 0,
                Level2InstallAbnormal = groupedStats.FirstOrDefault(x => x.Level == 2)?.InstallCount ?? 0,
                Level2MaintainAbnormal = groupedStats.FirstOrDefault(x => x.Level == 2)?.MaintainCount ?? 0,
                Level2Dispatched = groupedStats.FirstOrDefault(x => x.Level == 2)?.DispatchedCount ?? 0,
                Level2NotDispatched = groupedStats.FirstOrDefault(x => x.Level == 2)?.NotDispatchedCount ?? 0,
                Level2InstallDispatched = groupedStats.FirstOrDefault(x => x.Level == 2)?.InstallDispatchedCount ?? 0,
                Level2InstallNotDispatched = groupedStats.FirstOrDefault(x => x.Level == 2)?.InstallNotDispatchedCount ?? 0,
                Level2MaintainDispatched = groupedStats.FirstOrDefault(x => x.Level == 2)?.MaintainDispatchedCount ?? 0,
                Level2MaintainNotDispatched = groupedStats.FirstOrDefault(x => x.Level == 2)?.MaintainNotDispatchedCount ?? 0,

                Level3Count = groupedStats.FirstOrDefault(x => x.Level == 3)?.Count ?? 0,
                Level3InstallAbnormal = groupedStats.FirstOrDefault(x => x.Level == 3)?.InstallCount ?? 0,
                Level3MaintainAbnormal = groupedStats.FirstOrDefault(x => x.Level == 3)?.MaintainCount ?? 0,
                Level3Dispatched = groupedStats.FirstOrDefault(x => x.Level == 3)?.DispatchedCount ?? 0,
                Level3NotDispatched = groupedStats.FirstOrDefault(x => x.Level == 3)?.NotDispatchedCount ?? 0,
                Level3InstallDispatched = groupedStats.FirstOrDefault(x => x.Level == 3)?.InstallDispatchedCount ?? 0,
                Level3InstallNotDispatched = groupedStats.FirstOrDefault(x => x.Level == 3)?.InstallNotDispatchedCount ?? 0,
                Level3MaintainDispatched = groupedStats.FirstOrDefault(x => x.Level == 3)?.MaintainDispatchedCount ?? 0,
                Level3MaintainNotDispatched = groupedStats.FirstOrDefault(x => x.Level == 3)?.MaintainNotDispatchedCount ?? 0,
            };

            return stats;
        }


        /// <summary>
        /// 获取首页异常汇总（业务类型、派单状态）
        /// </summary>
        public async Task<AbnormalSummaryDto> GetAbnormalSummaryAsync(AbnormalPoolFilters filters)
        {
            var query = await BuildFilteredQueryAsync(filters);

            return new AbnormalSummaryDto
            {
                InstallCount = await query.CountAsync(a => a.BizType == "Install"),
                MaintainCount = await query.CountAsync(a => a.BizType == "Maintain"),
                UnassignedCount = await query.CountAsync(a => a.DispatchStatus == "Unassigned"),
                AssignedCount = await query.CountAsync(a => a.DispatchStatus == "Assigned")
            };
        }

        /// <summary>
        /// 获取异常详情
        /// </summary>
        public async Task<AbnormalPoolDetailDto> GetAbnormalDetailAsync(string id, string userId)
        {
            var abnormal = await _context.AbnormalPool
                .FirstOrDefaultAsync(a => a.Id == id);

            if (abnormal == null)
                return null;

            var detail = _mapper.Map<AbnormalPoolDetailDto>(abnormal);

            var remarks = await _context.AbnormalRemark
                .Where(r => r.AbnormalId == id)
                .OrderBy(r => r.CreatedTime)
                .ToListAsync();
            if (remarks.Count > 0){
                detail.Remarks = _mapper.Map<List<AbnormalRemarkDto>>(remarks);
            }

            return detail;
        }

        /// <summary>
        /// 添加异常说明
        /// </summary>
        public async Task<StatusDto> AddAbnormalRemarkAsync(AbnormalRemarkAddDto dto, string userName)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.AbnormalId))
                    return new StatusDto { Success = false, Message = "参数错误" };

                var abnormal = await _context.AbnormalPool.FirstOrDefaultAsync(a => a.Id == dto.AbnormalId);
                if (abnormal == null)
                    return new StatusDto { Success = false, Message = "未找到异常记录" };

                var remark = new AbnormalRemarkEntity
                {
                    AbnormalId = dto.AbnormalId,
                    RoleType = dto.RoleType,
                    Content = dto.Content,
                    CreatedBy = userName,
                    CreatedTime = DateTime.Now
                };

                await _context.AbnormalRemark.AddAsync(remark);

                // 说明状态流转：
                // - 默认新入池为 PendingExplain（协调/技服待说明）
                // - 协调/技服提交说明后必须选择是否需要业务介入：需要->PendingBusinessExplain，不需要->Explained
                // - 业务提交说明后：Explained
                if (dto.RoleType == "协调" || dto.RoleType == "技服")
                {
                    if (!dto.NeedBusinessExplain.HasValue)
                        return new StatusDto { Success = false, Message = "请先选择是否需要业务介入说明" };

                    abnormal.ExplainStatus = dto.NeedBusinessExplain.Value ? "PendingBusinessExplain" : "Explained";
                    abnormal.UpdatedTime = DateTime.Now;
                    _context.AbnormalPool.Update(abnormal);
                }
                else if (dto.RoleType == "业务")
                {
                    abnormal.ExplainStatus = "Explained";
                    abnormal.UpdatedTime = DateTime.Now;
                    _context.AbnormalPool.Update(abnormal);
                }

                await _context.SaveChangesAsync();

                return new StatusDto { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "添加异常说明失败");
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 批量添加异常说明
        /// </summary>
        public async Task<StatusDto> BatchAddAbnormalRemarkAsync(AbnormalRemarkBatchAddDto dto, string userId)
        {
            try
            {
                var remarks = dto.AbnormalIds.Select(id => new AbnormalRemarkEntity
                {
                    AbnormalId = id,
                    RoleType = dto.RoleType,
                    Content = dto.Content,
                    CreatedBy = userId,
                    CreatedTime = DateTime.Now
                }).ToList();

                await _context.AbnormalRemark.AddRangeAsync(remarks);
                await _context.SaveChangesAsync();

                return new StatusDto { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量添加异常说明失败");
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 手动关闭异常
        /// </summary>
        public async Task<StatusDto> CloseAbnormalAsync(string id, string userId)
        {
            try
            {
                var abnormal = await _context.AbnormalPool
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (abnormal == null)
                    return new StatusDto { Success = false, Message = "未找到异常记录" };

                abnormal.IsClosed = true;
                abnormal.CloseReason = "Manual";
                abnormal.UpdatedTime = DateTime.Now;

                _context.AbnormalPool.Update(abnormal);
                await _context.SaveChangesAsync();

                return new StatusDto { Success = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "手动关闭异常失败");
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

    }
}

