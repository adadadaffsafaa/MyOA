using System;

namespace JC.Core.Models.Notifications
{
    /// <summary>
    /// 通知消息模型
    /// </summary>
    public class NotificationMessage
    {
        /// <summary>
        /// 通知标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 通知内容
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 通知类型（info, success, warning, error）
        /// </summary>
        public string Type { get; set; } = "info";

        /// <summary>
        /// 是否播放提示音
        /// </summary>
        public bool PlaySound { get; set; } = true;

        /// <summary>
        /// 是否显示桌面通知
        /// </summary>
        public bool ShowNotification { get; set; } = true;

        /// <summary>
        /// 通知时间戳
        /// </summary>
        public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        /// <summary>
        /// 可选：跳转链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 通知日志ID（用于补偿后更新日志状态）
        /// </summary>
        public string LogId { get; set; }
    }
}
