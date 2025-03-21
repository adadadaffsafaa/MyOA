using JC.Core.Infrastructure;
using JC.Core.Models.ExitWebTask;
using JC.Core.Models.Filters.Api;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.ChangeTask
{
    public interface IChangeTaskService
    {
        /// <summary>
        /// 获取变更任务的数量
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetChangeTaskCountAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取变更任务集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<ExitWebTaskDto>> GetChangeTaskListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取退回的变更任务集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<ExitWebTaskDto>> GetAbnormalExitwebtaskListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 删除变更任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> DeleteChangeTaskAsync(ApiFilters apiFilters);

        /// <summary>
        /// 存储变更车牌任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> AddChangCarNumTaskAsync(ApiFilters apiFilters);

        /// <summary>
        /// 存储变更客户名称任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> AddChangeCustomerTaskAsync(ApiFilters apiFilters);

        /// <summary>
        /// 存储个人车转行业车任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> AddPrivateShiftIndustryTaskAsync(ApiFilters apiFilters);

        /// <summary>
        /// 存储行业车转个人车任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> AddIndustryShiftPrivateTaskAsync(ApiFilters apiFilters);

        /// <summary>
        /// 存储退网任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> AddExitWebTaskAsync(ApiFilters apiFilters);

        /// <summary>
        /// 存储转卖任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> AddCarNumSoldTaskAsync(ApiFilters apiFilters);

        /// <summary>
        /// 存储报停任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> AddTimeOutTaskAsync(ApiFilters apiFilters);

        /// <summary>
        /// 存储恢复使用任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> AddRecoverUseTaskAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取变更车牌任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<ExitWebTaskDto> GetChangeCarNumTaskDetailedAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取变更客户名称任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<ExitWebTaskDto> GetChangeCustomerTaskDetailedAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取个人车转行业车任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<ExitWebTaskDto> GetPrivateShiftIndustryTaskDetailedAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取行业车转个人车任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<ExitWebTaskDto> GetIndustryShiftPrivateTaskDetailedAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取退网任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<ExitWebTaskDto> GetExitWebTaskDetailedAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取报停任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<ExitWebTaskDto> GetTimeOutTaskDetailedAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取转卖任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<ExitWebTaskDto> GetCarNumSoldTaskDetailed(ApiFilters apiFilters);

        /// <summary>
        /// 获取恢复使用任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<ExitWebTaskDto> GetRecoverUseTaskDetailedAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取业务员集合
        /// </summary>
        /// <returns></returns>
        Task<List<ExitWebTaskDto>> GetBusinessListAsync();

        /// <summary>
        /// 获取车牌集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<List<ExitWebTaskDto>> GetCarNumListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取客户名称集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        List<ExitWebTaskDto> GetCustomerUnitList(ApiFilters apiFilters);

        /// <summary>
        /// 验证该车辆是否存在待处理的任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> VerifyCarNumIsExistTaskAsync(ApiFilters apiFilters);

        /// <summary>
        /// 返回业务员变更任务异常单量
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <returns></returns>
        Task<int> GetAbnormalExitwebtaskCountAsync(string userId);
    }
}
