using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using System;
using System.Threading.Tasks;

namespace JC.Core.Interfaces
{
    /// <summary>
    /// 行业客户信息接口
    /// </summary>
    public interface IIndustryCustomerService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<IndustryCustomerDto>> SearchAsync(IndustryCustomerFilters filters);

        /// <summary>
        /// 根据客户全称查询基础资料表
        /// </summary>
        /// <param name="CustomerUnit">客户全称</param>
        /// <returns></returns>
        Task<BasicInformationDto> FindAsync(string id);

        /// <summary>
        /// 根据客户全称查询基础资料表
        /// </summary>
        /// <param name="CustomerUnit">客户全称</param>
        /// <returns></returns>
        Task<IndustryCustomerCarPayDto> FindAllCar(string customerUnit);

        /// <summary>
        /// 根据客户全称查询基础资料表
        /// </summary>
        /// <param name="CustomerUnit">客户全称</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationDto>> FindBasicInformation(IndustryCustomerEditFilters filters, string customerUnit);

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="customerUnit"></param>
        /// <returns></returns>
        bool ExportExcel(IndustryCustomerEditFilters filters);

        /// <summary>
        /// 查看所选车辆付款申请
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        IndustryCustomerCarPayDto BatchCar(string ids);
    }
}