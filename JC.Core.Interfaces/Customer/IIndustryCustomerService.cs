using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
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
        /// 车辆付款申请编辑列表
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        PagedResult<IndustryCustomerEditDto> SearchCarPay(IndustryCustomerEditFilters filters );

        /// <summary>
        /// 根据客户全称查询基础资料表
        /// </summary>
        /// <param name="CustomerUnit">客户全称</param>
        /// <returns></returns>
        Task<BasicInformationDto> FindAsync(string id);

        /// <summary>
        /// 编辑生成车辆支付
        /// </summary>
        /// <param name="ids">主键组</param>
        /// <returns></returns>
        IndustryCustomerCarPayDto FindCarPay(IndustryCustomerEditFilters filters);

        /// <summary>
        /// 编辑车辆支付明细
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        IndustryCustomerEditDto FindEditCarPay(string id);

        /// <summary>
        /// 编辑保存车辆支付明细
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        bool UpdateCarPayAsync(IndustryCustomerEditDto dto);

        /// <summary>
        /// 车辆支付明细-删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool DeleteAsync(string id);

        /// <summary>
        /// 根据客户全称查询基础资料表
        /// </summary>
        /// <param name="CustomerUnit">客户全称</param>
        /// <returns></returns>
        IndustryCustomerCarPayDto FindPreview(IndustryCustomerEditFilters filters);

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        bool BatchUpdateAsync(IndustryCustomerEditDto dto);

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
        /// 导出excel
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        bool ExportExcel(IndustryCustomerEditFilters filters);

        /// <summary>
        /// 生成入账支付明细
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        //Task<string> CreatePay(IndustryCustomerEditFilters filters);

        /// <summary>
        /// 生成付款申请excel
        /// </summary>
        /// <param name="Ids"></param>
        /// <returns></returns>
        bool ExportPayExcel(IndustryCustomerEditFilters filters, string name);

        /// <summary>
        /// 查看所选车辆付款申请
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        bool BatchCar(List<string> ids);

        /// <summary>
        /// 生成所选车辆明细
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        IndustryCustomerCarPayDto BatchCarPay();
    }
}