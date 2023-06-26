using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        /// 主键id
        /// </summary>
        public string Id { get; set; }
    }
}
