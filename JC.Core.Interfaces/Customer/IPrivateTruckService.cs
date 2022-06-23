using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using System.Threading.Tasks;

namespace JC.Core.Interfaces
{
    public interface IPrivateTruckService
    {

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationDto>> SearchAsync(PrivateTruckFilters filters);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<BasicInformationDto> FindAsync(string id);
    }
}
