using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using System.Threading.Tasks;

namespace JC.Core.Interfaces
{
    /// <summary>
    /// 行业客户信息接口
    /// </summary>
    public interface IIndustryCustomerAccountService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<IndustryCustomerAccountDto>> SearchAsync(IndustryCustomerAccountFilters filters);

        /// <summary>
        /// 查看付款申请
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        IndustryCustomerCarPayDto PreviewExcel(IndustryCustomerCarPayDto dto);

        /// <summary>
        /// 查看付款申请表
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<IndustryCustomerEditDto>> SelectPayApply(IndustryCustomerAccountFilters filters);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<IndustryCustomerCarPayDto> FindAsync(string id);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<IndustryCustomerCarPayDto> FindEntry(string id);

        /// <summary>
        /// 行业客户入账确认
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> EntryAsync(IndustryCustomerCarPayDto dto);

        /// <summary>
        /// 导出付款申请excel
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<bool> ExportPayExcel(IndustryCustomerAccountFilters filters);

        /// <summary>
        /// 车辆付款申请编辑列表
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        PagedResult<IndustryCustomerEditDto> SearchCarDetails(IndustryCustomerAccountEditFilters filters);

        /// <summary>
        /// 逻辑删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updater">当前用户（更新人）</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(string id, string updater);

        /// <summary>
        /// 单个车辆付款申请编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<IndustryCustomerEditDto> FindEditCarPay(string id);

        /// <summary>
        /// 编辑保存车辆付款申请
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="updater">当前用户（更新人）</param>
        /// <returns></returns>
        Task<bool> UpdateCarPay(IndustryCustomerEditDto dto, string updater);

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <param name="updater">当前用户（更新人）</param>
        /// <returns></returns>
        Task<bool> BatchUpdate(IndustryCustomerEditDto dto, string updater);

        /// <summary>
        /// 编辑保存
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<IndustryCustomerCarPayDto> SaveIndustryCustomerAccount(IndustryCustomerAccountEditDto filters);
    }
}
