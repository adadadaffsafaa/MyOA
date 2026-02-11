using JC.Core.Data;
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.OtherTasks;
using JC.Core.Models.Filters.OtherTasks;
using JC.Core.Models.OtherTasks;
using JC.CoreInterfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.OtherTasks
{
    /// <summary>
    /// 任务汇总服务实现
    /// </summary>
    public class TaskSummaryService : ITaskSummaryService
    {
        private readonly MySQLContext _context;
        private readonly ITaskTypeRoleConfigService _taskTypeRoleConfigService;
        private readonly IRoleService _roleService;

        public TaskSummaryService(MySQLContext context, ITaskTypeRoleConfigService taskTypeRoleConfigService, IRoleService roleService)
        {
            _context = context;
            _taskTypeRoleConfigService = taskTypeRoleConfigService;
            _roleService = roleService;
        }

        /// <summary>
        /// 获取任务汇总数据（按角色分组）
        /// </summary>
        public async Task<List<TaskSummaryByRoleDto>> GetTaskSummaryByRoleAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return new List<TaskSummaryByRoleDto>();
            }

            // 获取用户信息
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

            if (user == null)
            {
                return new List<TaskSummaryByRoleDto>();
            }

            // 判断用户是否是部门总监、客服主管、超级管理员
            bool isSuperAdmin = user.IsSuperMan || await _roleService.IsPossessRoleNameAsync(userId, "超级管理员");
            bool isDepartmentDirector = await _roleService.IsPossessRoleNameAsync(userId, "部门总监");
            bool isCustomerServiceManager = await _roleService.IsPossessRoleNameAsync(userId, "客服主管");

            // 如果用户是部门总监、客服主管或超级管理员，返回所有板块的全部数据
            bool canViewAllData = isSuperAdmin || isDepartmentDirector || isCustomerServiceManager;

            List<string> allowedRoleIds = null;
            if (!canViewAllData)
            {
                // 获取用户拥有的角色ID列表
                allowedRoleIds = await _context.UserRoles
                    .Where(ur => !ur.IsDeleted && ur.UserId == userId)
                    .Select(ur => ur.RoleId)
                    .ToListAsync();
            }

            // 获取所有配置的角色（不过滤，包括用户没有拥有的角色）
            var allRoleConfigs = await _context.TaskTypeRoleConfig
                .Where(x => !x.IsDeleted)
                .GroupBy(x => new { x.RoleId, x.RoleName })
                .Select(g => new { g.Key.RoleId, g.Key.RoleName })
                .ToListAsync();

            var result = new List<TaskSummaryByRoleDto>();

            foreach (var roleConfig in allRoleConfigs)
            {
                // 判断用户是否拥有该角色
                bool hasRole = canViewAllData || (allowedRoleIds != null && allowedRoleIds.Contains(roleConfig.RoleId));

                // 获取该角色配置的所有任务类型
                var taskTypeConfigs = await _context.TaskTypeRoleConfig
                    .Where(x => !x.IsDeleted && x.RoleId == roleConfig.RoleId)
                    .Select(x => new { x.TaskCategory, x.TaskType })
                    .Distinct()
                    .ToListAsync();

                var taskTypeSummaries = new List<TaskTypeSummaryDto>();

                foreach (var config in taskTypeConfigs)
                {
                    int pendingCount = 0;

                    if (config.TaskCategory == "RoutineTask")
                    {
                        // 常规任务：统计未处理的数量
                        var query = _context.RoutineTask
                            .Where(x => !x.IsDeleted && 
                                       x.TaskType == config.TaskType &&
                                       x.CustomerHandleState == "未处理");

                        // 如果用户没有拥有该角色，只统计下单人是该用户的数据
                        if (!hasRole)
                        {
                            query = query.Where(x => x.OaOperator == user.RealName);
                        }

                        pendingCount = await query.CountAsync();
                    }
                    else if (config.TaskCategory == "ChangeTask")
                    {
                        // 变更任务：统计待处理的数量
                        var query = _context.ExitWebTask
                            .Where(x => !x.IsDeleted && 
                                       x.TaskType == config.TaskType &&
                                       x.HandleState == "待处理");

                        // 如果用户没有拥有该角色，只统计下单人（Creator）是该用户的数据
                        if (!hasRole)
                        {
                            query = query.Where(x => x.Creator == user.RealName);
                        }

                        pendingCount = await query.CountAsync();
                    }

                    if (pendingCount > 0)
                    {
                        taskTypeSummaries.Add(new TaskTypeSummaryDto
                        {
                            TaskCategory = config.TaskCategory,
                            TaskType = config.TaskType,
                            PendingCount = pendingCount
                        });
                    }
                }

                if (taskTypeSummaries.Any())
                {
                    result.Add(new TaskSummaryByRoleDto
                    {
                        RoleId = roleConfig.RoleId,
                        RoleName = roleConfig.RoleName,
                        TaskTypeSummaries = taskTypeSummaries
                    });
                }
            }

            return result;
        }

        /// <summary>
        /// 根据查询条件获取常规任务列表（未处理）
        /// </summary>
        public async Task<PagedResult<TaskDetailDto>> GetRoutineTaskDetailListAsync(TaskSummaryFilters filters)
        {
            if (filters == null || string.IsNullOrWhiteSpace(filters.TaskType))
            {
                return new PagedResult<TaskDetailDto>
                {
                    rows = new List<TaskDetailDto>(),
                    page = filters?.page ?? 1,
                    pagesize = filters?.rows ?? 15,
                    records = 0
                };
            }

            var page = filters.page > 0 ? filters.page : 1;
            var rows = filters.rows > 0 ? filters.rows : 15;

            // 权限过滤逻辑
            bool canViewAllData = false;
            bool hasRole = false;
            string userRealName = null;

            if (!string.IsNullOrWhiteSpace(filters.UserId))
            {
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                    .FirstOrDefaultAsync(u => u.Id == filters.UserId && !u.IsDeleted);

                if (user != null)
                {
                    userRealName = user.RealName;

                    // 判断用户是否是部门总监、客服主管、超级管理员
                    bool isSuperAdmin = user.IsSuperMan || await _roleService.IsPossessRoleNameAsync(filters.UserId, "超级管理员");
                    bool isDepartmentDirector = await _roleService.IsPossessRoleNameAsync(filters.UserId, "部门总监");
                    bool isCustomerServiceManager = await _roleService.IsPossessRoleNameAsync(filters.UserId, "客服主管");

                    canViewAllData = isSuperAdmin || isDepartmentDirector || isCustomerServiceManager;

                    // 如果用户不是管理员，判断用户是否拥有该角色
                    if (!canViewAllData && !string.IsNullOrWhiteSpace(filters.RoleId))
                    {
                        hasRole = await _context.UserRoles
                            .AnyAsync(ur => !ur.IsDeleted && ur.UserId == filters.UserId && ur.RoleId == filters.RoleId);
                    }
                }
            }

            // 构建查询条件
            var query = _context.RoutineTask
                .Where(x => !x.IsDeleted && x.TaskType == filters.TaskType);

            // 权限过滤：如果用户没有拥有该角色且不是管理员，只查看下单人是该用户的数据
            if (!canViewAllData && !hasRole && !string.IsNullOrWhiteSpace(userRealName))
            {
                query = query.Where(x => x.OaOperator == userRealName);
            }

            // 添加其他查询条件
            if (!string.IsNullOrWhiteSpace(filters.CostomerUnit))
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (!string.IsNullOrWhiteSpace(filters.CostomerName))
            {
                query = query.Where(x => x.CostomerName.Contains(filters.CostomerName));
            }
            if (!string.IsNullOrWhiteSpace(filters.CostomerType))
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.CostomerType);
                if (type_costomerType != null)
                {
                    query = query.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
                }
            }
            if (!string.IsNullOrWhiteSpace(filters.Bussiness))
            {
                query = query.Where(x => x.Bussiness.Contains(filters.Bussiness));
            }
            if (!string.IsNullOrWhiteSpace(filters.Creator))
            {
                query = query.Where(x => x.Creator.Contains(filters.Creator));
            }
            if (!string.IsNullOrWhiteSpace(filters.CustomerHandleState))
            {
                query = query.Where(x => x.CustomerHandleState == filters.CustomerHandleState);
            }
            if (!string.IsNullOrWhiteSpace(filters.FinanceHandleState))
            {
                query = query.Where(x => x.FinanceHandleState == filters.FinanceHandleState);
            }
            if (filters.OrdertimeStart.HasValue)
            {
                query = query.Where(x => x.CreateDateTime >= filters.OrdertimeStart.Value);
            }
            if (filters.OrdertimeEnd.HasValue)
            {
                query = query.Where(x => x.CreateDateTime <= filters.OrdertimeEnd.Value);
            }
            if (!string.IsNullOrWhiteSpace(filters.TaskDescribe))
            {
                query = query.Where(x => x.TaskDescribe != null && x.TaskDescribe.Contains(filters.TaskDescribe));
            }

            // 只查询未处理的任务（客服处理状态或财务处理状态为未处理）
            query = query.Where(x => x.CustomerHandleState == "未处理");

            var querySelect = query
                .OrderByDescending(x => x.CreateDateTime)
                .Select(x => new TaskDetailDto
                {
                    Id = x.Id,
                    TaskCategory = "RoutineTask",
                    TaskType = x.TaskType,
                    CostomerUnit = x.CostomerUnit,
                    CostomerName = x.CostomerName,
                    CostomerType = x.CostomerType,
                    Bussiness = x.Bussiness,
                    CreateDateTime = x.CreateDateTime,
                    Creator = x.Creator,
                    CustomerHandleState = x.CustomerHandleState,
                    FinanceHandleState = x.FinanceHandleState,
                    TaskDescribe = x.TaskDescribe
                });

            return await querySelect.PagingAsync(page, rows);
        }

        /// <summary>
        /// 根据查询条件获取变更任务列表（未处理）
        /// </summary>
        public async Task<PagedResult<TaskDetailDto>> GetChangeTaskDetailListAsync(TaskSummaryFilters filters)
        {
            if (filters == null || string.IsNullOrWhiteSpace(filters.TaskType))
            {
                return new PagedResult<TaskDetailDto>
                {
                    rows = new List<TaskDetailDto>(),
                    page = filters?.page ?? 1,
                    pagesize = filters?.rows ?? 15,
                    records = 0
                };
            }

            var page = filters.page > 0 ? filters.page : 1;
            var rows = filters.rows > 0 ? filters.rows : 15;

            // 权限过滤逻辑
            bool canViewAllData = false;
            bool hasRole = false;
            string userRealName = null;

            if (!string.IsNullOrWhiteSpace(filters.UserId))
            {
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                    .FirstOrDefaultAsync(u => u.Id == filters.UserId && !u.IsDeleted);

                if (user != null)
                {
                    userRealName = user.RealName;

                    // 判断用户是否是部门总监、客服主管、超级管理员
                    bool isSuperAdmin = user.IsSuperMan || await _roleService.IsPossessRoleNameAsync(filters.UserId, "超级管理员");
                    bool isDepartmentDirector = await _roleService.IsPossessRoleNameAsync(filters.UserId, "部门总监");
                    bool isCustomerServiceManager = await _roleService.IsPossessRoleNameAsync(filters.UserId, "客服主管");

                    canViewAllData = isSuperAdmin || isDepartmentDirector || isCustomerServiceManager;

                    // 如果用户不是管理员，判断用户是否拥有该角色
                    if (!canViewAllData && !string.IsNullOrWhiteSpace(filters.RoleId))
                    {
                        hasRole = await _context.UserRoles
                            .AnyAsync(ur => !ur.IsDeleted && ur.UserId == filters.UserId && ur.RoleId == filters.RoleId);
                    }
                }
            }

            // 构建查询条件
            var query = _context.ExitWebTask
                .Where(x => !x.IsDeleted && 
                           x.TaskType == filters.TaskType &&
                           x.HandleState == "待处理");

            // 权限过滤：如果用户没有拥有该角色且不是管理员，只查看下单人（Creator）是该用户的数据
            if (!canViewAllData && !hasRole && !string.IsNullOrWhiteSpace(userRealName))
            {
                query = query.Where(x => x.Creator == userRealName);
            }

            // 添加其他查询条件
            if (!string.IsNullOrWhiteSpace(filters.CostomerUnit))
            {
                query = query.Where(x => x.CostomerUnit != null && x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (!string.IsNullOrWhiteSpace(filters.CostomerType))
            {
                query = query.Where(x => x.CostomerType == filters.CostomerType);
            }
            if (!string.IsNullOrWhiteSpace(filters.CarNum))
            {
                query = query.Where(x => x.CarNum != null && x.CarNum.Contains(filters.CarNum));
            }
            if (!string.IsNullOrWhiteSpace(filters.TerminalID))
            {
                query = query.Where(x => x.TerminalID != null && x.TerminalID.Contains(filters.TerminalID));
            }
            if (!string.IsNullOrWhiteSpace(filters.BelongingBusinessId))
            {
                query = query.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
            }
            if (!string.IsNullOrWhiteSpace(filters.Creator))
            {
                query = query.Where(x => x.Creator != null && x.Creator.Contains(filters.Creator));
            }
            if (filters.StartCreateDateTime.HasValue)
            {
                query = query.Where(x => x.CreateDateTime >= filters.StartCreateDateTime.Value);
            }
            if (filters.EndCreateDateTime.HasValue)
            {
                query = query.Where(x => x.CreateDateTime <= filters.EndCreateDateTime.Value);
            }

            // 先获取所有批次ID
            var batchIds = await query
                .Select(x => x.BatchPlaceOrderId)
                .Distinct()
                .ToListAsync();

            var total = batchIds.Count;
            var skip = (page - 1) * rows;
            var pagedBatchIds = batchIds.Skip(skip).Take(rows).ToList();

            // 获取每个批次的第一条记录（用于显示）
            var batchTasks = new List<TaskDetailDto>();

            foreach (var batchId in pagedBatchIds)
            {
                var firstTask = await query
                    .Where(x => x.BatchPlaceOrderId == batchId)
                    .OrderBy(x => x.CreateDateTime)
                    .FirstOrDefaultAsync();

                if (firstTask != null)
                {
                    // 统计该批次的车辆数量
                    var carCount = await query
                        .Where(x => x.BatchPlaceOrderId == batchId)
                        .CountAsync();

                    batchTasks.Add(new TaskDetailDto
                    {
                        Id = firstTask.BatchPlaceOrderId, // 使用批次ID作为标识
                        TaskCategory = "ChangeTask",
                        TaskType = firstTask.TaskType,
                        CostomerUnit = firstTask.CostomerUnit,
                        CostomerType = firstTask.CostomerType,
                        Bussiness = firstTask.BelongingBusiness,
                        CreateDateTime = firstTask.CreateDateTime,
                        Creator = firstTask.Creator,
                        HandleState = firstTask.HandleState,
                        CarNum = firstTask.CarNum,
                        CarCount = carCount
                    });
                }
            }

            return new PagedResult<TaskDetailDto>
            {
                rows = batchTasks,
                page = page,
                pagesize = rows,
                records = total
            };
        }
    }
}

