namespace JC.Core.Models.Filters.Api
{
    /// <summary>
    /// API参数集
    /// </summary>
    public class ApiFilters
    {
        /// <summary>
        /// 所属业务员Ids
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 日期字符串(只含年月)
        /// </summary>
        public string DateStr { get; set; }
    }
}
