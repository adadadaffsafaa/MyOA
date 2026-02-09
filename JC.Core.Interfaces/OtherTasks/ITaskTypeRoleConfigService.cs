using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters.OtherTasks;
using JC.Core.Models.OtherTasks;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.OtherTasks
{
    /// <summary>
    /// 任务类型角色配置服务接口
    /// </summary>
    public interface ITaskTypeRoleConfigService
    {
        /// <summary>
        /// 添加任务类型角色配置
        /// </summary>
        /// <param name="dto">任务类型角色配置添加DTO</param>
        /// <param name="creator">创建人</param>
        /// <returns></returns>
        Task<string> AddAsync(TaskTypeRoleConfigAddDto dto, string creator);

        /// <summary>
        /// 更新任务类型角色配置
        /// </summary>
        /// <param name="dto">任务类型角色配置更新DTO</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(TaskTypeRoleConfigUpdateDto dto, string updater);

        /// <summary>
        /// 删除任务类型角色配置
        /// </summary>
        /// <param name="ids">配置ID列表</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 根据主键查询任务类型角色配置
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<TaskTypeRoleConfigDto> FindAsync(string id);

        /// <summary>
        /// 分页搜索任务类型角色配置
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<TaskTypeRoleConfigDto>> SearchAsync(TaskTypeRoleConfigFilters filters);

        /// <summary>
        /// 根据任务类别和任务类型获取配置的角色ID列表
        /// </summary>
        /// <param name="taskCategory">任务类别</param>
        /// <param name="taskType">任务类型</param>
        /// <returns></returns>
        Task<List<string>> GetRoleIdsByTaskTypeAsync(string taskCategory, string taskType);
    }
}

