using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Customer;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Customer
{
    //行业客户信息接口
    public interface IIndustryCustomerMessageService
    {
        /// <summary>
        /// 行业客户信息分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<IndustryCustomerMessageIndexDto>> SearchAsync(IndustryCustomerMessageFilters filters);

        /// <summary>
        /// 个人客户信息分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<IndustryCustomerMessageIndexDto>> PersonalSearchAsync(IndustryCustomerMessageFilters filters);

        /// <summary>
        /// 根据客户全称查询客户信息
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        List<BasicInformationDto> FindAsync(IndustryCustomerMessageEditFilters filters);

        /// <summary>
        /// 根据客户全称查询全部付款信息数据
        /// </summary>
        /// <param name="costomerUnit">客户全称</param>
        /// <param name="feeType">回款类型</param>
        /// <param name="carType">车类型</param>
        /// <returns></returns>
        Task<IndustryCustomerMessageAllCarFiledDto> FindAllCar(string costomerUnit, string feeType,string carType);

        /// <summary>
        /// 根据客户全称以及车辆id查询所选车辆付款信息数据
        /// </summary>
        /// <param name="ids">所选车辆的id数组</param>
        /// <param name="costomerUnit">客户全称</param>
        /// <param name="feeType">回款类型</param>
        /// <param name="carType">车类型</param>
        /// <returns></returns>
        Task<IndustryCustomerMessageAllCarFiledDto> FindSelectedCar(string[] ids, string costomerUnit, string feeType, string carType);

        /// <summary>
        /// 查看编辑车辆信息
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        IndustryCustomerMessageEditDto FindEditCar(IndustryCustomerMessageEditFilters filters);

        /// <summary>
        /// 查看付款申请车辆信息
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<List<IndustryCustomerMessageEditDto>> FindFiledCar(IndustryCustomerMessageEditFilters filters);

        /// <summary>
        /// 向数据库存储客户信息数组
        /// </summary>
        /// <param name="userName">操作人</param>
        /// <param name="customerArray">前端车辆信息集合</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        Task<bool> StorageCustomerArray(string userName, List<IndustryCustomerMessageEntity> customerArray, string industryCustomerAccountId);

        /// <summary>
        /// 添加付款的车辆信息
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <param name="creator">创建人</param>
        /// <returns></returns>
        Task<List<IndustryCustomerMessageEntity>> AddSelectedCar(IndustryCustomerMessageEditFilters filters, string creator);

        /// <summary>
        /// 下载付款申请单
        /// </summary>
        /// <param name="userName">操作人</param>
        /// <param name="allArray">前端车辆信息数组</param>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="fileName">导出表格名称</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="isDownloadSelfMadeNumber">是否导出自编号</param>
        /// <returns></returns>
        Task<bool> DownloadApplicationForm(string userName, List<IndustryCustomerMessageEntity> allArray, string costomerUnit, string fileName, string industryCustomerAccountId, bool isDownloadSelfMadeNumber);

        /// <summary>
        /// 导出车辆明细
        /// </summary>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="fileName">导出表格名称</param>
        /// <param name="carType">车类型</param>
        /// <param name="feeType">费用类型</param>
        /// <returns></returns>
        Task<bool> ExportCarExcal(string costomerUnit, string fileName, string carType, string feeType);

        /// <summary>
        /// 导出付款申请
        /// </summary>
        /// <param name="userName">操作人</param>
        /// <param name="ids">id数组</param>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="feeType">费用类型</param>
        /// <param name="isDownloadSelfMadeNumber">是否附带自编号</param>
        /// <param name="fileName">导出表格名称</param>
        /// <returns></returns>
        Task<bool> ExportPaymentRequestForm(string userName, string[] ids, string costomerUnit, string feeType, bool isDownloadSelfMadeNumber, string fileName);

        /// <summary>
        /// 查询该客户是否存在申请单
        /// </summary>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="carType">车类型</param>
        /// <returns></returns>
        bool GetExistRequestList(string costomerUnit, string carType);

        /// <summary>
        /// 查看ID对应的客户名称
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        IndustryCustomerMessageEditDto GetCostomerUnit(IndustryCustomerMessageEditFilters filters);

        /// <summary>
        /// 获取客户车辆数
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        int GetCustomerVehicleCount(IndustryCustomerMessageEditFilters filters);
    }
}
