using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Models.Customer;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Customer;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Customer
{
    /// <summary>
    /// 行业客户入账接口
    /// </summary>
    public interface IIndustryCustomerRecordedService
    {
        /// <summary>
        /// 行业客户入账分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<IndustryCustomerMessageDto>> SearchAsync(IndustryCustomerRecordedFilters filters);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<string> ExportExcel(IndustryCustomerRecordedFilters filters);

        /// <summary>
        /// 行业客户入账查看付款申请
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        IndustryCustomerRecordedSelectDto SearchPaymentFiled(string id);

        /// <summary>
        /// 行业客户入账查看付款申请车辆信息
        /// </summary>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        List<IndustryCustomerMessageDto> GetPaymentFiledList(string industryCustomerAccountId);

        /// <summary>
        /// 返回行业客户入帐添加车辆页面参数
        /// </summary>
        /// <param name="dto">前端参数</param>
        /// <returns></returns>
        IndustryCustomerMessageEditFilters GetAdd(IndustryCustomerMessageEditFilters dto);

        /// <summary>
        /// 行业客户信息查看入账
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        IndustryCustomerRecordedEntryDto SearchRecorded(string id);

        /// <summary>
        /// 行业客户入账删除
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> DeleteEntry(string id, string updater);

        /// <summary>
        /// 行业客户入账取消入账
        /// </summary>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="updater">修改人名称</param>
        /// <returns></returns>
        Task<bool> CancelEntry(string industryCustomerAccountId, string updater);

        /// <summary>
        /// 编辑付款申请
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        IndustryCustomerRecordedEditFiledDto SearchEditFiled(string id);

        /// <summary>
        /// 查看付款申请车辆信息
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        List<IndustryCustomerMessageDto> FindFiledCar(IndustryCustomerMessageEditFilters filters);

        /// <summary>
        /// 向数据库存储客户信息数组
        /// </summary>
        /// <param name="customerArray">前端数组</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        Task<bool> StorageCustomerArray(List<IndustryCustomerMessageEntity> customerArray, String industryCustomerAccountId);

        /// <summary>
        /// 根据客户id查询点击修改车辆信息
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<IndustryCustomerRecordedEditFiledDto> FindReviseCar(IndustryCustomerMessageEditFilters filters);

        /// <summary>
        /// 下载付款申请单
        /// </summary>
        /// <param name="customerArray">前端车辆信息数组</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="fileName">导出文件名称</param>
        /// <param name="isDownloadSelfMadeNumber">是否导出自编号</param>
        /// <returns></returns>
        bool DownloadApplicationForm(List<IndustryCustomerMessageEntity> customerArray, string industryCustomerAccountId, string fileName, bool isDownloadSelfMadeNumber);

        /// <summary>
        /// 存储客户入账信息
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        Task<StatusDto> StorageCustomerEntryMessage(IndustryCustomerRecordedFilters filters);

        /// <summary>
        /// 查询行业客户入账明细集合
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        Task<List<IndustryRecordedDetailsEntity>> GetRecordedDetailsList(IndustryCustomerRecordedFilters filters);
    }
}
