using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using System.Threading.Tasks;

namespace JC.Core.Interfaces
{
    /// <summary>
    /// 个人货车接口
    /// </summary>
    public interface IPrivateTruckService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">过滤参数</param>
        /// <param name="power">是否拥有权限</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationDto>> SearchAsync(PrivateTruckFilters filters, bool power);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> ExportExcel(PrivateTruckFilters filters);


        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<PrivateTruckFollowDto> FindAsync(string id);

        /// <summary>
        /// 查询批量跟进车辆信息
        /// </summary>
        /// <param name="batchFollowIdArrays">批量跟进所选id数组</param>
        /// <returns></returns>
        Task<PrivateTruckFollowDto> FindBatchFollowAsync(string[] batchFollowIdArrays);


        /// <summary>
        /// 编辑储存
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(PrivateTruckFollowDto dto);

        /// <summary>
        /// 存储批量跟进数据
        /// </summary>
        /// <param name="dto">批量跟进数据</param>
        /// <returns></returns>
        Task<bool> StorageBatchFollowData(PrivateTruckFollowDto dto);

        /// <summary>
        /// 超期与跟进状态
        /// </summary>
        /// <param name="costomerType">客户类型</param>
        /// <returns></returns>
        Task<string> TruckCategoryCount(string costomerType);
    }
}
