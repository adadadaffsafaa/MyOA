using System;
using System.Collections.Generic;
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
    }
}
