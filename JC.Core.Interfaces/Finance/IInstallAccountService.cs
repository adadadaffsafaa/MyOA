using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces
{
    public interface IInstallAccountService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(InstallAccountAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(InstallAccountUpdateDto dto);

        /// <summary>
        /// 更新市场费
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateMarketFeeAsync(InstallAccountUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<InstallAccountDto> FindAsync(string id);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 检测是否存在已回款数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> IsAbsentStopCollectionDataAsync(string[] ids);

        /// <summary>
        /// 返回车辆信息
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<InstallAccountUpdateDto> GetCarMessageAsync(string ids);

        /// <summary>
        /// 取消挂账
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="userName">用户名称</param>
        /// <param name="remarks">备注</param>
        /// <returns></returns>
        Task<bool> RemoveAccountAsync(string ids, string userName, string remarks);

        /// <summary>
        /// 是否存在已回款数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> IsHasPaymentedAsync(IEnumerable<string> ids);

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<string> CalculateSumByFilters(InstallAccountFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallAccountDto>> SearchAsync(InstallAccountFilters filters);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<string> ImportExcel(InstallAccountFilters filter);
    }
}