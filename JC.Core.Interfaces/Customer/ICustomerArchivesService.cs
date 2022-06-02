using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using System;
using System.Threading.Tasks;

namespace JC.Core.Interfaces
{
    public interface ICustomerArchivesService
    {

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(CustomerArchivesAddDto dto);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<CustomerArchivesDto>> SearchAsync(CustomerArchivesFilters filters);
    }
}