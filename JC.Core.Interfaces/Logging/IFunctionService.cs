
using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using System;
using JC.Core.Models.logging;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 客户契约
    /// </summary>
    public interface IFunctionService
    {

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<FunctionDto> FindAsync(string id);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<FunctionDto>> SearchAsync(FunctionFilters filters);

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="dto">功能</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(FunctionDto dto);
    }
}
