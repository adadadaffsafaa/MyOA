using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces
{
    public interface IInstallBatchPaymentService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(InstallBatchPaymentAddDto dto);

        /// <summary>
        /// 是否存在已回款数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> IsHasPaymentedAsync(IEnumerable<string> ids);

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        InstallBatchPaymentDto BatchPayment(IEnumerable<string> ids);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(InstallBatchPaymentUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<InstallBatchPaymentDto> FindAsync(string id);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 单条入账
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> EntryAsync(InstallBatchPaymentAddDto dto);

        /// <summary>
        /// 批量回款
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> BatchPaymentAsync(InstallBatchPaymentAddDto dto);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallBatchPaymentDto>> SearchAsync(InstallBatchPaymentFilters filters);
    }
}