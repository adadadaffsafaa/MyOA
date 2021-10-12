using JC.Core.Models.Filters.Sys;
using JC.Core.Models.Sys;
using JC.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Sys
{
    /// <summary>
    /// 
    /// </summary>
    public interface IadmCarService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<admCarDto>> SearchAsync(admCarFilters filters);

        /// <summary>
        /// 添加车辆审核
        /// </summary>
        /// <param name="dto">添加车辆审核模型</param>
        /// <returns></returns>
        Task<string> AddAsync(admCarAddDto dto);

        /// <summary>
        /// 根据id查询模型
        /// </summary>
        /// <param name="sel">主键</param>
        /// <returns></returns>
        Task<admCarDto> FindAsync(string id);

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(admCarUpdateDto dto);

        /// <summary>
        /// 根据更新信息
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync_UpdateId(string id);

        /// <summary>
        /// 根据id删除：车辆审核
        /// </summary>
        /// <param name="ids">主键ID</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// 分页搜索：获取微信昵称
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<admCarDto>> SearchAsync_WXName(admCarFilters filters);
    }
}
