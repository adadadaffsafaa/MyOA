using JC.Core.Data.Entity.AbnormalDaily;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.AbnormalDaily;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.AbnormalDaily;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.AbnormalDaily
{
    /// <summary>
    /// 异常池服务接口
    /// </summary>
    public interface IAbnormalPoolService
    {
        /// <summary>
        /// 扫描异常（定时任务调用）
        /// </summary>
        /// <returns></returns>
        Task<StatusDto> ScanAbnormalAsync();

        /// <summary>
        /// 实时纠偏：派单成功
        /// </summary>
        /// <param name="bizId">业务单据ID</param>
        /// <param name="bizType">业务类型</param>
        /// <returns></returns>
        Task<StatusDto> OnDispatchSuccessAsync(string bizId, string bizType);

        /// <summary>
        /// 实时纠偏：技服完成
        /// </summary>
        /// <param name="bizId">业务单据ID</param>
        /// <param name="bizType">业务类型</param>
        /// <returns></returns>
        Task<StatusDto> OnServiceCompleteAsync(string bizId, string bizType);

        /// <summary>
        /// 实时纠偏：派单取消/重派
        /// </summary>
        /// <param name="bizId">业务单据ID</param>
        /// <param name="bizType">业务类型</param>
        /// <returns></returns>
        Task<StatusDto> OnDispatchCancelAsync(string bizId, string bizType);

        /// <summary>
        /// 获取异常工作台数据（带权限过滤）
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        Task<PagedResult<AbnormalPoolDto>> GetAbnormalWorkbenchAsync(AbnormalPoolFilters filters);

        /// <summary>
        /// 获取维护单异常工作台数据（带权限过滤）
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        Task<PagedResult<AbnormalPoolDto>> GetMaintainAbnormalWorkbenchAsync(AbnormalPoolFilters filters);

        /// <summary>
        /// 获取安装单异常工作台数据（带权限过滤）
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        Task<PagedResult<AbnormalPoolDto>> GetInstallAbnormalWorkbenchAsync(AbnormalPoolFilters filters);

        /// <summary>
        /// 获取异常统计（预警级别数量）
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        Task<AbnormalStatisticsDto> GetAbnormalStatisticsAsync(AbnormalPoolFilters filters);

        /// <summary>
        /// 获取首页异常汇总（业务类型、派单状态）
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        Task<AbnormalSummaryDto> GetAbnormalSummaryAsync(AbnormalPoolFilters filters);

        /// <summary>
        /// 获取待业务说明数量（首页“待我说明”汇总）
        /// </summary>
        /// <param name="filters">查询条件（会走异常池同样的权限过滤）</param>
        Task<int> GetPendingBusinessExplainCountAsync(AbnormalPoolFilters filters);

        /// <summary>
        /// 获取异常详情
        /// </summary>
        /// <param name="id">异常池ID</param>
        /// <param name="userId">当前用户ID</param>
        /// <returns></returns>
        Task<AbnormalPoolDetailDto> GetAbnormalDetailAsync(string id, string userId);

        /// <summary>
        /// 添加异常说明
        /// </summary>
        /// <param name="dto">说明信息</param>
        /// <param name="userName">当前用户</param>
        /// <returns></returns>
        Task<StatusDto> AddAbnormalRemarkAsync(AbnormalRemarkAddDto dto, string userName);

        /// <summary>
        /// 批量添加异常说明
        /// </summary>
        /// <param name="dto">说明信息</param>
        /// <param name="userId">当前用户ID</param>
        /// <returns></returns>
        Task<StatusDto> BatchAddAbnormalRemarkAsync(AbnormalRemarkBatchAddDto dto, string userId);

        /// <summary>
        /// 手动关闭异常
        /// </summary>
        /// <param name="id">异常池ID</param>
        /// <param name="userId">当前用户ID</param>
        /// <returns></returns>
        Task<StatusDto> CloseAbnormalAsync(string id, string userId);

        /// <summary>
        /// 批量新增维护单异常数据
        /// </summary>
        /// <param name="newMaintains">新增维护单列表</param>
        Task BatchScanMaintainNewAbnormalAsync(List<MaintainDataEntity> newMaintains);

        /// <summary>
        /// 新增维护单异常数据
        /// </summary>
        /// <param name="maintain">新增维护单实体</param>
        Task ScanMaintainNewAbnormalAsync(MaintainDataEntity maintain);

        /// <summary>
        /// 批量新增安装单异常数据
        /// </summary>
        /// <param name="newInstalls">新增安装单列表</param>
        Task BatchScanInstallNewAbnormalAsync(List<InstallEntity> newInstalls);

        /// <summary>
        /// 新增安装单异常数据
        /// </summary>
        /// <param name="install">新增安装单实体</param>
        Task ScanInstallNewAbnormalAsync(InstallEntity install);

        /// <summary>
        /// 获取升级预警详情列表
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        Task<PagedResult<WarningUpgradeDto>> GetWarningUpgradeListAsync(WarningUpgradeFilters filters);

        /// <summary>
        /// 根据通知日志ID获取升级预警详情列表
        /// </summary>
        /// <param name="notificationLogId">通知日志ID</param>
        /// <returns></returns>
        Task<PagedResult<WarningUpgradeDto>> GetWarningUpgradeListByNotificationLogIdAsync(string notificationLogId);

    }
}

