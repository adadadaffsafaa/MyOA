namespace JC.Core.Models.Filters.Notifications
{
    /// <summary>
    /// 通知提醒配置搜索过滤器
    /// </summary>
    public class NotificationConfigFilters : BaseFilter
    {
        /// <summary>
        /// 通知类型
        /// </summary>
        public string NotificationType { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool? IsEnabled { get; set; }
    }
}

