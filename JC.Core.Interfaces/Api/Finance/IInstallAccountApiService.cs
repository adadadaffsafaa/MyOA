using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Finance
{
    public interface IInstallAccountApiService
    {
        /// <summary>
        /// 获取小组安装未回款汇总数据
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <returns></returns>
        Task<string> GetGroupInstallAccountSummaryDate(string groupMembers);

        //// <summary>
        /// 获取当前小组安装未回款行业客户列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallAccountApiEntity>> PostGroupNoCollectionIndustryCustomersListAsync(string groupMembers, string cartype, int pageIndex, int pageSize, string key);

        //// <summary>
        /// 获取小组安装未回款行业费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallAccountApiEntity>> PostGroupNoCollectionIndustryCostListAsync(string groupMembers, string cartype, int pageIndex, int pageSize, string key);

        //// <summary>
        /// 获取小组安装未回款货车列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallAccountApiEntity>> PostGroupNoCollectionTrucksCountListAsync(string groupMembers, string cartype, int pageIndex, int pageSize, string key);

        //// <summary>
        /// 获取小组安装未回款货车费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallAccountApiEntity>> PostGroupNoCollectionTrucksCostListAsync(string groupMembers, string cartype, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 根据id查询判断是否存在新装入账实体
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        Task<bool> IsExistInstallAccountAsync(string Id);

        // <summary>
        /// 根据id获取新装入账实体数据
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        Task<InstallAccountApiEntity> GetInstallAccountEntityAsync(string Id);
    }
}
