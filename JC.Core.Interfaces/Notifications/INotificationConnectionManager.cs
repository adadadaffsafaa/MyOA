using JC.Core.Models.Notifications;
using System.Collections.Generic;

namespace JC.Core.Interfaces.Notifications
{
    /// <summary>
    /// 用于跟踪 SignalR 连接状态、在线用户及未送达通知的连接管理器
    /// </summary>
    public interface INotificationConnectionManager
    {
        /// <summary>
        /// 某个用户的连接建立
        /// </summary>
        void UserConnected(string userId, string connectionId);

        /// <summary>
        /// 某个用户的连接断开
        /// </summary>
        void UserDisconnected(string userId, string connectionId);

        /// <summary>
        /// 当前在线用户数量（以用户为单位）
        /// </summary>
        int GetOnlineUsersCount();

        /// <summary>
        /// 获取当前在线用户ID列表
        /// </summary>
        IReadOnlyCollection<string> GetOnlineUsers();

        /// <summary>
        /// 判断用户是否在线
        /// </summary>
        bool IsUserOnline(string userId);

        /// <summary>
        /// 将未送达通知加入待补偿队列
        /// </summary>
        void EnqueuePending(string userId, NotificationMessage notification);

        /// <summary>
        /// 取出并清空用户的所有待补偿通知
        /// </summary>
        IReadOnlyCollection<NotificationMessage> DequeuePending(string userId);
    }
}


