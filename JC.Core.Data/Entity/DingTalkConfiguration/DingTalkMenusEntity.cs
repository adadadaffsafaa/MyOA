using System.ComponentModel;

namespace JC.Core.Data.Entity.DingTalkConfiguration
{
    /// <summary>
    /// 钉钉菜单
    /// </summary>
    [Description("钉钉菜单")]
    public class DingTalkMenusEntity : BaseEntity
    {
        /// <summary>
        /// 钉钉菜单名称
        /// </summary>
        [Description("钉钉菜单名称")]
        public string Name { get; set; }

        /// <summary>
        /// 钉钉菜单地址
        /// </summary>
        [Description("钉钉菜单地址")]
        public string Url { get; set; }
    }
}
