using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Models.XJData;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 历史巡检数据
    /// </summary>
    public interface IXJDataSelectService
    {       

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<HistoryXJDataDto>> SearchAsync(XJDataSelectFilters filters);

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">添加模型</param>
        /// <returns></returns>
        Task<string> AddAsync(HistoryXJDataAddDto dto);

        /// <summary>
        /// 根据id查询模型
        /// </summary>
        /// <param name="sel">主键</param>
        /// <returns></returns>
        Task<HistoryXJDataDto> FindAsync(string id);

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(HistoryXJDataUpdateDto dto);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<bool> ImportExcel(XJDataSelectFilters filter);

    }
}
