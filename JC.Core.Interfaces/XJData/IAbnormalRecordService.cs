using JC.Core.Models.XJData;
using JC.Core.Models.Filters.XJData;
using JC.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.XJData
{
    public interface IAbnormalRecordService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(AbnormalRecordAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(AbnormalRecordUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<AbnormalRecordDto> FindAsync(string id);

        /// <summary>
        /// 查看异常记录
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<AbnormalRecordDto> FindAsync_AbnormalRecord(string id);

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
        Task<PagedResult<AbnormalRecordDto>> SearchAsync(AbnormalRecordFilters filters);
    }
}