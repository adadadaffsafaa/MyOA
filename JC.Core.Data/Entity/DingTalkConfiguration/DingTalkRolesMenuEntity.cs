using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.DingTalkConfiguration
{
    /// <summary>
    /// 钉钉角色菜单关系实体
    /// </summary>
    [Description("钉钉角色菜单关系实体")]
    public class DingTalkRolesMenuEntity : BaseEntity
    {

        /// <summary>
        /// 钉钉角色ID
        /// </summary>
        [Description("钉钉角色ID")]
        public string DingTalkRoleId { get; set; }

        /// <summary>
        /// 钉钉菜单ID
        /// </summary>
        [Description("钉钉菜单ID")]
        public string DingTalkMenuId { get; set; }
    }
}
