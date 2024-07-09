using JC.Core.Infrastructure;
using JC.Core.Models.Filters.OneStop;
using JC.Core.Models.OneStop;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.InSurance
{
    /// <summary>
    /// 保险接口
    /// </summary>
    public interface IInSuranceService
    {
        /// <summary>
        /// 保险服务分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<OneStopDto>> SearchAsync(OneStopFilters filters);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<string> ExportExcel(OneStopFilters filters);

        /// <summary>
        /// 查询即将到期的数量
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<int> GetWillExpireSum(OneStopFilters filters);

        /// <summary>
        /// 添加财务支出备注操作说明
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="financeSpendingRemarks">财务支出备注</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        Task<bool> AddFinanceSpendingRemarksExplainAsync(string id, string financeSpendingRemarks, string updater);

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
        /// 删除一站式服务单操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> InSuranceDeleteAsync(string id, string userName);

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
    }
}
