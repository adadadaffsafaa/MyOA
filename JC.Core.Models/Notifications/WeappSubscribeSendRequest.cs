namespace JC.Core.Models.Notifications
{
    /// <summary>
    /// 小程序订阅消息发送入参（不包含 tenantId：tenantId 固定由客户端拼接在 URL 上）
    /// 
    /// 网关接口：
    /// POST /api/testing/weapp/subscribe/send/{tenantId}
    /// </summary>
    public class WeappSubscribeSendRequest
    {
        /// <summary>
        /// 业务码，例如：APPLICATION_REJECT_NOTICE
        /// </summary>
        public string BizCode { get; set; }

        /// <summary>
        /// 接收人 Keycloak 用户ID（sub）
        /// </summary>
        public string ToKeycloakUserId { get; set; }

        /// <summary>
        /// 业务ID（可选）
        /// </summary>
        public string BizId { get; set; }

        /// <summary>
        /// 小程序跳转页面（可选，允许 null）
        /// </summary>
        public string Page { get; set; }

        /// <summary>
        /// 消息 payload（任意结构）
        /// </summary>
        public object Payload { get; set; }
    }
}


