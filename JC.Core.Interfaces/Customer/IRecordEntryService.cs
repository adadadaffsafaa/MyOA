using JC.Core.Infrastructure;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Customer;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Customer
{
    public interface IRecordEntryService
    {
        /// <summary>
        /// 按客户分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<RecordEntryIndustryDto>> CustomerSearchAsync(RecordEntryFilters filters);

        /// <summary>
        /// 按客户分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<RecordEntryIndustryDto>> SearchCollectionDataByCustomerAsync(RecordEntryFilters filters);

        /// <summary>
        /// 按车辆分页搜索
        /// </summary>
        /// <returns>查询过滤参数</returns>
        Task<PagedResult<RecordEntryVehicleDto>> VehicleSearchAsync(RecordEntryFilters filters);

        /// <summary>
        /// 按车辆分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<RecordEntryVehicleDto>> SearchCollectionDataByVehicleAsync(RecordEntryFilters filters);

        /// <summary>
        /// 根据客户公司查询车辆明细
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<RecordEntryDetailedDto>> DetailedAsync(VehicleDetailedFilters filters);

        /// <summary>
        /// 根据客户公司查询车辆明细
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<RecordEntryDetailedDto>> CollectionDetailedAsync(VehicleDetailedFilters filters);

        /// <summary>
        /// 各类模块数量
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<string> TruckCategoryCount(RecordEntryFilters filters);

        /// <summary>
        /// 车类型模块数量
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<string> VehicleCategoryCountStr(RecordEntryFilters filters);

        /// <summary>
        /// 定时存储行业客户统计数据
        /// </summary>
        /// <returns></returns>
        Task<bool> InitRecordEntryIndustryData();

        /// <summary>
        /// 定时存储基础数据
        /// </summary>
        /// <returns></returns>
        Task<bool> InitRecordEntryFoundationData();


        /// <summary>
        /// 更新时间
        /// </summary>
        /// <returns></returns>
        Task<bool> ChangeDate();
    }
}
