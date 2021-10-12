using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces
{
    public interface IBatchMarketFeeService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(BatchMarketFeeAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(BatchMarketFeeUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<BatchMarketFeeDto> FindAsync(string id);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<BatchMarketFeeDto> BatchMarketFee(IEnumerable<string> ids);

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<BatchMarketFeeDto> InstallBatchMarketFee(IEnumerable<string> ids);


        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> BatchMarketFee(BatchMarketFeeAddDto dto);

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> InstallBatchMarketFee(BatchMarketFeeAddDto dto);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<BatchMarketFeeDto>> SearchAsync(BatchMarketFeeFilters filters);
    }
}