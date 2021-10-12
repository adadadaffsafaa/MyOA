using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.XJData;
using JC.Core.Models.logging;
using JC.Core.Models.XJData;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 维护数据
    /// </summary>
    public interface IOperateDataLogService
    {


        /// <summary>
        /// 分页搜索操作记录2020-10-20
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        /// 
        Task<PagedResult<OperateDataLogDto>> SearchAsync_OperateDataLog(string id, DataLogFilters filters);
        //Task<PagedResult<OperateLogDto>> SearchAsync_Operatelog(string id,DataLogFilters filters);

        //Task<PagedResult<DataLogDto>> SearchAsync_DataLog(string id, DataLogFilters filters);

        Task<PagedResult<DataLogItemDto>> SearchAsync_DataLogItem(string id, DataLogFilters filters);

    }
}
