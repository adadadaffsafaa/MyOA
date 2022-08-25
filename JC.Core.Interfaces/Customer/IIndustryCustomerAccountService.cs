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
        /// <param name="Id"></param>
        /// <returns></returns>
        IndustryCustomerCarPayDto PreviewExcel(string id);

        /// <summary>
        /// 查看付款申请表
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<IndustryCustomerEditDto>> SelectPayApply(IndustryCustomerAccountFilters filters);

        /// <summary>
        /// 导出付款申请excel
        /// </summary>
        /// <param name="Ids"></param>
        /// <returns></returns>
        Task<bool> ExportPayExcel(string name, IndustryCustomerAccountFilters filters);
    }
}
