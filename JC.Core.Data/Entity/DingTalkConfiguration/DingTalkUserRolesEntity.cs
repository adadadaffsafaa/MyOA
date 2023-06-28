using System.ComponentModel;

namespace JC.Core.Data.Entity.DingTalkConfiguration
{
    /// <summary>
    /// 用户与钉钉角色关系实体
    /// </summary>
    [Description("用户与钉钉角色关系实体")]
    public class DingTalkUserRolesEntity : BaseEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [Description("用户ID")]
        public string UserId { get; set; }

        /// <summary>
        /// 钉钉角色ID
        /// </summary>
        [Description("钉钉角色ID")]
        public string DingTalkRoleId { get; set; }
    }
}
