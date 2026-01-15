namespace JC.Core.Models.Filters.Notifications
{
    /// <summary>
    /// 通知记录搜索过滤器
    /// </summary>
    public class NotificationLogFilters : BaseFilter
    {
        /// <summary>
        /// 用户ID（必填，只查询当前用户的通知）
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 是否已读（true-已读，false-未读，null-全部）
        /// </summary>
        public bool? IsRead { get; set; }

        /// <summary>
        /// 通知类型
        /// </summary>
        public string NotificationType { get; set; }

        /// <summary>
        /// 状态（Success/Queued/Failed）
        /// </summary>
        public string Status { get; set; }
    }
}

