using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces
{
    public interface IInstallBatchAccountService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(InstallBatchAccountAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(InstallBatchAccountUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<InstallBatchAccountDto> FindAsync(string id);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 批量挂账
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="creator">创建人</param>
        /// <returns></returns>
        Task<bool> BatchAccountAsync(IEnumerable<string> ids, string creator);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallBatchAccountDto>> SearchAsync(InstallBatchAccountFilters filters);
    }
}