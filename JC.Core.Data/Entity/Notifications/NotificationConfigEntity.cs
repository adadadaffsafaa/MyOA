using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace JC.Core.Data.Entity.Notifications
{
    /// <summary>
    /// 通知提醒配置实体
    /// </summary>
    [Description("通知提醒配置")]
    public class NotificationConfigEntity : BaseEntity
    {
        /// <summary>
        /// 通知类型（如：GpsRenewalProveFreightTime）
        /// </summary>
        [Description("通知类型")]
        public string NotificationType { get; set; }

        /// <summary>
        /// 通知标题
        /// </summary>
        [Description("通知标题")]
        public string Title { get; set; }

        /// <summary>
        /// 通知内容模板（支持占位符，如：{count}）
        /// </summary>
        [Description("通知内容模板")]
        public string MessageTemplate { get; set; }

        /// <summary>
        /// 通知类型（info/warning/error/success）
        /// </summary>
        [Description("通知类型")]
        public string Type { get; set; }

        /// <summary>
        /// 是否播放声音
        /// </summary>
        [Description("是否播放声音")]
        public bool PlaySound { get; set; }

        /// <summary>
        /// 是否显示桌面通知
        /// </summary>
        [Description("是否显示桌面通知")]
        public bool ShowNotification { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Description("是否启用")]
        public bool IsEnabled { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remark { get; set; }

        /// <summary>
        /// 关联的用户列表
        /// </summary>
        [Description("关联的用户列表")]
        public virtual ICollection<NotificationConfigUserEntity> Users { get; set; }
    }
}

