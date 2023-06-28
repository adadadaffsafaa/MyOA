namespace JC.Core.Models.Filters.DingTalk
{
    /// <summary>
    /// 钉钉参数集
    /// </summary>
    public class DDApiFilters : BaseFilter
    {
        /// <summary>
        /// 钉钉免登授权码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 当前网页的URL，不包含#及其后面部分
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 当前网页的URL，不包含#及其后面部分
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 当前网页的URL，不包含#及其后面部分
        /// </summary>
        public string MenuName { get; set; }
    }
}
