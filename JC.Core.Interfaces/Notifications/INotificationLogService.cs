using JC.Core.Data.Entity.logging;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters.Notifications;
using JC.Core.Models.Notifications;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Notifications
{
    /// <summary>
    /// 通知推送记录服务接口
    /// </summary>
    public interface INotificationLogService
    {
        /// <summary>
        /// 记录一次通知推送
        /// </summary>
        Task AddAsync(NotificationLogEntity entity);

        /// <summary>
        /// 分页查询通知记录
        /// </summary>
        Task<PagedResult<NotificationLogEntity>> SearchAsync(NotificationLogFilters filters);

        /// <summary>
        /// 分页查询全部通知记录
        /// </summary>
        Task<PagedResult<NotificationLogEntity>> SearchAllListAsync(NotificationLogFilters filters);

        /// <summary>
        /// 获取用户未读通知数量
        /// </summary>
        Task<int> GetUnreadCountAsync(string userId);

        /// <summary>
        /// 标记用户的所有未读通知为已读
        /// </summary>
        Task<bool> MarkAllAsReadAsync(string userId);

        /// <summary>
        /// 获取用户通知汇总（已读/未读数量）
        /// </summary>
        Task<NotificationSummaryDto> GetSummaryAsync(string userId);

        /// <summary>
        /// 根据日志ID更新通知日志状态为成功
        /// </summary>
        Task<bool> UpdateStatusToSuccessAsync(string logId);

        /// <summary>
        /// 标记单条通知为已读
        /// </summary>
        Task<bool> MarkAsReadAsync(string logId, string userId);

        /// <summary>
        /// 批量标记通知为已读
        /// </summary>
        Task<bool> MarkBatchAsReadAsync(List<string> logIds, string userId);

        /// <summary>
        /// 获取指定用户待补偿的通知记录（队列中的消息）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>待补偿通知列表</returns>
        Task<List<NotificationLogEntity>> GetPendingQueueByUserAsync(string userId);
    }
}


