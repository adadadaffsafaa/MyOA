using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Hangfire;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.AbnormalDaily;
using JC.Core.Data.Entity.logging;
using JC.Core.Data.Entity.Sys;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.AbnormalDaily;
using JC.Core.Interfaces.Notifications;
using JC.Core.Interfaces.Sys;
using JC.Core.Models;
using JC.Core.Models.AbnormalDaily;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.AbnormalDaily;
using JC.Core.Models.Notifications;
using JC.CoreInterfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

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
        private readonly INotificationService _notificationService;
        private readonly ILogger<AbnormalPoolService> _logger;
        private readonly INotificationConfigService _notificationConfigService;

        public AbnormalPoolService(
            MySQLContext context,
            IMapper mapper,
            IRoleService roleService,
            ILogger<AbnormalPoolService> logger,
            INotificationConfigService notificationConfigService,
            INotificationService notificationService)
        {
            _context = context;
            _mapper = mapper;
            _roleService = roleService;
            _logger = logger;
            _notificationConfigService = notificationConfigService;
            _notificationService = notificationService;
        }

        /// <summary>
        /// 扫描异常（定时任务调用）
        /// </summary>
        [DisableConcurrentExecution(2400)]
        public async Task<StatusDto> ScanAbnormalAsync()
        {
            var now = DateTime.Now;
            var scanStartTime = now;

            var rules = await _context.WarningRule
                .Where(r => r.IsEnabled)
                .OrderByDescending(r => r.Priority)
                .ThenBy(r => r.WarningLevel)
                .ToListAsync();

            await ScanInstallAbnormalAsync(now, rules);
            await ScanMaintainAbnormalAsync(now, rules);

            // 处理升级预警推送
            await ProcessWarningUpgradeNotificationsAsync(scanStartTime);

            return new StatusDto { Success = true };
        }

        /// <summary>
        /// 扫描安装单异常
        /// </summary>
        private async Task ScanInstallAbnormalAsync(DateTime now, List<WarningRuleEntity> rules)
        {
            var installs = await _context.Install
                .Where(i => !i.IsDeleted && i.Iscomplete != "是" && i.YNTechnologyScene)
                .ToListAsync();

            var bizIds = installs.Select(x => x.Id).ToList();
            var abnormalDict = await _context.AbnormalPool
                .Where(a => bizIds.Contains(a.BizId) && a.BizType == "Install")
                .ToDictionaryAsync(a => a.BizId);

            var installIdList = installs.Select(x => x.Id).ToList();
            var cKSIMInfos = await _context.CKSIMInfo.Where(x => !x.IsDeleted && installIdList.Contains(x.InstallID) && x.JSYNComplete == "已结单").ToListAsync();
            var installFinishCountDict = cKSIMInfos
                                         .GroupBy(x => x.InstallID)
                                         .ToDictionary(g => g.Key, g => g.Count());

            var bussinessList = installs.GroupBy(x => x.Bussiness).Select(x => x.Key).ToList();
            var userList = await _context.Users.Where(x=>!x.IsDeleted && bussinessList.Contains(x.RealName)).ToListAsync();

            foreach (var install in installs)
            {
                var user = userList.FirstOrDefault(x => x.RealName == install.Bussiness);
                var businessId = user?.Id;

                installFinishCountDict.TryGetValue(install.Id, out var cKSIMInfoCount);

                var bizId = install.Id;
                var dispatchStatus = GetDispatchStatusForInstall(install);
                var overdueHours = CalculateOverdueHours(install.CreateDateTime, now);
                var customerType = install.CostomerType;
                var warningLevel = MatchWarningLevel(rules, "Install", dispatchStatus, overdueHours, null, customerType);
                var currentStatus = cKSIMInfoCount >= install.PlanInstalledQuantity ? "未结单" : "未安装完";
                abnormalDict.TryGetValue(bizId, out var abnormal);

                if (abnormal == null)
                {
                    if (warningLevel != null)
                    {
                        // 场景A：业务未完成 + 不存在异常 - 新增
                        abnormal = new AbnormalPoolEntity
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            BizId = bizId,
                            BizType = "Install",
                            WarningLevel = warningLevel,
                            OverdueHours = overdueHours,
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
                }
                else if (!abnormal.IsClosed)
                {
                    // 场景B：异常存在 + 业务未完成 - 仅Update
                    var oldWarningLevel = abnormal.WarningLevel;
                    var matchedRule = MatchWarningRule(rules, "Install", dispatchStatus, overdueHours, null, customerType);
                    
                    abnormal.WarningLevel = warningLevel;
                    abnormal.OverdueHours = overdueHours;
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

                    // 检测预警级别升级并记录
                    if (oldWarningLevel.HasValue && warningLevel.HasValue && warningLevel.Value < oldWarningLevel.Value)
                    {
                        var upgrade = new WarningUpgradeEntity
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            AbnormalId = abnormal.Id,
                            BizId = bizId,
                            BizType = "Install",
                            OldWarningLevel = oldWarningLevel.Value,
                            NewWarningLevel = warningLevel.Value,
                            WarningRuleId = matchedRule?.Id,
                            CustomerInfo = install.Costomerunit,
                            CreatedTime = now
                        };
                        await _context.WarningUpgrade.AddAsync(upgrade);
                    }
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

            var bizIds = maintains.Select(x => x.Id).ToList();
            var abnormalDict = await _context.AbnormalPool
                .Where(a => bizIds.Contains(a.BizId) && a.BizType == "Maintain")
                .ToDictionaryAsync(a => a.BizId);

            var bussinessList = maintains.GroupBy(x => x.Creator).Select(x => x.Key).ToList();
            var userList = await _context.Users.Where(x => !x.IsDeleted && bussinessList.Contains(x.RealName)).ToListAsync();
                
            foreach (var maintain in maintains)
            {
                var user = userList.FirstOrDefault(x => x.RealName == maintain.Creator);
                var businessId = user?.Id;

                var bizId = maintain.Id;
                var dispatchStatus = maintain.IsMaintain == "已安排" ? "Assigned" : "Unassigned"; ;
                var overdueHours = CalculateOverdueHours(maintain.CreateDateTime, now);
                var customerLevel = maintain.CostomerLevel;
                var warningLevel = MatchWarningLevel(rules, "Maintain", dispatchStatus, overdueHours, customerLevel);
                var currentStatus = maintain.IsOver == "已完成" ? "未结单" : "未完成";
                abnormalDict.TryGetValue(bizId, out var abnormal);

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
                            OverdueHours = overdueHours,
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
                    var oldWarningLevel = abnormal.WarningLevel;
                    var matchedRule = MatchWarningRule(rules, "Maintain", dispatchStatus, overdueHours, customerLevel);
                    
                    abnormal.WarningLevel = warningLevel;
                    abnormal.OverdueHours = overdueHours;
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

                    // 检测预警级别升级并记录
                    if (oldWarningLevel.HasValue && warningLevel.HasValue && warningLevel.Value < oldWarningLevel.Value)
                    {
                        var upgrade = new WarningUpgradeEntity
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            AbnormalId = abnormal.Id,
                            BizId = bizId,
                            BizType = "Maintain",
                            OldWarningLevel = oldWarningLevel.Value,
                            NewWarningLevel = warningLevel.Value,
                            WarningRuleId = matchedRule?.Id,
                            CustomerInfo = maintain.CarNum,
                            CreatedTime = now
                        };
                        await _context.WarningUpgrade.AddAsync(upgrade);
                    }
                }
            }

            await _context.SaveChangesAsync();
        }


        /// <summary>
        /// 批量新增维护单异常数据
        /// </summary>
        /// <param name="newMaintains">新增维护单列表</param>
        /// <param name="rules">预警规则列表</param>
        public async Task BatchScanMaintainNewAbnormalAsync(List<MaintainDataEntity> newMaintains)
        {
            var rules = await GetEnabledRulesAsync("Maintain");
            await BatchScanMaintainNewAbnormalAsync(newMaintains, rules);
        }

        private async Task BatchScanMaintainNewAbnormalAsync(List<MaintainDataEntity> newMaintains, List<WarningRuleEntity> rules)
        {
            if (newMaintains == null || newMaintains.Count == 0)
                return;

            var now = DateTime.Now;

            // 获取新增维护单的 BizId 列表
            var maintainIds = newMaintains.Select(x => x.Id).ToList();

            // 查询已有异常，避免重复新增
            var existingAbnormals = await _context.AbnormalPool
                .Where(a => maintainIds.Contains(a.BizId) && a.BizType == "Maintain")
                .ToListAsync();

            // 获取创建人对应的用户信息
            var creatorList = newMaintains.Select(x => x.Creator).Distinct().ToList();
            var userList = await _context.Users
                .Where(u => !u.IsDeleted && creatorList.Contains(u.RealName))
                .ToListAsync();

            foreach (var maintain in newMaintains)
            {
                // 如果异常已经存在，跳过
                if (existingAbnormals.Any(a => a.BizId == maintain.Id))
                    continue;

                var user = userList.FirstOrDefault(u => u.RealName == maintain.Creator);
                var businessId = user?.Id;

                var dispatchStatus = maintain.IsMaintain == "已安排" ? "Assigned" : "Unassigned";
                var overdueHours = CalculateOverdueHours(maintain.CreateDateTime, now);
                var customerLevel = maintain.CostomerLevel;

                // 匹配预警规则
                var warningLevel = MatchWarningLevel(rules, "Maintain", dispatchStatus, overdueHours, customerLevel);

                // 业务当前状态
                var currentStatus = maintain.IsOver == "已完成" ? "未结单" : "未完成";

                // 如果匹配到规则，则新增异常
                if (warningLevel != null)
                {
                    var abnormal = new AbnormalPoolEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        BizId = maintain.Id,
                        BizType = "Maintain",
                        WarningLevel = warningLevel,
                        OverdueHours = overdueHours,
                        CurrentStatus = currentStatus,
                        DispatchStatus = dispatchStatus,
                        ExplainStatus = "PendingExplain",
                        FirstAbnormalTime = now,
                        LastScanTime = now,
                        IsClosed = false,
                        Area = maintain.Area,
                        UserId = businessId,
                        UserName = maintain.Creator,
                        BizInfo = maintain.CarNum,
                        CreatedTime = now,
                        UpdatedTime = now
                    };

                    await _context.AbnormalPool.AddAsync(abnormal);
                }
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 新增维护单异常数据
        /// </summary>
        /// <param name="maintain">新增维护单实体</param>
        /// <param name="rules">预警规则列表</param>
        public async Task ScanMaintainNewAbnormalAsync(MaintainDataEntity maintain)
        {
            var rules = await GetEnabledRulesAsync("Maintain");
            await ScanMaintainNewAbnormalAsync(maintain, rules);
        }

        private async Task ScanMaintainNewAbnormalAsync(MaintainDataEntity maintain, List<WarningRuleEntity> rules)
        {
            if (maintain == null)
                return;

            var now = DateTime.Now;

            // 判断该维护单是否已经存在异常
            var existingAbnormal = await _context.AbnormalPool
                .FirstOrDefaultAsync(a => a.BizId == maintain.Id && a.BizType == "Maintain");

            if (existingAbnormal != null)
                return; // 已存在异常，跳过

            // 获取创建人对应的用户信息
            var user = await _context.Users
                .Where(u => !u.IsDeleted && u.RealName == maintain.Creator)
                .FirstOrDefaultAsync();
            var businessId = user?.Id;

            var dispatchStatus = maintain.IsMaintain == "已安排" ? "Assigned" : "Unassigned";
            var overdueHours = CalculateOverdueHours(maintain.CreateDateTime, now);
            var customerLevel = maintain.CostomerLevel;

            // 匹配预警规则（可扩展客户类型/区域/分钟级 SLA）
            var warningLevel = MatchWarningLevel(rules, "Maintain", dispatchStatus, overdueHours, customerLevel);

            // 业务当前状态
            var currentStatus = maintain.IsOver == "已完成" ? "未结单" : "未完成";

            if (warningLevel != null)
            {
                var abnormal = new AbnormalPoolEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    BizId = maintain.Id,
                    BizType = "Maintain",
                    WarningLevel = warningLevel,
                    OverdueHours = overdueHours,
                    CurrentStatus = currentStatus,
                    DispatchStatus = dispatchStatus,
                    ExplainStatus = "PendingExplain",
                    FirstAbnormalTime = now,
                    LastScanTime = now,
                    IsClosed = false,
                    Area = maintain.Area,
                    UserId = businessId,
                    UserName = maintain.Creator,
                    BizInfo = maintain.CarNum,
                    CreatedTime = now,
                    UpdatedTime = now
                };

                await _context.AbnormalPool.AddAsync(abnormal);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// 批量新增安装单异常数据
        /// </summary>
        /// <param name="newInstalls">新增安装单列表</param>
        /// <param name="rules">预警规则列表</param>
        public async Task BatchScanInstallNewAbnormalAsync(List<InstallEntity> newInstalls)
        {
            var rules = await GetEnabledRulesAsync("Install");
            await BatchScanInstallNewAbnormalAsync(newInstalls, rules);
        }

        private async Task BatchScanInstallNewAbnormalAsync(List<InstallEntity> newInstalls, List<WarningRuleEntity> rules)
        {
            if (newInstalls == null || newInstalls.Count == 0)
                return;

            var now = DateTime.Now;
            var installIds = newInstalls.Select(i => i.Id).ToList();

            // 查询已存在异常，避免重复新增
            var existingAbnormals = await _context.AbnormalPool
                .Where(a => installIds.Contains(a.BizId) && a.BizType == "Install")
                .ToListAsync();

            // 获取业务用户信息
            var bussinessList = newInstalls.Select(i => i.Bussiness).Distinct().ToList();
            var userList = await _context.Users
                .Where(u => !u.IsDeleted && bussinessList.Contains(u.RealName))
                .ToListAsync();

            // 获取结单信息
            var cKSIMInfos = await _context.CKSIMInfo
                .Where(x => !x.IsDeleted && installIds.Contains(x.InstallID) && x.JSYNComplete == "已结单")
                .ToListAsync();

            foreach (var install in newInstalls)
            {
                // 如果异常已存在，跳过
                if (existingAbnormals.Any(a => a.BizId == install.Id))
                    continue;

                var user = userList.FirstOrDefault(u => u.RealName == install.Bussiness);
                var businessId = user?.Id;

                var dispatchStatus = GetDispatchStatusForInstall(install);
                var cKSIMCount = cKSIMInfos.Count(x => x.InstallID == install.Id);
                var overdueHours = CalculateOverdueHours(install.CreateDateTime, now);
                var customerType = install.CostomerType;
                var warningLevel = MatchWarningLevel(rules, "Install", dispatchStatus, overdueHours, null, customerType);
                var currentStatus = cKSIMCount >= install.PlanInstalledQuantity ? "未结单" : "未安装完";

                if (warningLevel != null)
                {
                    var abnormal = new AbnormalPoolEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        BizId = install.Id,
                        BizType = "Install",
                        WarningLevel = warningLevel,
                        OverdueHours = overdueHours,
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
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 新增安装单异常数据
        /// </summary>
        /// <param name="install">新增安装单实体</param>
        /// <param name="rules">预警规则列表</param>
        public async Task ScanInstallNewAbnormalAsync(InstallEntity install)
        {
            var rules = await GetEnabledRulesAsync("Install");
            await ScanInstallNewAbnormalAsync(install, rules);
        }

        private async Task ScanInstallNewAbnormalAsync(InstallEntity install, List<WarningRuleEntity> rules)
        {
            if (install == null)
                return;

            var now = DateTime.Now;

            // 判断异常是否已存在
            var existingAbnormal = await _context.AbnormalPool
                .FirstOrDefaultAsync(a => a.BizId == install.Id && a.BizType == "Install");

            if (existingAbnormal != null)
                return;

            // 获取业务用户信息
            var user = await _context.Users
                .Where(u => !u.IsDeleted && u.RealName == install.Bussiness)
                .FirstOrDefaultAsync();
            var businessId = user?.Id;

            // 获取结单数量
            var cKSIMCount = await _context.CKSIMInfo
                .CountAsync(x => !x.IsDeleted && x.InstallID == install.Id && x.JSYNComplete == "已结单");

            var dispatchStatus = GetDispatchStatusForInstall(install);
            var overdueHours = CalculateOverdueHours(install.CreateDateTime, now);
            var customerType = install.CostomerType;
            var warningLevel = MatchWarningLevel(rules, "Install", dispatchStatus, overdueHours, null, customerType);
            var currentStatus = cKSIMCount >= install.PlanInstalledQuantity ? "未结单" : "未安装完";

            if (warningLevel != null)
            {
                var abnormal = new AbnormalPoolEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    BizId = install.Id,
                    BizType = "Install",
                    WarningLevel = warningLevel,
                    OverdueHours = overdueHours,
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
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// 计算超期小时数（精确到时分）
        /// </summary>
        private double CalculateOverdueHours(DateTime? startTime, DateTime now)
        {
            if (!startTime.HasValue)
                return 0;

            return (now - startTime.Value).TotalHours;
        }

        private async Task<List<WarningRuleEntity>> GetEnabledRulesAsync(string bizType)
        {
            return await _context.WarningRule
                .Where(r => r.IsEnabled && r.BizType == bizType)
                .OrderByDescending(r => r.Priority)
                .ThenBy(r => r.WarningLevel)
                .ToListAsync();
        }

        /// <summary>
        /// 计算超期小时数（从字符串时间，精确到时分）
        /// </summary>
        private double CalculateOverdueHours(string timeStr, DateTime now)
        {
            if (string.IsNullOrWhiteSpace(timeStr))
                return 0;

            if (DateTime.TryParse(timeStr, out var time))
                return (now - time).TotalHours;

            return 0;
        }

        /// <summary>
        /// 匹配预警级别（维护单根据客户级别，安装单根据客户类型）
        /// </summary>
        private int? MatchWarningLevel(
            List<WarningRuleEntity> rules,
            string bizType,
            string dispatchStatus,
            double overdueHours,
            string customerLevel = null,
            string customerType = null)
        {
            var matchedRule = MatchWarningRule(rules, bizType, dispatchStatus, overdueHours, customerLevel, customerType);
            return matchedRule?.WarningLevel;
        }

        /// <summary>
        /// 匹配预警规则实体（维护单根据客户级别，安装单根据客户类型）
        /// </summary>
        private WarningRuleEntity MatchWarningRule(
            List<WarningRuleEntity> rules,
            string bizType,
            string dispatchStatus,
            double overdueHours,
            string customerLevel = null,
            string customerType = null)
        {
            // 公共基础条件：只判断"是否有资格"
            var baseQuery = rules.Where(r =>
                r.BizType == bizType
                && r.DispatchStatus == dispatchStatus
                && r.OverdueHours.HasValue
                && r.OverdueHours.Value <= overdueHours
            );

            WarningRuleEntity matchedRule = null;

            if (bizType == "Maintain")
            {
                matchedRule = baseQuery
                    .Select(r => new
                    {
                        Rule = r,
                        CustomerMatched =
                            !string.IsNullOrWhiteSpace(customerLevel)
                            && !string.IsNullOrWhiteSpace(r.CustomerLevel)
                            && MatchCustomerLevel(r.CustomerLevel, customerLevel)
                    })
                    .OrderByDescending(x => x.Rule.OverdueHours)   // ① 超期越严重越优先
                    .ThenBy(x => x.Rule.WarningLevel)              // ② 级别越高越优先（1最严重）
                    .ThenByDescending(x => x.CustomerMatched)      // ③ 精确客户级别优先
                    .ThenByDescending(x => x.Rule.Priority)        // ④ 人工优先级
                    .Select(x => x.Rule)
                    .FirstOrDefault();
            }
            else if (bizType == "Install")
            {
                matchedRule = baseQuery
                    .Select(r => new
                    {
                        Rule = r,
                        CustomerMatched =
                            !string.IsNullOrWhiteSpace(customerType)
                            && !string.IsNullOrWhiteSpace(r.CustomerType)
                            && MatchCustomerType(r.CustomerType, customerType)
                    })
                    .OrderByDescending(x => x.Rule.OverdueHours)   // ① 超期越严重越优先
                    .ThenBy(x => x.Rule.WarningLevel)              // ② 级别越高越优先
                    .ThenByDescending(x => x.CustomerMatched)      // ③ 精确客户类型优先
                    .ThenByDescending(x => x.Rule.Priority)        // ④ 人工优先级
                    .Select(x => x.Rule)
                    .FirstOrDefault();
            }

            return matchedRule;
        }

        /// <summary>
        /// 匹配客户级别（支持多选值校验）
        /// </summary>
        private bool MatchCustomerLevel(string ruleCustomerLevel, string businessCustomerLevel)
        {
            // 规则为空，匹配所有客户级别
            if (string.IsNullOrWhiteSpace(ruleCustomerLevel))
                return true;

            // 业务客户级别为空，不匹配（规则有值但业务没有）
            if (string.IsNullOrWhiteSpace(businessCustomerLevel))
                return false;

            // 规则中的多个客户级别（逗号分隔）
            var ruleLevels = ruleCustomerLevel.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .ToList();

            // 业务客户级别（单个值）
            var businessLevel = businessCustomerLevel.Trim();

            // 判断业务客户级别是否在规则的多个值中
            return ruleLevels.Any(rt => rt.Equals(businessLevel, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 匹配客户类型（支持多选值校验）
        /// </summary>
        private bool MatchCustomerType(string ruleCustomerType, string businessCustomerType)
        {
            // 规则为空，匹配所有客户类型
            if (string.IsNullOrWhiteSpace(ruleCustomerType))
                return true;

            // 业务客户类型为空，不匹配（规则有值但业务没有）
            if (string.IsNullOrWhiteSpace(businessCustomerType))
                return false;

            // 规则中的多个客户类型（逗号分隔）
            var ruleTypes = ruleCustomerType.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .ToList();

            // 业务客户类型（单个值）
            var businessType = businessCustomerType.Trim();

            // 判断业务客户类型是否在规则的多个值中
            return ruleTypes.Any(rt => rt.Equals(businessType, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 安装单派单状态三态：未派单 / 已派单 / 未响应
        /// </summary>
        private string GetDispatchStatusForInstall(InstallEntity install)
        {
            // 只要已派单，直接认为已分配
            if (string.Equals(install.IsdistributeLeaflets, "是", StringComparison.OrdinalIgnoreCase))
                return "Assigned";

            // 未派单才关心是否有响应
            if (install.Historicalfollowup.IsBlank())
                return "NoResponse";

            return "Unassigned";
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

                // 获取业务数据以获取客户级别或客户类型
                string customerLevel = null;
                string customerType = null;
                double overdueHours = 0;
                if (bizType == "Install")
                {
                    var install = await _context.Install.FirstOrDefaultAsync(i => i.Id == bizId);
                    if (install != null)
                    {
                        customerType = install.CostomerType;
                        overdueHours = CalculateOverdueHours(install.CreateDateTime, now);
                    }
                }
                else if (bizType == "Maintain")
                {
                    var maintain = await _context.MaintainData.FirstOrDefaultAsync(m => m.Id == bizId);
                    if (maintain != null)
                    {
                        customerLevel = maintain.CostomerLevel;
                        overdueHours = CalculateOverdueHours(maintain.CreateDateTime, now);
                    }
                }
                
                abnormal.DispatchStatus = "Assigned";
                abnormal.CurrentStatus = "Assigned";
                abnormal.WarningLevel = MatchWarningLevel(rules, bizType, "Assigned", overdueHours, customerLevel, customerType);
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

                // 获取业务数据以获取客户级别或客户类型
                string customerLevel = null;
                string customerType = null;
                double overdueHours = 0;
                if (bizType == "Install")
                {
                    var install = await _context.Install.FirstOrDefaultAsync(i => i.Id == bizId);
                    if (install != null)
                    {
                        customerType = install.CostomerType;
                        overdueHours = CalculateOverdueHours(install.CreateDateTime, now);
                    }
                }
                else if (bizType == "Maintain")
                {
                    var maintain = await _context.MaintainData.FirstOrDefaultAsync(m => m.Id == bizId);
                    if (maintain != null)
                    {
                        customerLevel = maintain.CostomerLevel;
                        overdueHours = CalculateOverdueHours(maintain.CreateDateTime, now);
                    }
                }
                
                abnormal.DispatchStatus = "Unassigned";
                abnormal.WarningLevel = MatchWarningLevel(rules, bizType, "Unassigned", overdueHours, customerLevel, customerType);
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
                   .ThenByDescending(a => a.OverdueHours)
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
                    OverdueHours = a.OverdueHours,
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
                    AbnormalTime = m.AbnormalTime,
                };

            if (!string.IsNullOrWhiteSpace(filters.CostomerType))
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.CostomerType);
                query = query.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
            }

            if (!string.IsNullOrWhiteSpace(filters.CostomerLevel))
            {
                var type_costomerLevel = await _context.CostomerType.FirstOrDefaultAsync(m => m.Id == filters.CostomerLevel);
                query = query.Where(x => x.CostomerLevel.Contains(type_costomerLevel.CostomerType));
            }

            if (!string.IsNullOrWhiteSpace(filters.CostomerName))
                query = query.Where(a => a.CostomerName.Contains(filters.CostomerName));

            if (!string.IsNullOrWhiteSpace(filters.CarNum))
                query = query.Where(a => a.CarNum.Contains(filters.CarNum));

            if (!string.IsNullOrWhiteSpace(filters.AbnormalType))
            {
                var type_AbnormalType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.AbnormalType);
                query = query.Where(x => x.AbnormalType.Contains(type_AbnormalType.TypeName));
            }

            if (filters.RecorderTimeStart != null && filters.RecorderTimeStart == null)
                query = query.Where(a=> a.CreateTime >= filters.RecorderTimeStart);

            if (filters.RecorderTimeEnd != null && filters.RecorderTimeEnd == null)
                query = query.Where(a => a.CreateTime <= filters.RecorderTimeEnd);

            if (String.IsNullOrEmpty(filters.sidx))
            {
                query = query.OrderByDescending(a => a.WarningLevel).ThenByDescending(a => a.OverdueHours);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    query = QueryableExtensions.ApplySorting(query, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], false);
                }
                else
                {
                    query = QueryableExtensions.ApplySorting(query, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], true);
                }
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            var queryList = query.Skip(skip).Take(filters.rows).ToList();

            var areaList = queryList.GroupBy(x => x.Area).Select(x => x.Key).ToList();
            var distributionAreaList = await _context.DistributionArea
                              .Where(x => !x.IsDeleted && areaList.Contains(x.AreaName)).ToListAsync();
            var distAreas = distributionAreaList.GroupBy(x => x.XJAreaName).Select(x => x.Key).ToList();
            var userListRaw = await _context.Users
                              .Where(x => !x.IsDeleted && x.NotificationArea != null)
                              .ToListAsync();

            foreach (var item in queryList)
            {
                NormalizeMaintainAbnormalDto(
                    item,
                    distributionAreaList,
                    userListRaw
                );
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
                    OverdueHours = a.OverdueHours,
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

            if (!string.IsNullOrWhiteSpace(filters.CostomerType))
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.CostomerType);
                query = query.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
            }

            if (!string.IsNullOrWhiteSpace(filters.CostomerName))
                query = query.Where(a => a.CostomerName.Contains(filters.CostomerName));

            if (filters.RecorderTimeStart != null && filters.RecorderTimeStart == null)
                query = query.Where(a => a.CreateTime >= filters.RecorderTimeStart);

            if (filters.RecorderTimeEnd != null && filters.RecorderTimeEnd == null)
                query = query.Where(a => a.CreateTime <= filters.RecorderTimeEnd);

            if (String.IsNullOrEmpty(filters.sidx))
            {
                query = query.OrderByDescending(a => a.WarningLevel).ThenByDescending(a => a.OverdueHours);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    query = QueryableExtensions.ApplySorting(query, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], false);
                }
                else
                {
                    query = QueryableExtensions.ApplySorting(query, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], true);
                }
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            var queryList = query.Skip(skip).Take(filters.rows).ToList();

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
                NormalizeInstallAbnormalDto(
                    item,
                    distributionAreaList,
                    userListRaw,
                    cKSIMInfoCountDict
                );
            }

            return new PagedResult<AbnormalPoolDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        private void NormalizeMaintainAbnormalDto(
            AbnormalPoolDto item,
            List<DistributionAreaEntity> distributionAreas,
            List<UserEntity> users)
        {
            item.AbnormalTimeString = item.AbnormalTime?.ToString("yyyy-MM-dd");
            item.WarningLevelText = GetWarningLevelText(item.WarningLevel);
            item.OverdueTimeText = FormatOverdueTime(item.OverdueHours);
            item.ExplainStatusText = GetExplainStatusText(item.ExplainStatus);

            item.DispatchStatusText = GetMaintainDispatchStatusText(
                item.DispatchStatus,
                item.DutyMan
            );

            item.MaintainMess = GetLastFollowup(item.MaintainMess);
            item.Coordinate = ResolveCoordinate(item.Area, distributionAreas, users);
        }

        private void NormalizeInstallAbnormalDto(
            AbnormalPoolDto item,
            List<DistributionAreaEntity> distributionAreaList,
            List<UserEntity> userListRaw,
            Dictionary<string, int> installedCountDict)
        {
            // ① 预警级别文本
            item.WarningLevelText = GetWarningLevelText(item.WarningLevel);

            // ② 超期时间文本
            item.OverdueTimeText = FormatOverdueTime(item.OverdueHours);

            // ③ 派单状态文本
            item.DispatchStatusText = GetDispatchStatusText(item.DispatchStatus);

            // ④ 说明状态文本
            item.ExplainStatusText = GetExplainStatusText(item.ExplainStatus);

            // ⑤ 历史跟进（只取最后一条）
            item.Historicalfollowup = GetLastFollowup(item.Historicalfollowup);

            // ⑥ 协调人 / 坐标人
            item.Coordinate = ResolveCoordinate(
                item.Area,
                distributionAreaList,
                userListRaw
            );

            // ⑦ 安装数量计算
            installedCountDict.TryGetValue(item.BizId, out int alreadyInstalled);
            item.AlreadyInstalledQuantity = alreadyInstalled;
            item.NotYetInstalledQuantity = item.PlanInstalledQuantity - alreadyInstalled;
        }

        private static string GetMaintainDispatchStatusText(string status, string dutyMan)
        {
            var text = status switch
            {
                "Assigned" => "已派单",
                "Unassigned" => "未派单",
                _ => status ?? ""
            };

            if (!string.IsNullOrWhiteSpace(dutyMan))
            {
                text += "/" + dutyMan;
            }

            return text;
        }

        private static string FormatOverdueTime(double? overdueHours)
        {
            if (!overdueHours.HasValue || overdueHours <= 0)
                return "0分钟";

            var totalMinutes = (int)Math.Round(overdueHours.Value * 60);
            var days = totalMinutes / (24 * 60);
            var hours = (totalMinutes % (24 * 60)) / 60;
            var minutes = totalMinutes % 60;

            var parts = new List<string>();
            if (days > 0) parts.Add($"{days}天");
            if (hours > 0) parts.Add($"{hours}小时");
            if (minutes > 0) parts.Add($"{minutes}分钟");

            return parts.Count > 0 ? string.Join("", parts) : "0分钟";
        }

        private static string GetWarningLevelText(int? level)
        {
            return level switch
            {
                1 => "一级",
                2 => "二级",
                3 => "三级",
                _ => ""
            };
        }
        private static string GetDispatchStatusText(string status)
        {
            return status switch
            {
                "Assigned" => "已派单",
                "Unassigned" => "未派单",
                "NoResponse" => "未响应",
                _ => status ?? ""
            };
        }

        private static string GetExplainStatusText(string status)
        {
            return status switch
            {
                "PendingExplain" => "待说明",
                "PendingBusinessExplain" => "待业务说明",
                "Explained" => "已说明",
                _ => ""
            };
        }

        private static string GetLastFollowup(string followup)
        {
            if (string.IsNullOrWhiteSpace(followup))
                return "";

            return followup
                .Split("\r\n", StringSplitOptions.RemoveEmptyEntries)
                .LastOrDefault() ?? "";
        }

        private static string ResolveCoordinate(
            string area,
            List<DistributionAreaEntity> distributionAreas,
            List<UserEntity> users)
        {
            if (string.IsNullOrWhiteSpace(area))
                return "";

            var distArea = distributionAreas.FirstOrDefault(x => x.AreaName == area);
            if (distArea == null)
                return "";

            var user = users.FirstOrDefault(u =>
                !string.IsNullOrWhiteSpace(u.NotificationArea) &&
                u.NotificationArea
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Any(a => a.Trim() == distArea.XJAreaName));

            return user?.RealName ?? "";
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
                    InstallNoResponseCount = g.Count(a => a.BizType == "Install" && a.DispatchStatus == "NoResponse"),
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
                    InstallNoResponseCount = g.Count(a => a.BizType == "Install" && a.DispatchStatus == "NoResponse"),
                    MaintainDispatchedCount = g.Count(a => a.BizType == "Maintain" && a.DispatchStatus == "Assigned"),
                    MaintainNotDispatchedCount = g.Count(a => a.BizType == "Maintain" && a.DispatchStatus == "Unassigned")
                })
                .FirstOrDefaultAsync() ?? new { Count = 0, InstallCount = 0, MaintainCount = 0, DispatchedCount = 0, NotDispatchedCount = 0, InstallDispatchedCount = 0, InstallNotDispatchedCount = 0, InstallNoResponseCount = 0, MaintainDispatchedCount = 0, MaintainNotDispatchedCount = 0 };

            AbnormalStatisticsDto stats = new()
            {
                TotalCount = totalStats.Count,
                TotalInstallAbnormal = totalStats.InstallCount,
                TotalMaintainAbnormal = totalStats.MaintainCount,
                TotalDispatched = totalStats.DispatchedCount,
                TotalNotDispatched = totalStats.NotDispatchedCount,
                TotalInstallDispatched = totalStats.InstallDispatchedCount,
                TotalInstallNotDispatched = totalStats.InstallNotDispatchedCount,
                TotalInstallNoResponse = totalStats.InstallNoResponseCount,
                TotalMaintainDispatched = totalStats.MaintainDispatchedCount,
                TotalMaintainNotDispatched = totalStats.MaintainNotDispatchedCount,

                Level1Count = groupedStats.FirstOrDefault(x => x.Level == 1)?.Count ?? 0,
                Level1InstallAbnormal = groupedStats.FirstOrDefault(x => x.Level == 1)?.InstallCount ?? 0,
                Level1MaintainAbnormal = groupedStats.FirstOrDefault(x => x.Level == 1)?.MaintainCount ?? 0,
                Level1Dispatched = groupedStats.FirstOrDefault(x => x.Level == 1)?.DispatchedCount ?? 0,
                Level1NotDispatched = groupedStats.FirstOrDefault(x => x.Level == 1)?.NotDispatchedCount ?? 0,
                Level1InstallDispatched = groupedStats.FirstOrDefault(x => x.Level == 1)?.InstallDispatchedCount ?? 0,
                Level1InstallNotDispatched = groupedStats.FirstOrDefault(x => x.Level == 1)?.InstallNotDispatchedCount ?? 0,
                Level1InstallNoResponse = groupedStats.FirstOrDefault(x => x.Level == 1)?.InstallNoResponseCount ?? 0,
                Level1MaintainDispatched = groupedStats.FirstOrDefault(x => x.Level == 1)?.MaintainDispatchedCount ?? 0,
                Level1MaintainNotDispatched = groupedStats.FirstOrDefault(x => x.Level == 1)?.MaintainNotDispatchedCount ?? 0,

                Level2Count = groupedStats.FirstOrDefault(x => x.Level == 2)?.Count ?? 0,
                Level2InstallAbnormal = groupedStats.FirstOrDefault(x => x.Level == 2)?.InstallCount ?? 0,
                Level2MaintainAbnormal = groupedStats.FirstOrDefault(x => x.Level == 2)?.MaintainCount ?? 0,
                Level2Dispatched = groupedStats.FirstOrDefault(x => x.Level == 2)?.DispatchedCount ?? 0,
                Level2NotDispatched = groupedStats.FirstOrDefault(x => x.Level == 2)?.NotDispatchedCount ?? 0,
                Level2InstallDispatched = groupedStats.FirstOrDefault(x => x.Level == 2)?.InstallDispatchedCount ?? 0,
                Level2InstallNotDispatched = groupedStats.FirstOrDefault(x => x.Level == 2)?.InstallNotDispatchedCount ?? 0,
                Level2InstallNoResponse = groupedStats.FirstOrDefault(x => x.Level == 2)?.InstallNoResponseCount ?? 0,
                Level2MaintainDispatched = groupedStats.FirstOrDefault(x => x.Level == 2)?.MaintainDispatchedCount ?? 0,
                Level2MaintainNotDispatched = groupedStats.FirstOrDefault(x => x.Level == 2)?.MaintainNotDispatchedCount ?? 0,

                Level3Count = groupedStats.FirstOrDefault(x => x.Level == 3)?.Count ?? 0,
                Level3InstallAbnormal = groupedStats.FirstOrDefault(x => x.Level == 3)?.InstallCount ?? 0,
                Level3MaintainAbnormal = groupedStats.FirstOrDefault(x => x.Level == 3)?.MaintainCount ?? 0,
                Level3Dispatched = groupedStats.FirstOrDefault(x => x.Level == 3)?.DispatchedCount ?? 0,
                Level3NotDispatched = groupedStats.FirstOrDefault(x => x.Level == 3)?.NotDispatchedCount ?? 0,
                Level3InstallDispatched = groupedStats.FirstOrDefault(x => x.Level == 3)?.InstallDispatchedCount ?? 0,
                Level3InstallNotDispatched = groupedStats.FirstOrDefault(x => x.Level == 3)?.InstallNotDispatchedCount ?? 0,
                Level3InstallNoResponse = groupedStats.FirstOrDefault(x => x.Level == 3)?.InstallNoResponseCount ?? 0,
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
        /// 获取待业务说明数量（首页“待我说明”汇总）
        /// </summary>
        public async Task<int> GetPendingBusinessExplainCountAsync(AbnormalPoolFilters filters)
        {
            var query = await BuildFilteredQueryAsync(filters);
            return await query.CountAsync(a => a.ExplainStatus == "PendingBusinessExplain");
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
                    if (dto.NeedBusinessExplain.Value)
                    {
                        string notificationType = "AbnormalRemark";
                        var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                        if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                        {
                            await _notificationConfigService.SendNotificationError(config, notificationType);
                        }
                        else
                        {
                            var sendMessage = config.MessageTemplate?
                                        .Replace("{BizType}", abnormal.BizType == "Install" ? "安装单" : "维护单")
                                        .Replace("{WarningLevel}", abnormal.WarningLevel + "级预警")
                                        .Replace("{BizInfo}", abnormal.BizInfo ?? "")
                                        .Replace("{ContentName}", userName)
                                        .Replace("{Content}", dto.Content);
                            await _notificationConfigService.SendNotificationToUserAsync(config, sendMessage, abnormal.UserName, abnormal.UserId);
                        }
                    }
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

        /// <summary>
        /// 处理升级预警推送
        /// </summary>
        private async Task ProcessWarningUpgradeNotificationsAsync(DateTime scanStartTime)
        {
            try
            {
                // 查询未推送的升级预警
                var upgrades = await _context.WarningUpgrade
                    .Where(u => !u.IsPushed)
                    .ToListAsync();

                if (!upgrades.Any())
                    return;

                // 按升级类型和业务类型分组统计
                // 三级升二级：OldWarningLevel=3, NewWarningLevel=2
                // 二级升一级：OldWarningLevel=2, NewWarningLevel=1
                var level3To2 = upgrades.Where(u => u.OldWarningLevel == 3 && u.NewWarningLevel == 2).ToList();
                var level2To1 = upgrades.Where(u => u.OldWarningLevel == 2 && u.NewWarningLevel == 1).ToList();

                var now = DateTime.Now;

                // 处理三级升二级的推送（安装和维护分开推送）
                if (level3To2.Any())
                {
                    var install3To2 = level3To2.Where(u => u.BizType == "Install").ToList();
                    var maintain3To2 = level3To2.Where(u => u.BizType == "Maintain").ToList();

                    if (install3To2.Any())
                    {
                        await SendUpgradeNotificationAsync("WarningUpgradeLevel3To2", install3To2, now);
                    }

                    if (maintain3To2.Any())
                    {
                        await SendUpgradeNotificationAsync("WarningUpgradeLevel3To2", maintain3To2, now);
                    }
                }

                // 处理二级升一级的推送（安装和维护分开推送）
                if (level2To1.Any())
                {
                    var install2To1 = level2To1.Where(u => u.BizType == "Install").ToList();
                    var maintain2To1 = level2To1.Where(u => u.BizType == "Maintain").ToList();

                    if (install2To1.Any())
                    {
                        await SendUpgradeNotificationAsync("WarningUpgradeLevel2To1", install2To1, now);
                    }

                    if (maintain2To1.Any())
                    {
                        await SendUpgradeNotificationAsync("WarningUpgradeLevel2To1", maintain2To1, now);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "处理升级预警推送失败");
            }
        }

        /// <summary>
        /// 发送升级预警通知
        /// </summary>
        private async Task SendUpgradeNotificationAsync(string notificationType, List<WarningUpgradeEntity> upgrades, DateTime pushTime)
        {
            try
            {
                if (!upgrades.Any())
                    return;

                // 获取通知配置
                var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);
                if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                {
                    _logger.LogWarning($"升级预警通知配置不存在或未启用: {notificationType}");
                    return;
                }

                // 生成消息内容
                var firstUpgrade = upgrades.First();
                var bizTypeText = firstUpgrade.BizType == "Install" ? "安装" : "维护";
                var message = $"{bizTypeText}异常单有{upgrades.Count}条预警数据由{GetLevelText(firstUpgrade.OldWarningLevel.Value)}升级为了{GetLevelText(firstUpgrade.NewWarningLevel)}预警，请及时处理！";

                // 将升级预警ID列表序列化为JSON，存储在Content中
                var upgradeIds = upgrades.Select(u => u.Id).ToList();
                var upgradeIdsJson = Newtonsoft.Json.JsonConvert.SerializeObject(upgradeIds);
                var fullContent = $"{message}|UPGRADE_IDS:{upgradeIdsJson}";

                // 发送通知（需要自定义发送方法，以便在Content中存储ID列表）
                await SendUpgradeNotificationWithIdsAsync(config, message, fullContent, upgrades, pushTime);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"发送升级预警通知失败: {notificationType}");
            }
        }

        /// <summary>
        /// 发送升级预警通知（带ID列表）
        /// </summary>
        private async Task SendUpgradeNotificationWithIdsAsync(
            NotificationConfigDto config, 
            string displayMessage, 
            string fullContent,
            List<WarningUpgradeEntity> upgrades, 
            DateTime pushTime)
        {
            try
            {
                foreach (var user in config.Users)
                {
                    var logId = Guid.NewGuid().ToString("N");

                    var logEntity = new JC.Core.Data.Entity.logging.NotificationLogEntity
                    {
                        Id = logId,
                        UserId = user.UserId,
                        UserRealName = user.UserRealName,
                        NotificationType = config.NotificationType,
                        Title = config.Title,
                        Content = fullContent, // 存储完整内容（包含ID列表）
                        PlaySound = config.PlaySound,
                        ShowNotification = config.ShowNotification,
                        Status = "Queued",
                        IsRead = false,
                        CreatedTime = DateTime.Now
                    };

                    try
                    {
                        var result = await _notificationService.SendNotificationToUserAsync(
                            userId: user.UserId,
                            title: config.Title,
                            message: displayMessage, // 显示消息（不包含ID列表）
                            type: config.Type ?? "warning",
                            playSound: config.PlaySound,
                            showNotification: config.ShowNotification,
                            logId: logId
                        );

                        logEntity.Status = result.Success
                            ? (result.UserConnected ? "Success" : "Queued")
                            : "Failed";

                        if (logEntity.Status == "Failed")
                        {
                            logEntity.IsRead = null;
                        }

                        logEntity.ErrorMessage = result.ErrorMessage;
                    }
                    catch (Exception ex)
                    {
                        logEntity.Status = "Failed";
                        logEntity.IsRead = null;
                        logEntity.ErrorMessage = ex.Message;
                        _logger.LogError(ex, $"向用户 {user.UserId} 发送升级预警通知时发生异常");
                    }
                    finally
                    {
                        await _context.NotificationLog.AddAsync(logEntity);
                    }
                }

                await _context.SaveChangesAsync();

                // 更新推送状态
                foreach (var upgrade in upgrades)
                {
                    upgrade.IsPushed = true;
                    upgrade.PushedTime = pushTime;
                    _context.WarningUpgrade.Update(upgrade);
                }
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "发送升级预警通知（带ID列表）失败");
            }
        }

        /// <summary>
        /// 获取预警级别文本
        /// </summary>
        private string GetLevelText(int level)
        {
            return level switch
            {
                1 => "一级",
                2 => "二级",
                3 => "三级",
                _ => level.ToString()
            };
        }

        /// <summary>
        /// 获取升级预警详情列表
        /// </summary>
        public async Task<PagedResult<WarningUpgradeDto>> GetWarningUpgradeListAsync(WarningUpgradeFilters filters)
        {
            var query = _context.WarningUpgrade.AsQueryable();

            // 应用过滤条件
            if (!string.IsNullOrWhiteSpace(filters.BizType))
                query = query.Where(u => u.BizType == filters.BizType);

            if (filters.OldWarningLevel.HasValue)
                query = query.Where(u => u.OldWarningLevel == filters.OldWarningLevel.Value);

            if (filters.NewWarningLevel.HasValue)
                query = query.Where(u => u.NewWarningLevel == filters.NewWarningLevel.Value);

            if (filters.IsPushed.HasValue)
                query = query.Where(u => u.IsPushed == filters.IsPushed.Value);

            // 升级类型过滤
            if (!string.IsNullOrWhiteSpace(filters.UpgradeType))
            {
                if (filters.UpgradeType == "3To2")
                    query = query.Where(u => u.OldWarningLevel == 3 && u.NewWarningLevel == 2);
                else if (filters.UpgradeType == "2To1")
                    query = query.Where(u => u.OldWarningLevel == 2 && u.NewWarningLevel == 1);
            }

            // 关键字搜索（客户信息）
            if (!string.IsNullOrWhiteSpace(filters.keywords))
                query = query.Where(u => u.CustomerInfo != null && u.CustomerInfo.Contains(filters.keywords));

            var total = await query.CountAsync();

            // 排序
            query = query.OrderByDescending(u => u.CreatedTime);

            // 分页
            var entities = await query
                .Skip((filters.page - 1) * filters.rows)
                .Take(filters.rows)
                .ToListAsync();

            // 转换为DTO
            var dtos = entities.Select(u => new WarningUpgradeDto
            {
                Id = u.Id,
                AbnormalId = u.AbnormalId,
                BizId = u.BizId,
                BizType = u.BizType,
                BizTypeText = u.BizType == "Install" ? "安装" : "维护",
                OldWarningLevel = u.OldWarningLevel,
                OldWarningLevelText = u.OldWarningLevel.HasValue ? GetLevelText(u.OldWarningLevel.Value) : "",
                NewWarningLevel = u.NewWarningLevel,
                NewWarningLevelText = GetLevelText(u.NewWarningLevel),
                WarningRuleId = u.WarningRuleId,
                CustomerInfo = u.CustomerInfo,
                CreatedTime = u.CreatedTime,
                IsPushed = u.IsPushed,
                PushedTime = u.PushedTime
            }).ToList();

            return new PagedResult<WarningUpgradeDto>
            {
                rows = dtos,
                records = total,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 根据通知日志ID获取升级预警详情列表
        /// </summary>
        public async Task<PagedResult<WarningUpgradeDto>> GetWarningUpgradeListByNotificationLogIdAsync(string notificationLogId)
        {
            if (string.IsNullOrWhiteSpace(notificationLogId))
                return new PagedResult<WarningUpgradeDto> { rows = new List<WarningUpgradeDto>(), records = 0, page = 1, pagesize = 20 };

            // 查询通知日志
            var notificationLog = await _context.NotificationLog
                .FirstOrDefaultAsync(n => n.Id == notificationLogId);

            if (notificationLog == null || string.IsNullOrWhiteSpace(notificationLog.Content))
                return new PagedResult<WarningUpgradeDto> { rows = new List<WarningUpgradeDto>(), records = 0, page = 1, pagesize = 20 };

            // 从Content中解析升级预警ID列表
            List<string> upgradeIds = null;
            if (notificationLog.Content.Contains("|UPGRADE_IDS:"))
            {
                var parts = notificationLog.Content.Split(new[] { "|UPGRADE_IDS:" }, StringSplitOptions.None);
                if (parts.Length > 1)
                {
                    try
                    {
                        upgradeIds = JsonConvert.DeserializeObject<List<string>>(parts[1]);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"解析升级预警ID列表失败: {notificationLogId}");
                        return new PagedResult<WarningUpgradeDto> { rows = new List<WarningUpgradeDto>(), records = 0, page = 1, pagesize = 20 };
                    }
                }
            }

            if (upgradeIds == null || !upgradeIds.Any())
                return new PagedResult<WarningUpgradeDto> { rows = new List<WarningUpgradeDto>(), records = 0, page = 1, pagesize = 20 };

            // 根据ID列表查询升级预警数据
            var entities = await _context.WarningUpgrade
                .Where(u => upgradeIds.Contains(u.Id))
                .OrderByDescending(u => u.CreatedTime)
                .ToListAsync();

            // 转换为DTO
            var dtos = entities.Select(u => new WarningUpgradeDto
            {
                Id = u.Id,
                AbnormalId = u.AbnormalId,
                BizId = u.BizId,
                BizType = u.BizType,
                BizTypeText = u.BizType == "Install" ? "安装" : "维护",
                OldWarningLevel = u.OldWarningLevel,
                OldWarningLevelText = u.OldWarningLevel.HasValue ? GetLevelText(u.OldWarningLevel.Value) : "",
                NewWarningLevel = u.NewWarningLevel,
                NewWarningLevelText = GetLevelText(u.NewWarningLevel),
                WarningRuleId = u.WarningRuleId,
                CustomerInfo = u.CustomerInfo,
                CreatedTime = u.CreatedTime,
                IsPushed = u.IsPushed,
                PushedTime = u.PushedTime
            }).ToList();

            return new PagedResult<WarningUpgradeDto>
            {
                rows = dtos,
                records = dtos.Count,
                page = 1,
                pagesize = dtos.Count
            };
        }

    }
}

