using JC.Core.Models.Filters.XJData;
using JC.Core.Models.XJData;
using JC.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.XJData
{
    /// <summary>
    /// 联系人历史-接口
    /// </summary>
    public interface IHistoryContactsService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<HistoryContactsDto>> SearchAsync(string id, string simID, string Type,HistoryContactsFilters filters, string CarNum);

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">添加模型</param>
        /// <returns></returns>
        Task<string> AddAsync(HistoryContactsAddDto dto);

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(HistoryContactsUpdateDto dto);

        /// <summary>
        /// 根据id查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<HistoryContactsDto> FindAsync(string id);

    }
}
