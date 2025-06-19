using JC.Core.Models.XJData;
using JC.Core.Models.Filters.XJData;
using JC.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using JC.Core.Data.Entity.XJData;
using JC.Core.Models.Enum;

namespace JC.Core.Interfaces.XJData
{
    public interface IHistoryMaintainDataService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(HistoryMaintainDataAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(HistoryMaintainDataUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<HistoryMaintainDataDto> FindAsync(string id);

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
        Task<PagedResult<HistoryMaintainDataDto>> SearchAsync(HistoryMaintainDataFilters filters);

        /// <summary>
        /// 第三方监控查询历史维护数据
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<StatusDto> ThirdPartyGetHistoryMaintaindataList(HistoryMaintainDataFilters filters);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<bool> ImportExcel(HistoryMaintainDataFilters filter);
    }
}