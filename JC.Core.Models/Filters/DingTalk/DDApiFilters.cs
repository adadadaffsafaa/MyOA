namespace JC.Core.Models.Filters.DingTalk
{
    /// <summary>
    /// 钉钉H5页面的参数集
    /// </summary>
    public class DDApiFilters : BaseFilter
    {
        /// <summary>
        /// 钉钉免登授权码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 所属业务员Ids
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 获取选定时间
        /// </summary>
        public string TimeStr { get; set; }
    }
}
