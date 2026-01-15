using System;

namespace JC.Core.Data.Entity.logging
{
    /// <summary>
    /// 通知推送记录表实体（仅负责持久化，不参与业务逻辑）
    /// </summary>
    public class NotificationLogEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 目标用户ID
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 目标用户姓名（冗余）
        /// </summary>
        public string UserRealName { get; set; }

        /// <summary>
        /// 通知类型（如：GpsRenewalProveFreightTime）
        /// </summary>
        public string NotificationType { get; set; }

        /// <summary>
        /// 通知标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 通知内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 是否播放声音
        /// </summary>
        public bool PlaySound { get; set; }

        /// <summary>
        /// 是否显示桌面通知
        /// </summary>
        public bool ShowNotification { get; set; }

        /// <summary>
        /// 推送状态（Success / Queued / Failed 等）
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 错误信息（仅失败时）
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 创建时间（推送时间）
        /// </summary>
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime? UpdatedTime { get; set; }

        /// <summary>
        /// 是否已读（true-已读，false-未读，null-异常状态）
        /// </summary>
        public bool? IsRead { get; set; }

        /// <summary>
        /// 阅读时间
        /// </summary>
        public DateTime? ReadTime { get; set; }
    }
}


