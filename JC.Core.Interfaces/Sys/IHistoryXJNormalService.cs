using JC.Core.Infrastructure;
using JC.Core.Models.Filters;
using JC.Core.Models.XJData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Sys
{
    public interface IHistoryXJNormalService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<HistoryXJNormalDto>> SearchAsync(HistoryXJNormalFilters filters);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<bool> ExportExcel(HistoryXJNormalFilters filter);
    }
}
