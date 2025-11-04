using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Models;
using JC.Core.Models.Filters;

namespace JC.Core.Interfaces
{
    public interface ITGroupService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(TGroupAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(TGroupUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<TGroupDto> FindAsync(string id);

        /// <summary>
        /// 根据主键和组名查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="groupName">组名</param>
        /// <returns></returns>
        Task<bool> FindByGroupNameAsync(string id, string groupName);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<TGroupDto>> SearchAsync(TGroupFilters filters);

        /// <summary>
        /// 获取子组ID
        /// </summary>
        /// <param name="groupId">组ID</param>
        /// <returns></returns>
        Task<string[]> FindGroupIdByParentGroupId(string[] groupId);
       
        /// <summary>
        /// 获取全部组ID
        /// </summary>
        /// <param name="groupId">组ID</param>
        /// <returns></returns>
        Task<string[]> GetAllGroupIdsAsync();
    }
}