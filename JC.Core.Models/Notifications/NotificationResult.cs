using System;

namespace JC.Core.Models.Notifications
{
    /// <summary>
    /// 通知发送结果
    /// </summary>
    public class NotificationResult
    {
        /// <summary>
        /// 是否发送成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 异常信息（如果发送失败）
        /// </summary>
        public Exception Exception { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 是否找到目标用户连接
        /// </summary>
        public bool UserConnected { get; set; }

        /// <summary>
        /// 创建成功结果
        /// </summary>
        public static NotificationResult CreateSuccess(bool userConnected = true)
        {
            return new NotificationResult
            {
                Success = true,
                UserConnected = userConnected
            };
        }

        /// <summary>
        /// 创建失败结果
        /// </summary>
        public static NotificationResult CreateFailure(Exception exception, string errorMessage = null, bool userConnected = false)
        {
            return new NotificationResult
            {
                Success = false,
                Exception = exception,
                ErrorMessage = errorMessage ?? exception?.Message,
                UserConnected = userConnected
            };
        }
    }
}
