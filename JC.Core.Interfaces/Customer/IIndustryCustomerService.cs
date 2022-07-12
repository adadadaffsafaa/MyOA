using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using System;
using System.Threading.Tasks;

namespace JC.Core.Interfaces
{
    public interface IIndustryCustomerService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<IndustryCustomerDto>> SearchAsync(IndustryCustomerFilters filters);
    }
}
