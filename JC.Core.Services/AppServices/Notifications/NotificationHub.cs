using JC.Core.Interfaces.Notifications;
using JC.Core.Models.Notifications;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Notifications
{
    /// <summary>
    /// SignalR Hub 用于实时推送通知
    /// </summary>
    public class NotificationHub : Hub
    {
        private readonly INotificationConnectionManager _connectionManager;

        public NotificationHub(INotificationConnectionManager connectionManager)
        {
            _connectionManager = connectionManager;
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

            // 发送该用户的待补偿通知
            var pendingList = _connectionManager.DequeuePending(userId);
            if (pendingList != null)
            {
                foreach (var notification in pendingList)
                {
                    await Clients.Group($"user_{userId}").SendAsync("ReceiveNotification", notification);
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
