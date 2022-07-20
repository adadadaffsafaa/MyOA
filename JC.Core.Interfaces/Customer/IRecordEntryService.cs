using JC.Core.Infrastructure;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Customer;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Customer
{
    public interface IRecordEntryService
    {
        /// <summary>
        /// 按客户分页搜索
        /// </summary>
        /// <returns></returns>
        Task<PagedResult<RecordEntryDto>> CustomerSearchAsync(RecordEntryFilters filters);

        /// <summary>
        /// 按车辆分页搜索
        /// </summary>
        /// <returns></returns>
        Task<PagedResult<RecordEntryPselectDto>> VehicleSearchAsync(RecordEntryFilters filters);

        /// <summary>
        /// 根据客户公司查询车辆明细
        /// </summary>
        /// <returns></returns>
        Task<PagedResult<RecordEntryDetailedDto>> FindAsync(VehicleDetailedFilters filters);

    }
}
