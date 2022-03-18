using JC.Core.Models.Install;
using JC.Core.Models.Filters.Install;
using JC.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using JC.Core.Models;

namespace JC.Core.Interfaces.Install
{
    public interface IStoreHouseService
    {
        /// <summary>
        /// 添加 
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(InstallAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(InstallUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<InstallDto> FindAsync(string id);


        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<InstallCKSIMInfoDto> SelectFindAsync(string id);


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
        Task<PagedResult<InstallDto>> SearchAsync(InstallFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallDto>> SearchAsyncKB(InstallFilters filters);

        /// <summary>
        /// 更新(仓库处理操作)
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> Process(InstallDto dto, string username);
    }
}