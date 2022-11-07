using JC.Core.Infrastructure;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
        /// 行业客户入账审核-审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        Task<bool> AuditAsync(string id , string updater);

        /// <summary>
        /// 行业客户入账审核-取消审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        Task<bool> CancelAuditAsync(string id, string updater);

        // <summary>
        /// 行业客户入账审核-返回需要退回的客户名称
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        IndustryCustomerMessageDto BouncedAsync(string id);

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
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<bool> ImportExcel(IndustryCustomerRecordedFilters filters);
    }
}
