using JC.Core.Data.Entity;
using System.ComponentModel;

namespace JC.Core.Data.Entity.Notifications
{
    /// <summary>
    /// 通知配置用户关联实体
    /// </summary>
    [Description("通知配置用户关联")]
    public class NotificationConfigUserEntity : BaseEntity
    {
        /// <summary>
        /// 通知配置ID
        /// </summary>
        [Description("通知配置ID")]
        public string NotificationConfigId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [Description("用户ID")]
        public string UserId { get; set; }

        /// <summary>
        /// 用户姓名（冗余字段，便于查询）
        /// </summary>
        [Description("用户姓名")]
        public string UserRealName { get; set; }

        /// <summary>
        /// 通知配置（导航属性）
        /// </summary>
        public virtual NotificationConfigEntity NotificationConfig { get; set; }
    }
}

