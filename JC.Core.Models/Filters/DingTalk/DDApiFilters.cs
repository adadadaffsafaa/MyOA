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
        /// 入账业务员Id
        /// </summary>
        public string EntryBusinessId { get; set; }
    }
}
