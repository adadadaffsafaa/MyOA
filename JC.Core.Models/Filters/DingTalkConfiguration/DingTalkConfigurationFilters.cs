namespace JC.Core.Models.Filters.DingTalkConfiguration
{
    /// <summary>
    /// 钉钉设置查询类
    /// </summary>
    public class DingTalkConfigurationFilters : BaseFilter
    {
        /// <summary>
        /// 搜索参数
        /// </summary>
        public string TxtSearchKey { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 菜单地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 主键id
        /// </summary>
        public string Id { get; set; }
    }
}
