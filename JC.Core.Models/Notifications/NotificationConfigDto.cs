using System;
using System.Collections.Generic;

namespace JC.Core.Models.Notifications
{
    /// <summary>
    /// 通知提醒配置DTO
    /// </summary>
    public class NotificationConfigDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 通知类型（如：GpsRenewalProveFreightTime）
        /// </summary>
        public string NotificationType { get; set; }

        /// <summary>
        /// 通知标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 通知内容模板
        /// </summary>
        public string MessageTemplate { get; set; }

        /// <summary>
        /// 通知类型（info/warning/error/success）
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 是否播放声音
        /// </summary>
        public bool PlaySound { get; set; }

        /// <summary>
        /// 是否显示桌面通知
        /// </summary>
        public bool ShowNotification { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 关联的用户列表
        /// </summary>
        public List<NotificationConfigUserDto> Users { get; set; }
    }
}

