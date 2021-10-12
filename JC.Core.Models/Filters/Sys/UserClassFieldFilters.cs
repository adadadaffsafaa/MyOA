namespace JC.Core.Models.Filters
{
    public class UserClassFieldFilters : BaseFilter
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 获取或设置 实体类型全名
        /// </summary>
        public string ClassName { get; set; }
    }
}
