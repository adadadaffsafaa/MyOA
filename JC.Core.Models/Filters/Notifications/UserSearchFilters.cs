namespace JC.Core.Models.Filters.Notifications
{
    /// <summary>
    /// 用户搜索过滤器（用于通知配置中选择用户）
    /// </summary>
    public class UserSearchFilters : BaseFilter
    {
        /// <summary>
        /// 用户名称（模糊查询）
        /// </summary>
        public string UserName { get; set; }
    }
}

