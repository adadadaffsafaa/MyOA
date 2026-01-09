using JC.Core.Interfaces.Notifications;
using JC.Core.Models.Notifications;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace JC.Core.Services.AppServices.Notifications
{
    /// <summary>
    /// 基于内存的连接管理器：用于在线状态统计和未送达通知补偿
    /// （进程内有效，重启后数据会丢失）
    /// </summary>
    public class NotificationConnectionManager : INotificationConnectionManager
    {
        // userId -> 该用户所有连接ID
        private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> _userConnections =
            new ConcurrentDictionary<string, ConcurrentDictionary<string, byte>>();

        // userId -> 待补偿通知队列
        private readonly ConcurrentDictionary<string, ConcurrentQueue<NotificationMessage>> _pendingNotifications =
            new ConcurrentDictionary<string, ConcurrentQueue<NotificationMessage>>();

        public void UserConnected(string userId, string connectionId)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(connectionId))
                return;

            var connections = _userConnections.GetOrAdd(userId, _ => new ConcurrentDictionary<string, byte>());
            connections[connectionId] = 0;
        }

        public void UserDisconnected(string userId, string connectionId)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(connectionId))
                return;

            if (_userConnections.TryGetValue(userId, out var connections))
            {
                connections.TryRemove(connectionId, out _);

                if (connections.IsEmpty)
                {
                    _userConnections.TryRemove(userId, out _);
                }
            }
        }

        public int GetOnlineUsersCount()
        {
            return _userConnections.Keys.Count;
        }

        public IReadOnlyCollection<string> GetOnlineUsers()
        {
            return _userConnections.Keys.ToList().AsReadOnly();
        }

        public bool IsUserOnline(string userId)
        {
            return !string.IsNullOrWhiteSpace(userId)
                   && _userConnections.TryGetValue(userId, out var connections)
                   && !connections.IsEmpty;
        }

        public void EnqueuePending(string userId, NotificationMessage notification)
        {
            if (string.IsNullOrWhiteSpace(userId) || notification == null)
                return;

            var queue = _pendingNotifications.GetOrAdd(userId, _ => new ConcurrentQueue<NotificationMessage>());
            queue.Enqueue(notification);
        }

        public IReadOnlyCollection<NotificationMessage> DequeuePending(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new List<NotificationMessage>().AsReadOnly();

            if (_pendingNotifications.TryRemove(userId, out var queue))
            {
                var list = new List<NotificationMessage>();
                while (queue.TryDequeue(out var msg))
                {
                    list.Add(msg);
                }
                return list.AsReadOnly();
            }

            return new List<NotificationMessage>().AsReadOnly();
        }
    }
}


