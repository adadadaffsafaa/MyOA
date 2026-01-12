using JC.Core.Models.Notifications;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Notifications
{
    /// <summary>
    /// 通知服务接口
    /// </summary>
    public interface INotificationService
    {
        /// <summary>
        /// 向所有客户端发送通知
        /// </summary>
        /// <param name="title">通知标题</param>
        /// <param name="message">通知内容</param>
        /// <param name="type">通知类型（info, success, warning, error）</param>
        /// <param name="playSound">是否播放提示音</param>
        /// <param name="showNotification">是否显示桌面通知</param>
        Task<NotificationResult> SendNotificationToAllAsync(string title, string message, string type = "info", bool playSound = true, bool showNotification = true);

        /// <summary>
        /// 向指定用户发送通知
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="title">通知标题</param>
        /// <param name="message">通知内容</param>
        /// <param name="type">通知类型（info, success, warning, error）</param>
        /// <param name="playSound">是否播放提示音</param>
        /// <param name="showNotification">是否显示桌面通知</param>
        /// <param name="logId">通知日志ID（用于补偿后更新日志状态）</param>
        /// <returns>通知发送结果，包含成功状态和异常信息</returns>
        Task<NotificationResult> SendNotificationToUserAsync(string userId, string title, string message, string type = "info", bool playSound = true, bool showNotification = true, string logId = null);

        /// <summary>
        /// 向指定用户组发送通知
        /// </summary>
        /// <param name="userIds">用户ID数组</param>
        /// <param name="title">通知标题</param>
        /// <param name="message">通知内容</param>
        /// <param name="type">通知类型（info, success, warning, error）</param>
        /// <param name="playSound">是否播放提示音</param>
        /// <param name="showNotification">是否显示桌面通知</param>
        Task<NotificationResult> SendNotificationToUsersAsync(string[] userIds, string title, string message, string type = "info", bool playSound = true, bool showNotification = true);
    }
}
