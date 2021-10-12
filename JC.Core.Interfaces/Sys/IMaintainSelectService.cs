using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 维护数据
    /// </summary>
    public interface IMaintainSelectService
    {

        //     Task<string> AddAsync(DistributionAreaAddDto dto);

        //      Task<bool> UpdateAsync(DistributionAreaDto dto);

        //       Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<MaintainSelectDto>> SearchAsync(MaintainSelectFilters filters);

    }
}
