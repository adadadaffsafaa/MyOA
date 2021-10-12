namespace JC.Core.Models.Filters
{
    /// <summary>
    /// 用户搜索过滤器
    /// </summary>
    public class UserFilters : BaseFilter
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
    }
}
