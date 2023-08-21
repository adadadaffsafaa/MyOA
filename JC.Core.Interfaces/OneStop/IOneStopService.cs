using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters.Customer;
using JC.Core.Models.Filters.OneStop;
using JC.Core.Models.OneStop;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
        /// 一站式保险导入excel校验格式
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        Task<string> UploadFilesCheck(IFormFile files);

        /// <summary>
        /// 返回一站式保险导入excel数据
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        List<OneStopinSurancePurchaseTypesDto> GteUploadFilesData(IFormFile files);

        /// <summary>
        /// 保存一站式保险导入excel数据
        /// </summary>
        /// <param name="files"></param>
        /// <param name="oneStopinSuranceId">保险表id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<string> SaveUploadFilesData(IFormFile files, string oneStopinSuranceId, string userName);

        /// <summary>
        /// 一站式保险入账操作
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<bool> OneStopInSuranceEntryAsync(OneStopFilters filters);

        /// <summary>
        /// 一站式保险重新入账操作
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<bool> OneStopInSuranceEntryEditAsync(OneStopFilters filters);

        /// <summary>
        /// 一站式保险入账详情
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<OneStopInSuranceDto> SelectOneStopInSuranceEntryDetail(string id);

        /// <summary>
        /// 返回一站式保险类型数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<OneStopinSurancePurchaseTypesDto> GetOneStopinSuranceTypeDataEditAsync(string id);

        /// <summary>
        /// 一站式服务保险车牌号编辑操作
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<bool> OneStopinSuranceCarNumEditAsync(OneStopFilters filters);

        /// <summary>
        /// 一站式服务保险类型编辑操作
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<bool> OneStopinSuranceTypeDataEditAsync(OneStopFilters filters);

        /// <summary>
        /// 删除一站式服务保险车辆操作
        /// </summary>
        /// <param name="oneStopinSuranceId">保险表id</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> DelOneStopinSuranceCarDataAsync(string oneStopinSuranceId, string carNum, string userName);

        /// <summary>
        /// 删除一站式服务保险类型操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> DelOneStopinSuranceTypeDataAsync(string id, string userName);

        /// <summary>
        /// 返回一站式保险车辆数据
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<PagedResult<OneStopinSurancePurchaseTypesDto>> GteOneStopinSuranceCarDataAsync(OneStopFilters filters);

        /// <summary>
        /// 返回一站式保险类型数据
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        Task<PagedResult<OneStopinSurancePurchaseTypesDto>> GteOneStopinSuranceTypeDataAsync(OneStopFilters filters);

        /// <summary>
        /// 一站式-批量审核操作
        /// </summary>
        /// <param name="oneStopDataList">要审核的一站式数据集合</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        Task<bool> BatchAuditArray(List<IndustryCustomerRecordedFilters> oneStopDataList, string updater);

    }
}
