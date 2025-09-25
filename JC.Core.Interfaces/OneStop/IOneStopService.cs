using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Customer;
using JC.Core.Models.Filters.OneStop;
using JC.Core.Models.OneStop;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.OneStop
{
    /// <summary>
    /// 一站式服务接口
    /// </summary>
    public interface IOneStopService
    {
        /// <summary>
        /// 一站式服务分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<OneStopDto>> SearchAsync(OneStopFilters filters);

        /// <summary>
        /// 查询即将到期的数量
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<int> GetWillExpireSum(OneStopFilters filters);

        /// <summary>
        /// 查看一站式服务从业资格证入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        Task<OneStopQualificationDto> SelectOneStopQualificationEntryDetail(string id);

        /// <summary>
        /// 一站式服务从业资格证入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> OneStopQualificationEntry(OneStopFilters filters);

        /// <summary>
        /// 一站式服务从业资格证入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> OneStopQualificationEntryEdit(OneStopFilters filters);


        /// <summary>
        /// 查看一站式服务年检入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        Task<OneStopAnnualDetectionDto> SelectOneStopAnnualDetectionEntryDetail(string id);

        /// <summary>
        /// 一站式服务年检入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> OneStopAnnualDetectionEntry(OneStopFilters filters);

        /// <summary>
        /// 一站式服务年检入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> OneStopAnnualDetectionEntryEdit(OneStopFilters filters);

        /// <summary>
        /// 查看一站式服务工商营业执照入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        Task<OneStopBusinessLicenseDto> SelectOneStopBusinessLicenseEntryDetail(string id);

        /// <summary>
        /// 一站式服务工商营业执照入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> OneStopBusinessLicenseEntry(OneStopFilters filters);

        /// <summary>
        /// 一站式服务工商营业执照入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> OneStopBusinessLicenseEntryEdit(OneStopFilters filters);

        /// <summary>
        /// 查看一站式服务过户入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        Task<OneStopTransferDto> SelectOneStopTransferEntryDetail(string id);

        /// <summary>
        /// 一站式服务过户入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> OneStopTransferEntry(OneStopFilters filters);

        /// <summary>
        /// 一站式服务过户入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> OneStopTransferEntryEdit(OneStopFilters filters);

        /// <summary>
        /// 查看一站式服务年审入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        Task<OneStopAnnualAuditDto> SelectOneStopAnnualAuditEntryDetail(string id);

        /// <summary>
        /// 一站式服务年审入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> OneStopAnnualAuditEntry(OneStopFilters filters);

        /// <summary>
        /// 一站式服务年审入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<string> OneStopAnnualAuditEntryEdit(OneStopFilters filters);

        /// <summary>
        /// 一站式服务年审批量入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<string> OneStopAnnualAuditBatchEntry(OneStopFilters filters);

        /// <summary>
        /// 一站式服务删除操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="serviceTypes">服务类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> OneStopDelete(string id,string serviceTypes,string userName);

        /// <summary>
        /// 根据类型获取数据列表(车牌号或者车载号)
        /// </summary>
        /// <param name="typeGroupCode">类型</param>
        /// <param name="typeGroupName">名称</param>
        /// <returns></returns>
        Task<List<TypeDto>> GetTypeListWithTypeCode(string typeGroupCode, string typeGroupName);

        /// <summary>
        /// 一站式审核
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="feeType">费用类型</param>
        /// <param name="updater">操作人</param>
        /// <returns></returns>
        Task<bool> AuditAsync(string id, string feeType, string updater);

        /// <summary>
        /// 一站式取消审核
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="feeType">费用类型</param>
        /// <param name="updater">操作人</param>
        /// <returns></returns>
        Task<bool> CancelAuditAsync(string id, string feeType, string updater);

        /// <summary>
        /// 一站式取消审核
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="feeType">费用类型</param>
        /// <param name="auditStateRemarks">退回说明</param>
        /// <param name="updater">操作人</param>
        /// <returns></returns>
        Task<bool> BouncedExplainAsync(string id, string feeType, string auditStateRemarks, string updater);


        /// <summary>
        /// 一站式-批量审核操作
        /// </summary>
        /// <param name="oneStopDataList">要审核的一站式数据集合</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        Task<bool> BatchAuditArray(List<IndustryCustomerRecordedFilters> oneStopDataList, string updater);

        /// <summary>
        /// 一站式api入账操作
        /// </summary>
        /// <param name="dto">查询过滤参数</param>
        /// <returns></returns>
        Task<StatusDto> OneStopApiEntryAsync(OneStopApiDto dto);

        /// <summary>
        /// 一站式api删除操作
        /// </summary>
        /// <param name="dto">查询过滤参数</param>
        /// <returns></returns>
        Task<StatusDto> OneStopApiDeleteEntryAsync(OneStopApiDto dto);

        /// <summary>
        /// 一站式api查询操作
        /// </summary>
        /// <param name="dto">查询过滤参数</param>
        /// <returns></returns>
        Task<StatusDto> GetOneStopEntryListAsync(OneStopApiDto dto);

    }
}
