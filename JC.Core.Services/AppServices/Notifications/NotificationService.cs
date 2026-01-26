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
        private readonly INotificationConnectionManager _connectionManager;
        private readonly ILog _log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(NotificationService));

        public NotificationService(
            IHubContext<NotificationHub> hubContext,
            INotificationConnectionManager connectionManager)
        {
            _hubContext = hubContext;
            _connectionManager = connectionManager;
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
        public async Task<NotificationResult> SendNotificationToUserAsync(string userId, string title, string message, string type = "info", bool playSound = true, bool showNotification = true, string logId = null)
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
                    ShowNotification = showNotification,
                    LogId = logId // 设置日志ID，用于补偿后更新日志状态
                };

                var groupName = $"user_{userId}";

                _log.Info($"准备向用户发送通知 - 用户ID: {userId}, 组名: {groupName}, 标题: {title}, LogId: {logId}");

                // 如果用户当前在线，直接发送；否则加入待补偿队列
                if (_connectionManager.IsUserOnline(userId))
                {
                    var clients = _hubContext.Clients.Group(groupName);
                    await clients.SendAsync("ReceiveNotification", notification);
                    _log.Info($"通知已发送到在线用户 - 用户ID: {userId}, 组名: {groupName}");
                    return NotificationResult.CreateSuccess(true);
                }
                else
                {
                    // 用户不在线，不再依赖内存待补偿队列，改由 NotificationLog 记录并在用户下次上线时从数据库补偿
                    _log.Warn($"用户不在线，通知将通过 NotificationLog 记录为队列状态，待用户下次上线时补偿推送 - 用户ID: {userId}, 标题: {title}, LogId: {logId}");
                    // 视为发送请求成功，但 UserConnected = false（由上层根据该标记写入 Status = Queued）
                    var result = NotificationResult.CreateSuccess(false);
                    result.ErrorMessage = "用户当前不在线，通知已记录为待补偿状态";
                    return result;
                }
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
