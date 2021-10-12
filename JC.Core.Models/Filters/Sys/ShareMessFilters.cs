
using JC.Core.Models.Enum;

namespace JC.Core.Models.Filters
{
    /// <summary>
    /// 菜单搜索过滤器
    /// </summary>
    public class ShareMessFilters : BaseFilter
    {
        /// <summary>
        /// 故障描述
        /// </summary>
        public string TroubleMess { get; set; }

        /// <summary>
        /// 分享人
        /// </summary>
        public string ShareMan { get; set; }
    }
}

