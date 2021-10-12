namespace JC.Core.Models.Filters
{
    /// <summary>
    /// 用户搜索过滤器
    /// </summary>
    public class TypeFilters : BaseFilter
    {
        /// <summary>
        /// 字典编码
        /// </summary>
        public string TypeGroupCode { get; set; }

        /// <summary>
        /// 字典名称
        /// </summary>
        public string TypeGroupName { get; set; }

        /// <summary>
        /// 字典项值
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 字典项编码
        /// </summary>
        public string TypeCode { get; set; }


    }
}
