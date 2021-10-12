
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
    /// 操作日志
    /// </summary>
    public interface IOperateLogService
    {

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<OperateLogDto> FindAsync(string id);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<OperateLogDto>> SearchAsync(OperateLogFilters filters);
    }
}
