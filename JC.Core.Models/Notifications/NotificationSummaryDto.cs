namespace JC.Core.Models.Notifications
{
    /// <summary>
    /// 通知汇总DTO
    /// </summary>
    public class NotificationSummaryDto
    {
        /// <summary>
        /// 未读数量
        /// </summary>
        public int UnreadCount { get; set; }

        /// <summary>
        /// 已读数量
        /// </summary>
        public int ReadCount { get; set; }

        /// <summary>
        /// 异常数量（发送失败的通知）
        /// </summary>
        public int ExceptionCount { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public int TotalCount { get; set; }
    }
}

