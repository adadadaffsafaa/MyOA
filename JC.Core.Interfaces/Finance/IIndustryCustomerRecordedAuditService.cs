using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Customer;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Finance
{
    //行业客户入账审核接口
    public interface IIndustryCustomerRecordedAuditService
    {
        /// <summary>
        /// 行业客户入账审核分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<IndustryCustomerMessageDto>> SearchAsync(IndustryCustomerRecordedFilters filters);

        /// <summary>
        /// 返回服务费回款生成数据是否异常
        /// </summary>
        /// <param name="carSum">车辆数</param>
        /// <param name="id">入账id</param>
        /// <returns></returns>
        Task<bool> GetServiceFeeRecordsDataGenerateNumberIsError(string carSum , string id);


        /// <summary>
        /// 返回安装费回款生成数据是否异常
        /// </summary>
        /// <param name="carSum">车辆数</param>
        /// <param name="id">入账id</param>
        /// <returns></returns>
        Task<bool> GetInstallPaymentDataGenerateNumberIsError(string carSum, string id);

        /// <summary>
        /// 行业客户入账审核-审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        Task<bool> AuditAsync(string industryCustomerAccountId, string updater);

        /// <summary>
        /// 行业客户入账审核-取消审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        Task<bool> CancelAuditAsync(string industryCustomerAccountId, string updater);

        /// <summary>
        /// 行业客户入账审核-批量审核操作
        /// </summary>
        /// <param name="gpsDataList">要审核的Gps数据集合</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        Task<bool> BatchAuditArray(List<IndustryCustomerRecordedFilters> gpsDataList, string updater);

        /// <summary>
        /// 行业客户入账审核-退回说明
        /// </summary>
        /// <param name="auditStateRemarks">退回说明</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        Task<bool> BouncedExplainAsync(string auditStateRemarks,string industryCustomerAccountId, string updater);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<string> ExportExcel(IndustryCustomerRecordedFilters filters);
    }
}
