using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 技术心得
    /// </summary>
    public interface IShareMessService
    {        

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<ShareMessDto>> SearchAsync(ShareMessFilters filters);

        /// <summary>
        /// 查看功能：根据ID查出相应数据
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<ShareMessDto> SearchAsyncShareMess(string id);

        /// <summary>
        /// 根据id查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<ShareMessDto> FindAsync(string id);

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">技术心得模型</param>
        /// <returns></returns>
        Task<string> AddAsync(ShareMessAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(ShareMessUpdateDto dto);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

    }
}
