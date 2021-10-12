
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
    public interface IDataLogService
    {

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<DataLogDto> FindAsync(string id);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<DataLogDto>> SearchAsync(DataLogFilters filters);

        /// <summary>
        /// 根据主键查外键关系表信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<PagedResult<DataLogDto>> FindAsyncKey(string id, OperateLogFilters filters);

        /// <summary>
        /// 根据主键操作记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<PagedResult<DataLogDto>> FindAsyncRecord(string id, OperateLogFilters filters);
    }
}
