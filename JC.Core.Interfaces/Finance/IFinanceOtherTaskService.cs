using JC.Core.Models.FinanceOtherTask;
using JC.Core.Models.Filters.FinanceOtherTask;
using JC.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using JC.Core.Models.Entity;

namespace JC.Core.Interfaces.FinanceOtherTask
{
    public interface IFinanceOtherTaskService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(FinanceOtherTaskAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(FinanceOtherTaskUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<FinanceOtherTaskDto> FindAsync(string id);

        /// <summary>
        /// 根据车牌号查询模型
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        Task<FinanceOtherTaskDto> FindByCarNumAsync(string carNum);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> HandleAsync(string id, string updater);

        /// <summary>
        /// 取消处理
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> CancelHandleAsync(string id, string updater);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<FinanceOtherTaskDto>> SearchAsync(FinanceOtherTaskFilters filters);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<bool> ImportExcel(FinanceOtherTaskFilters filter);
    }
}