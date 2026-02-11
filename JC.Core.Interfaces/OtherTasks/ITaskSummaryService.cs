using JC.Core.Infrastructure;
using JC.Core.Models.Filters.OtherTasks;
using JC.Core.Models.OtherTasks;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.OtherTasks
{
    /// <summary>
    /// 任务汇总服务接口
    /// </summary>
    public interface ITaskSummaryService
    {
        /// <summary>
        /// 获取任务汇总数据（按角色分组）
        /// </summary>
        /// <param name="userId">当前用户ID</param>
        /// <returns></returns>
        Task<List<TaskSummaryByRoleDto>> GetTaskSummaryByRoleAsync(string userId);

        /// <summary>
        /// 根据查询条件获取常规任务列表（未处理）
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        Task<PagedResult<TaskDetailDto>> GetRoutineTaskDetailListAsync(TaskSummaryFilters filters);

        /// <summary>
        /// 根据查询条件获取变更任务列表（未处理）
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        Task<PagedResult<TaskDetailDto>> GetChangeTaskDetailListAsync(TaskSummaryFilters filters);
    }
}

