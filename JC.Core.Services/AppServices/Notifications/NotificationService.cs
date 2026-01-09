using JC.Core.Interfaces.Notifications;
using JC.Core.Models.Notifications;
using log4net;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Utilities;

namespace JC.Core.Services.AppServices.Notifications
{
    /// <summary>
    /// 通知服务实现
    /// </summary>
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ILog _log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(NotificationService));

        public NotificationService(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        /// <summary>
        /// 向所有客户端发送通知
        /// </summary>
        public async Task<NotificationResult> SendNotificationToAllAsync(string title, string message, string type = "info", bool playSound = true, bool showNotification = true)
        {
            try
            {
                var notification = new NotificationMessage
                {
                    Title = title,
                    Message = message,
                    Type = type,
                    PlaySound = playSound,
                    ShowNotification = showNotification
                };

                await _hubContext.Clients.All.SendAsync("ReceiveNotification", notification);
                return NotificationResult.CreateSuccess();
            }
            catch (Exception ex)
            {
                return NotificationResult.CreateFailure(ex, $"向所有客户端发送通知失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 向指定用户发送通知
        /// </summary>
        public async Task<NotificationResult> SendNotificationToUserAsync(string userId, string title, string message, string type = "info", bool playSound = true, bool showNotification = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    _log.Warn("发送通知失败: 用户ID为空");
                    return NotificationResult.CreateFailure(null, "用户ID不能为空", false);
                }

                var notification = new NotificationMessage
                {
                    Title = title,
                    Message = message,
                    Type = type,
                    PlaySound = playSound,
                    ShowNotification = showNotification
                };

                var groupName = $"user_{userId}";
                
                _log.Info($"准备向用户发送通知 - 用户ID: {userId}, 组名: {groupName}, 标题: {title}");
                
                // 检查是否有用户连接到该组（通过尝试发送来检测）
                var clients = _hubContext.Clients.Group(groupName);
                
                // 发送通知
                await clients.SendAsync("ReceiveNotification", notification);
                
                _log.Info($"通知已发送到 SignalR Hub - 用户ID: {userId}, 组名: {groupName}");
                
                // 注意：SignalR 不会抛出异常即使没有客户端连接，所以这里假设发送成功
                // 实际是否收到取决于客户端是否已连接并加入组
                // 如果客户端未连接，通知会被 SignalR 丢弃，但不会抛出异常
                return NotificationResult.CreateSuccess(true);
            }
            catch (Exception ex)
            {
                _log.Error($"向用户 {userId} 发送通知时发生异常", ex);
                return NotificationResult.CreateFailure(ex, $"向用户 {userId} 发送通知失败: {ex.Message}", false);
            }
        }

        /// <summary>
        /// 向指定用户组发送通知
        /// </summary>
        public async Task<NotificationResult> SendNotificationToUsersAsync(string[] userIds, string title, string message, string type = "info", bool playSound = true, bool showNotification = true)
        {
            try
            {
                if (userIds == null || userIds.Length == 0)
                {
                    return NotificationResult.CreateFailure(null, "用户ID数组不能为空", false);
                }

                var notification = new NotificationMessage
                {
                    Title = title,
                    Message = message,
                    Type = type,
                    PlaySound = playSound,
                    ShowNotification = showNotification
                };

                foreach (var userId in userIds)
                {
                    if (!string.IsNullOrWhiteSpace(userId))
                    {
                        await _hubContext.Clients.Group($"user_{userId}").SendAsync("ReceiveNotification", notification);
                    }
                }

                return NotificationResult.CreateSuccess(true);
            }
            catch (Exception ex)
            {
                return NotificationResult.CreateFailure(ex, $"向用户组发送通知失败: {ex.Message}", false);
            }
        }
    }
}
