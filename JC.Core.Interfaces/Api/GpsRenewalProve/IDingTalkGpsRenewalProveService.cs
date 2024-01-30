using JC.Core.Infrastructure;
using JC.Core.Models.Filters.Api;
using JC.Core.Models.Prove;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.GpsRenewalProve
{
    public interface IDingTalkGpsRenewalProveService
    {
        /// <summary>
        /// 获取申请作废任务数量
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetInvalidatedTaskCountAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取申请作废任务集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> GetInvalidatedTaskListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取申请作废任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<GpsRenewalProveDto> GetInvalidatedTaskDetailedAsync(ApiFilters apiFilters);

        /// <summary>
        /// 同意申请作废任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> AgreeInvalidatedProveAsync(ApiFilters apiFilters);

        /// <summary>
        /// 拒绝申请作废任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> RefuseInvalidatedProveAsync(ApiFilters apiFilters);
    }
}
