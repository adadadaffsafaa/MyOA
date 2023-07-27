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
        /// 获取当天安装单未派单的数量
        /// </summary>
        /// <returns></returns>
        Task<int> GetTheDayInstallNoDispatchCountAsync();

        /// <summary>
        /// 获取历史安装单未派单的数量
        /// </summary>
        /// <returns></returns>
        Task<int> GetHistoryInstallNoDispatchCountAsync();

        /// <summary>
        /// 获取当天安装单已派单的数量
        /// </summary>
        /// <returns></returns>
        Task<int> GetTheDayInstallFinishDispatchCountAsync();

        /// <summary>
        /// 获取历史安装单已派单的数量
        /// </summary>
        /// <returns></returns>
        Task<int> GetHistoryInstallFinishDispatchCountAsync();

        /// <summary>
        /// 获取安装单异常单的数量
        /// </summary>
        /// <returns></returns>
        Task<int> GetInstallAbnormalCountAsync();

        /// <summary>
        /// 获取协调安装单的集合
        /// </summary>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="TimeScope">时间状态</param>
        /// <param name="dispatchScope">派单状态</param>
        /// <param name="page">当前页数</param>
        /// <param name="rows">每页显示数量</param>
        /// <returns></returns>
        Task<PagedResult<AppInstallManageDto>> GetHarmonizeInstallListAsync(string searchValue, string TimeScope, string dispatchScope, string abnormalScope, int page, int rows);

        /// <summary>
        /// 查看异常记录
        /// </summary>
        /// <param name="id">车辆id</param>
        /// <returns></returns>
        Task<AppInstallManageDto> GetAbnormalRecordAsync(string id);

        /// <summary>
        /// 如果岗位是协调则将状态更改为已阅
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <param name="id">安装单id</param>
        /// <returns></returns>
        Task<bool> UpdateInstallYnConsultStateAsync(string userId, string id);

        /// <summary>
        /// 解锁编辑
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <param name="id">安装单id</param>
        /// <returns></returns>
        Task<bool> UnlockInstallUpdateStateAsync(string userId, string id);

        /// <summary>
        /// 获取安装单车辆派单的集合
        /// </summary>
        /// <param name="id">安装单id</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="page">当前页数</param>
        /// <param name="rows">每页显示数量</param>
        /// <returns></returns>
        Task<PagedResult<AppInstallManageDto>> GetHarmonizeInstallCarDispatchListAsync(string id, string searchValue, int page, int rows);

        /// <summary>
        /// 删除车辆
        /// </summary>
        /// <param name="id">车辆表id</param>
        /// <param name="userId">操作人id</param>
        /// <returns></returns>
        Task<bool> DeleteCarAsync(string id, string userId);

        /// <summary>
        /// 添加派单车辆
        /// </summary>
        /// <param name="api">api参数</param>
        /// <returns></returns>
        Task<bool> AddCarDispatchAsync(ApiInstallFormFilters api);

        /// <summary>
        /// 编辑派单车辆
        /// </summary>
        /// <param name="api">api参数</param>
        /// <returns></returns>
        Task<bool> EditCarDispatchAsync(ApiInstallFormFilters api);

        /// <summary>
        /// 审核车辆
        /// </summary>
        /// <param name="api">api参数</param>
        /// <returns></returns>
        Task<bool> CarToExamineAsync(ApiInstallFormFilters api);

        /// <summary>
        /// 查询是否存在基础资料
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="equipmentId">设备id</param>
        /// <returns></returns>
        Task<bool> IsRepeatBasicInformationAsync(string carNum ,string equipmentId);

        /// <summary>
        /// 查询车辆派单信息
        /// </summary>
        /// <param name="id">车辆表id</param>
        /// <returns></returns>
        Task<AppInstallManageDto> GetCarDispatchDataAsync(string id);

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
        /// <param name="dispatchScope">派单状态</param>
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
        /// <param name="api">api参数</param>
        /// <returns></returns>
        Task<bool> MainTainFormDispatchAsync(ApiInstallFormFilters api);
    }
}
