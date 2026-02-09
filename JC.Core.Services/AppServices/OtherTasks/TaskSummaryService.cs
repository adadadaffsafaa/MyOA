using JC.Core.Data;
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.OtherTasks;
using JC.Core.Models.Filters.OtherTasks;
using JC.Core.Models.OtherTasks;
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

        public TaskSummaryService(MySQLContext context, ITaskTypeRoleConfigService taskTypeRoleConfigService)
        {
            _context = context;
            _taskTypeRoleConfigService = taskTypeRoleConfigService;
        }

        /// <summary>
        /// 获取任务汇总数据（按角色分组）
        /// </summary>
        public async Task<List<TaskSummaryByRoleDto>> GetTaskSummaryByRoleAsync()
        {
            // 获取所有配置的角色
            var roleConfigs = await _context.TaskTypeRoleConfig
                .Where(x => !x.IsDeleted)
                .GroupBy(x => new { x.RoleId, x.RoleName })
                .Select(g => new { g.Key.RoleId, g.Key.RoleName })
                .ToListAsync();

            var result = new List<TaskSummaryByRoleDto>();

            foreach (var roleConfig in roleConfigs)
            {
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
                        // 常规任务：统计未处理的数量（客服处理状态或财务处理状态为未处理）
                        pendingCount = await _context.RoutineTask
                            .Where(x => !x.IsDeleted && 
                                       x.TaskType == config.TaskType &&
                                       x.CustomerHandleState == "未处理" )
                            .CountAsync();
                    }
                    else if (config.TaskCategory == "ChangeTask")
                    {
                        // 变更任务：统计待处理的数量
                        pendingCount = await _context.ExitWebTask
                            .Where(x => !x.IsDeleted && 
                                       x.TaskType == config.TaskType &&
                                       x.HandleState == "待处理")
                            .CountAsync();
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

            // 构建查询条件
            var query = _context.RoutineTask
                .Where(x => !x.IsDeleted && x.TaskType == filters.TaskType);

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
                query = query.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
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

            // 构建查询条件
            var query = _context.ExitWebTask
                .Where(x => !x.IsDeleted && 
                           x.TaskType == filters.TaskType &&
                           x.HandleState == "待处理");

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

