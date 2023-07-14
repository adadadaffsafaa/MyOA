using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Filters.Api;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.Harmonize
{
    public interface IHarmonizeService
    {
        /// <summary>
        /// 获取当天维护单未派单的数量
        /// </summary>
        /// <returns></returns>
        Task<int> GetTheDayMaintenanceNoDispatchCountAsync();

        /// <summary>
        /// 获取历史维护单未派单的数量
        /// </summary>
        /// <returns></returns>
        Task<int> GetHistoryMaintenanceNoDispatchCountAsync();

        /// <summary>
        /// 获取当天维护单已完成派单的数量
        /// </summary>
        /// <returns></returns>
        Task<int> GetTheDayMaintenanceFinishDispatchCountAsync();

        /// <summary>
        /// 获取历史维护单已完成派单的数量
        /// </summary>
        /// <returns></returns>
        Task<int> GetHistoryMaintenanceFinishDispatchCountAsync();

        /// <summary>
        /// 获取维护单异常的数量
        /// </summary>
        /// <returns></returns>
        Task<int> GetMaintenanceAbnormalCountAsync();

        /// <summary>
        /// 获取维护单的集合
        /// </summary>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="TimeScope">时间状态</param>
        /// <param name="page">当前页数</param>
        /// <param name="rows">每页显示数量</param>
        /// <returns></returns>
        Task<PagedResult<AppInstallManageDto>> GetMaintenanceListAsync(string searchValue, string TimeScope, string dispatchScope, int page, int rows);


        /// <summary>
        /// 获取岗位为技服的用户列表
        /// </summary>
        /// <returns></returns>
        Task<List<UserDto>> GetWorkManListAsync();

        /// <summary>
        /// 返回维护单详情
        /// </summary>
        /// <param name="id">维护Id</param>
        /// <returns></returns>
        Task<AppInstallManageDto> GetMaintenanceFromDetailsAsync(string id);

        /// <summary>
        /// 返回异常单详情
        /// </summary>
        /// <param name="id">维护Id</param>
        /// <returns></returns>
        Task<AppInstallManageDto> GetMainTainAbnormalDetailsAsync(string id);

        /// <summary>
        /// 返回维护单详情
        /// </summary>
        /// <param name="id">维护Id</param>
        /// <returns></returns>
        Task<bool> MainTainFormDispatchAsync(ApiInstallFormFilters api);
    }
}
