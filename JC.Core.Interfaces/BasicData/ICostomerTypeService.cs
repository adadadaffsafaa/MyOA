using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Models.BasicData;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 客户分类
    /// </summary>
    public interface ICostomerTypeService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<string> AddAsync(CostomerTypeAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(CostomerTypeUpdateDto dto);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<string> DeleteplAsync(string ids);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<CostomerTypeDto> FindAsync(string id);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<CostomerTypeDto>> SearchAsync(CostomerTypeFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<TypeDto>> RegionSearchAsync(CostomerTypeFilters filters);

    }
}
