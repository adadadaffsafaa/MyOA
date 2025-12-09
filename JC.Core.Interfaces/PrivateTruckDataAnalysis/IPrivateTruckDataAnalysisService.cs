using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters.PrivateTruckDataAnalysis;
using JC.Core.Models.PrivateTruckDataAnalysis;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.PrivateTruckDataAnalysis
{
    /// <summary>
    /// 个人货车数据分析接口
    /// </summary>
    public interface IPrivateTruckDataAnalysisService
    {
        /// <summary>
        /// 个人货车数据分析首页列表
        /// </summary>
        /// <returns></returns>
        Task<List<PrivateTruckDataAnalysisDto>> SearchAsync(PrivateTruckDataAnalysisFilters filters);

        /// <summary>
        /// 获取个人跟进指定类型数量
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        Task<int> GetPrivateFollowTypeCount(string type, DateTime? dateStart, DateTime? dateEnd, string followUserId);

        /// <summary>
        /// 获取个人跟进历史数量
        /// </summary>
        /// <returns></returns>
        Task<PrivateTruckDataAnalysisDto> GetPrivateFollowHistoryCountAsync(string followUserId);

        /// <summary>
        /// 获取基础基础指定类型的数量
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        Task<int> GetBasicInformationTypeCountAsync(string type, DateTime? dateStart, DateTime? dateEnd);

        /// <summary>
        /// 获取入账的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        Task<int> GetRecordEntryFoundationCountAsync(DateTime? dateStart, DateTime? dateEnd);

        /// <summary>
        /// 获取一站式保险的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        Task<int> GetOneStopInSuranceCountAsync( DateTime? dateStart, DateTime? dateEnd);

        /// <summary>
        /// 获取一站式过户的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        Task<int> GetOneStopTransferCountAsync(DateTime? dateStart, DateTime? dateEnd);

        /// <summary>
        /// 获取一站式年检的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        Task<int> GetOneStopAnnualDetectionCountAsync(DateTime? dateStart, DateTime? dateEnd);

        /// <summary>
        /// 获取一站式年审的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        Task<int> GetOneStopAnnualAuditCountAsync(DateTime? dateStart, DateTime? dateEnd);

        /// <summary>
        /// 获取一站式从业资格证的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        Task<int> GetOneStopQualificationCountAsync(DateTime? dateStart, DateTime? dateEnd);

        /// <summary>
        /// 获取一站式工商营业执照的数量
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        Task<int> GetOneStopBusinessLicenseCountAsync(DateTime? dateStart, DateTime? dateEnd);

        /// <summary>
        /// 获取下次缴费时间指定月份即将到期的数量
        /// </summary>
        /// <param name="month">月份</param>
        /// <returns></returns>
        Task<List<PrivateTruckDataAnalysisDto>> GetBasicInformationNextTimePayDateMonthCountAsync(int month,int year);

        /// <summary>
        /// 获取下次跟进时间指定月份即将到期的数量
        /// </summary>
        /// <param name="month">月份</param>
        /// <returns></returns>
        Task<string> GetBasicInformationNextFollowTimeCountAsync(int month,int year);

        /// <summary>
        /// 返回待跟进明细数据
        /// </summary>
        /// <param name="filters">过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationDto>> GetAwaitFollowUpDetailsDateAsync(PrivateTruckDataAnalysisFilters filters);

        /// <summary>
        /// 返回已跟进明细数据
        /// </summary>
        /// <param name="filters">过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<PrivateTruckFollowDto>> GetAlreadyFollowUpDetailsDateAsync(PrivateTruckDataAnalysisFilters filters);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<PrivateTruckFollowDto> FindAsync(string id);

        /// <summary>
        /// 储存跟进记录
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> FollowAsync(PrivateTruckFollowDto dto);


        /// <summary>
        /// 查询批量跟进车辆信息
        /// </summary>
        /// <param name="batchFollowIdArrays">批量跟进所选id数组</param>
        /// <returns></returns>
        Task<PrivateTruckFollowDto> FindBatchFollowAsync(string[] batchFollowIdArrays);

        /// <summary>
        /// 存储批量跟进数据
        /// </summary>
        /// <param name="dto">批量跟进数据</param>
        /// <returns></returns>
        Task<bool> StorageBatchFollowData(PrivateTruckFollowDto dto);
    }
}
