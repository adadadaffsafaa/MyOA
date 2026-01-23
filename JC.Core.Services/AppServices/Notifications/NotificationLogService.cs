using JC.Core.Data;
using JC.Core.Data.Entity.logging;
using JC.Core.Infrastructure;
using JC.Core.Interfaces.Notifications;
using JC.Core.Models;
using JC.Core.Models.Filters.Notifications;
using JC.Core.Models.Notifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Notifications
{
    /// <summary>
    /// 通知推送记录服务实现
    /// </summary>
    public class NotificationLogService : INotificationLogService
    {
        private readonly MySQLContext _context;

        public NotificationLogService(MySQLContext context)
        {
            _context = context;
        }

        public async Task AddAsync(NotificationLogEntity entity)
        {
            if (entity == null)
                return;

            if (string.IsNullOrWhiteSpace(entity.Id))
            {
                entity.Id = Guid.NewGuid().ToString("N");
            }

            if (entity.CreatedTime == default)
            {
                entity.CreatedTime = DateTime.Now;
            }

            await _context.Set<NotificationLogEntity>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 分页查询通知记录
        /// </summary>
        public async Task<PagedResult<NotificationLogEntity>> SearchAsync(NotificationLogFilters filters)
        {
            if (filters == null || string.IsNullOrWhiteSpace(filters.UserId))
            {
                return new PagedResult<NotificationLogEntity>(filters?.page ?? 1, 0);
            }

            var query = _context.NotificationLog
                .Where(x => x.UserId == filters.UserId && x.IsRead != null);

            // 按已读状态筛选
            if (filters.IsRead.HasValue)
            {
                query = query.Where(x => x.IsRead == filters.IsRead.Value);
            }

            // 按通知类型筛选
            if (!string.IsNullOrWhiteSpace(filters.NotificationType))
            {
                query = query.Where(x => x.NotificationType == filters.NotificationType);
            }

            // 按状态筛选
            if (!string.IsNullOrWhiteSpace(filters.Status))
            {
                query = query.Where(x => x.Status == filters.Status);
            }

            if (!string.IsNullOrWhiteSpace(filters.keywords))
            {
                query = query.Where(x => x.Content.Contains(filters.keywords));
            }

            var total = await query.CountAsync();

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            var list = await query
                .OrderByDescending(x => x.CreatedTime)
                .Skip(skip)
                .Take(filters.rows)
                .ToListAsync();

            return new PagedResult<NotificationLogEntity>
            {
                rows = list,
                records = total,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 分页查询全部通知记录
        /// </summary>
        public async Task<PagedResult<NotificationLogEntity>> SearchAllListAsync(NotificationLogFilters filters)
        {
            var query = _context.NotificationLog.AsNoTracking();

            // 按通知类型筛选
            if (!string.IsNullOrWhiteSpace(filters.NotificationType))
            {
                query = query.Where(x => x.NotificationType == filters.NotificationType);
            }

            // 按状态筛选
            if (!string.IsNullOrWhiteSpace(filters.Status))
            {
                query = query.Where(x => x.Status == filters.Status);
            }

            var total = await query.CountAsync();

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            var list = await query
                .OrderByDescending(x => x.CreatedTime)
                .Skip(skip)
                .Take(filters.rows)
                .ToListAsync();

            return new PagedResult<NotificationLogEntity>
            {
                rows = list,
                records = total,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 获取用户未读通知数量
        /// </summary>
        public async Task<int> GetUnreadCountAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return 0;

            return await _context.Set<NotificationLogEntity>()
                .CountAsync(x => x.UserId == userId && x.IsRead == false);
        }

        /// <summary>
        /// 标记用户的所有未读通知为已读
        /// </summary>
        public async Task<bool> MarkAllAsReadAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return false;

            var unreadNotifications = await _context.Set<NotificationLogEntity>()
                .Where(x => x.UserId == userId && x.IsRead == false)
                .ToListAsync();

            if (!unreadNotifications.Any())
                return true;

            var now = DateTime.Now;
            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
                notification.ReadTime = now;
                notification.UpdatedTime = now;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 获取用户通知汇总（已读/未读数量）
        /// </summary>
        public async Task<NotificationSummaryDto> GetSummaryAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return new NotificationSummaryDto();
            }

            var query = _context.Set<NotificationLogEntity>()
                .Where(x => x.UserId == userId);

            var unreadCount = await query.CountAsync(x => x.IsRead == false);
            var readCount = await query.CountAsync(x => x.IsRead == true);
            var exceptionCount = await query.CountAsync(x => x.IsRead == null);
            var totalCount = await query.CountAsync();

            return new NotificationSummaryDto
            {
                UnreadCount = unreadCount,
                ReadCount = readCount,
                ExceptionCount = exceptionCount,
                TotalCount = totalCount
            };
        }

        /// <summary>
        /// 根据日志ID更新通知日志状态为成功
        /// </summary>
        public async Task<bool> UpdateStatusToSuccessAsync(string logId)
        {
            if (string.IsNullOrWhiteSpace(logId))
                return false;

            var logEntity = await _context.Set<NotificationLogEntity>()
                .FirstOrDefaultAsync(x => x.Id == logId);

            if (logEntity == null)
                return false;

            // 更新状态为成功
            logEntity.Status = "Success";
            logEntity.UpdatedTime = DateTime.Now;
            // 如果之前是队列状态，确保 IsRead 为 false（未读）
            if (logEntity.IsRead == null)
            {
                logEntity.IsRead = false;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 标记单条通知为已读
        /// </summary>
        public async Task<bool> MarkAsReadAsync(string logId, string userId)
        {
            if (string.IsNullOrWhiteSpace(logId) || string.IsNullOrWhiteSpace(userId))
                return false;

            var logEntity = await _context.Set<NotificationLogEntity>()
                .FirstOrDefaultAsync(x => x.Id == logId && x.UserId == userId);

            if (logEntity == null)
                return false;

            // 如果已经是已读状态，直接返回成功
            if (logEntity.IsRead == true)
                return true;

            var now = DateTime.Now;
            logEntity.IsRead = true;
            logEntity.ReadTime = now;
            logEntity.UpdatedTime = now;

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 批量标记通知为已读
        /// </summary>
        public async Task<bool> MarkBatchAsReadAsync(List<string> logIds, string userId)
        {
            if (logIds == null || !logIds.Any() || string.IsNullOrWhiteSpace(userId))
                return false;

            var notifications = await _context.Set<NotificationLogEntity>()
                .Where(x => logIds.Contains(x.Id) && x.UserId == userId && x.IsRead != true)
                .ToListAsync();

            if (!notifications.Any())
                return true;

            var now = DateTime.Now;
            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadTime = now;
                notification.UpdatedTime = now;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 获取指定用户待补偿的通知记录（队列中的消息）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>待补偿通知列表</returns>
        public async Task<List<NotificationLogEntity>> GetPendingQueueByUserAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new List<NotificationLogEntity>();

            // 仅查询状态为 Queued 且未读的通知，按创建时间升序补偿
            return await _context.Set<NotificationLogEntity>()
                .Where(x => x.UserId == userId
                            && x.Status == "Queued")
                .OrderBy(x => x.CreatedTime)
                .ToListAsync();
        }
    }
}


