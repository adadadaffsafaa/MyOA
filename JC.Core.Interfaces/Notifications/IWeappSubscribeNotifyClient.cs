using JC.Core.Models.Enum;
using JC.Core.Models.Notifications;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Notifications
{
    /// <summary>
    /// 微信小程序订阅消息通知（OA -> 网关 -> 小程序）公共接口
    /// 
    /// 固定调用地址：
    /// {Gateway.BaseUrl}/api/testing/weapp/subscribe/send/{tenantId}
    /// 其中 tenantId 固定为：ab4ddb94-9d6a-4229-a334-37c808a4b22d
    /// appId 固定为：wx093a32549cbdea2c
    /// </summary>
    public interface IWeappSubscribeNotifyClient
    {
        /// <summary>
        /// 发送小程序订阅消息（appId/tenantId 在实现中固定）
        /// </summary>
        Task<StatusDto> SendAsync(WeappSubscribeSendRequest dto, CancellationToken ct = default);
    }
}


