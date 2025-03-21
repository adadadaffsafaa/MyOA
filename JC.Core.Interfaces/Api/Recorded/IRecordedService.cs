using JC.Core.Infrastructure;
using JC.Core.Models.AppDto;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Api;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.Rrcorded
{
    public interface IRecordedService
    {
        /// <summary>
        /// 获取客户名称列表
        /// </summary>
        /// <returns></returns>
        Task<List<AddRecordedDto>> GetCustomerUnitListAsync();

        /// <summary>
        /// 获取客户车牌号跟车载号列表（不需要修改下次缴费时间）
        /// </summary>
        /// <param name="feeType">费用类型</param>
        /// <returns></returns>
        Task<List<AddRecordedDto>> GetCustomerUnitCarNumAndTerminalIDListAsync(string feeType);

        /// <summary>
        /// 获取客户车牌号列表（需要修改下次缴费时间）
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<List<AddRecordedDto>> GetTrueCarNumListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取车辆的起始跟截止时间
        /// </summary>
        /// <param name="id">基础资料id</param>
        /// <returns></returns>
        Task<AddRecordedDto> GetServiceBeginTimeAndserviceEndTimeAsync(string id);

        /// <summary>
        /// 返回之前入账的车辆信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        Task<List<AddRecordedDto>> GetOldCarMessage(string customerUnit, string industryCustomerAccountId);

        /// <summary>
        /// 返回之前客户入账的信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        Task<AddRecordedDto> GetOldCustomerUnitRecordedMessageAsync(string customerUnit, string industryCustomerAccountId);

        /// <summary>
        /// 获取入账业务员列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员数组</param>
        /// <returns></returns>
        Task<List<AddRecordedDto>> GetEntryBusinessListAsync(string[] belongingBusinessIdArray);

        /// <summary>
        /// 新增入账
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        Task<bool> AddEntry(ApiFilters apiFilters);

        /// <summary>
        /// 更新入账
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        Task<bool> EditEntry(ApiFilters apiFilters);

        /// <summary>
        /// 取消入账
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        Task<bool> CancelRecorded(string userId, string costomerUnit, string industryCustomerAccountId);

        /// <summary>
        /// 获取入账明细列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员数组</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<IndustryCustomerMessageDto>> GetRecordedDetailsListAsync(string[] belongingBusinessIdArray, string searchValue, string startDateStr, string endDateStr, int pageIndex, int pageSize);

        /// <summary>
        /// 获取个人入账明细列表
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="startDateStr">开始时间字符串</param>
        /// <param name="endDateStr">结束时间字符串</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<IndustryCustomerMessageDto>> GetPersonalRecordedDetailsListAsync(string userId, string searchValue, string startDateStr, string endDateStr, int pageIndex, int pageSize);

        /// <summary>
        /// 返回车辆入账信息
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        Task<List<RecordEntryIndustryDto>> GetCarRecordedMessageAsync(string carNum);

        /// <summary>
        /// 返回业务员入账异常单量
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <returns></returns>
        Task<int> GetAbnormalEntryCountAsync(string userId);

        /// <summary>
        /// 获取退回的入帐单集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<IndustryCustomerMessageDto>> GetAbnormalEntryListAsync(ApiFilters apiFilters);
    }
}
