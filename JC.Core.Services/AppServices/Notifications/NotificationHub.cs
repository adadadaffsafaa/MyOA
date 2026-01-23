using JC.Core.Interfaces.Notifications;
using JC.Core.Models.Notifications;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Linq;

namespace JC.Core.Services.AppServices.Notifications
{
    /// <summary>
    /// SignalR Hub 用于实时推送通知
    /// </summary>
    public class NotificationHub : Hub
    {
        private readonly INotificationConnectionManager _connectionManager;
        private readonly INotificationLogService _notificationLogService;

        public NotificationHub(INotificationConnectionManager connectionManager, INotificationLogService notificationLogService)
        {
            _connectionManager = connectionManager;
            _notificationLogService = notificationLogService;
        }

        private string GetUserId()
        {
            return Context.User?.FindFirst("LoginUserId")?.Value
                   ?? Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        /// <summary>
        /// 客户端连接时调用
        /// </summary>
        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();
            if (!string.IsNullOrWhiteSpace(userId))
            {
                _connectionManager.UserConnected(userId, Context.ConnectionId);
            }

            await base.OnConnectedAsync();
        }

        /// <summary>
        /// 客户端断开连接时调用
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var userId = GetUserId();
            if (!string.IsNullOrWhiteSpace(userId))
            {
                _connectionManager.UserDisconnected(userId, Context.ConnectionId);
            }

            await base.OnDisconnectedAsync(exception);
        }

        /// <summary>
        /// 加入用户组（用于向特定用户推送），并尝试发送待补偿通知
        /// </summary>
        public async Task JoinUserGroup(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return;

            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");

            // 将当前连接标记为在线
            _connectionManager.UserConnected(userId, Context.ConnectionId);

            // 从通知日志中获取该用户的待补偿通知（避免依赖内存队列，防止服务重启导致数据丢失）
            var pendingLogs = await _notificationLogService.GetPendingQueueByUserAsync(userId);
            if (pendingLogs != null && pendingLogs.Any())
            {
                // 只推送最近 3 条，其余的直接标记为成功，避免一次性补偿过多打扰用户
                var ordered = pendingLogs
                    .OrderByDescending(x => x.CreatedTime)
                    .ToList();

                var logsToSend = ordered.Take(3).ToList();
                var logsToMarkOnly = ordered.Skip(3).ToList();

                // 最近 3 条：真正补偿推送
                foreach (var log in logsToSend)
                {
                    try
                    {
                        var notification = new NotificationMessage
                        {
                            Title = log.Title,
                            Message = log.Content,
                            // 日志中目前未持久化前端样式类型，这里统一使用 info，前端仍然可以正常展示
                            Type = "info",
                            PlaySound = log.PlaySound,
                            ShowNotification = log.ShowNotification,
                            LogId = log.Id
                        };

                        await Clients.Group($"user_{userId}").SendAsync("ReceiveNotification", notification);

                        // 补偿发送成功后，更新 NotificationLog 状态为成功
                        await _notificationLogService.UpdateStatusToSuccessAsync(log.Id);
                    }
                    catch (Exception ex)
                    {
                        // 记录发送失败，但不影响其他通知的发送
                        // 可以在这里记录日志
                    }
                }

                // 剩余的历史队列记录：不再推送，只在日志中标记为已成功，避免骚扰用户
                foreach (var log in logsToMarkOnly)
                {
                    try
                    {
                        await _notificationLogService.UpdateStatusToSuccessAsync(log.Id);
                    }
                    catch (Exception ex)
                    {
                        // 忽略单条更新失败，避免影响整体流程
                    }
                }
            }
        }

        /// <summary>
        /// 离开用户组
        /// </summary>
        public async Task LeaveUserGroup(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return;

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");
            _connectionManager.UserDisconnected(userId, Context.ConnectionId);
        }
    }
}
