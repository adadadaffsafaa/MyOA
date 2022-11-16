
using JC.Core.Models.Filters;
using JC.Core.Infrastructure;
using System.Threading.Tasks;
using JC.Core.Models.Finance;

namespace JC.Core.Interfaces
{
    public interface ISelectEntryService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<SelectEntryDto>> SearchAsync(SelectEntryFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<SelectEntryDto>> SearchEntryDataAsync(SelectEntryFilters filters);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <param name="fileName">文件名称</param>
        /// <param name="name">操作人</param>
        /// <returns></returns>
        Task<bool> ImportExcel(SelectEntryFilters filter, string fileName, string name);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <param name="fileName">文件名称</param>
        /// <param name="name">操作人</param>
        /// <returns></returns>
        Task<bool> ExportExcel(SelectEntryFilters filter, string fileName, string name);
    }
}