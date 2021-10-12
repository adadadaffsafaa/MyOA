using JC.Core.Data.Entity.Api.Install;
using JC.Core.Data.Entity.Install;
using JC.Core.Infrastructure;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Install
{
    public interface IAppInstallService
    {
        /// <summary>
        /// 获取当前小组安装任务数
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <returns></returns>
        Task<string> GetGroupInstallCountAsync(string querytime, string groupmembers);

        /// <summary>
        /// 获取当前小组业务员及安装车辆数列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupMembers">当前小组人员的拼接，格式为名称|id,名称|id...</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        Task<PagedResult<InstallGroupInfoApi>> PostGroupInstallInfoListAsync(string querytime, string groupMembers, int pageIndex, int pageSize);

        /// <summary>
        /// 获取当前小组未完成安装任务列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallApiEntity>> PostInstallTaskListAsync(string querytime, string groupmembers, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取当前业务员所属小组超1月未完成安装的任务列表
        /// </summary>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallApiEntity>> PostOverInstallTaskListAsync(string groupmembers, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取当前小组已完成安装任务列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallApiEntity>> PostHistoryInstallTaskListAsync(string querytime, string groupmembers, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取当前小组车辆总数列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<CarInfoApiEntity>> PostCarsInstallTaskListAsync(string querytime, string groupmembers, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取小组个人已安装车辆列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="bussiness">业务员</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<CarInfoApiEntity>> PostPersonalInstallTaskListAsync(string querytime, string bussiness, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 根据id获取安装实体数据
        /// </summary>
        /// <param name="id">查询参数</param>
        /// <returns></returns>
        Task<InstallApiEntity> PostInstallEntityAsync(string id);

        /// <summary>
        /// 根据id获取安装实体数据,用于显示，不做编辑使用
        /// </summary>
        /// <param name="id">查询参数</param>
        /// <returns></returns>
        Task<InstallDisplayApiEntity> PostInstallDisplayEntityAsync(string id);

        /// <summary>
        /// 根据id获取车实体数据
        /// </summary>
        /// <param name="id">查询参数</param>
        /// <returns></returns>
        Task<CarInfoApiEntity> PostCarEntityAsync(string id);
    }
}
