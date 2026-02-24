using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Notifications;
using JC.Core.Models.Enum;
using JC.Core.Models.Notifications;
using JC.Core.Services.AppServices.Keycloak;
using log4net;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Notifications
{
    /// <summary>
    /// 微信小程序订阅消息通知 client（OA -> 网关）
    /// </summary>
    public class WeappSubscribeNotifyClient : IWeappSubscribeNotifyClient
    {
        // 固定值（按你的需求写死）
        private const string TenantId = "ab4ddb94-9d6a-4229-a334-37c808a4b22d";
        private const string AppId = "wx093a32549cbdea2c";

        private readonly GatewayApiClient _gateway;
        private readonly ILog _log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(WeappSubscribeNotifyClient));

        public WeappSubscribeNotifyClient(GatewayApiClient gateway)
        {
            _gateway = gateway;
        }

        public async Task<StatusDto> SendAsync(WeappSubscribeSendRequest dto, CancellationToken ct = default)
        {
            if (dto == null)
                return new StatusDto { Success = false, Status = 400, Message = "入参不能为空" };

            if (string.IsNullOrWhiteSpace(dto.BizCode))
                return new StatusDto { Success = false, Status = 400, Message = "bizCode不能为空" };

            if (string.IsNullOrWhiteSpace(dto.ToKeycloakUserId))
                return new StatusDto { Success = false, Status = 400, Message = "toKeycloakUserId不能为空" };

            var path = $"/api/testing/weapp/subscribe/send/{TenantId}";

            // 注意：这里用匿名对象显式输出 camelCase 字段名（对齐接口文档）
            var body = new
            {
                appId = AppId,
                bizCode = dto.BizCode,
                toKeycloakUserId = dto.ToKeycloakUserId,
                bizId = dto.BizId,
                page = dto.Page,
                payload = dto.Payload ?? new { }
            };

            try
            {
                var resp = await _gateway.PostAsJsonAsync(path, body, ct);
                var respBody = await resp.Content.ReadAsStringAsync(ct);

                if (!resp.IsSuccessStatusCode)
                {
                    _log.Error($"Weapp subscribe send failed: {(int)resp.StatusCode} {resp.ReasonPhrase}\n{respBody}");
                    return new StatusDto
                    {
                        Success = false,
                        Status = (int)resp.StatusCode,
                        Message = $"发送订阅消息失败：{(int)resp.StatusCode} {resp.ReasonPhrase}",
                        Data = respBody
                    };
                }

                return new StatusDto
                {
                    Success = true,
                    Status = 200,
                    Message = "发送订阅消息成功",
                    Data = respBody
                };
            }
            catch (Exception ex)
            {
                _log.Error($"Weapp subscribe send exception: {ex.Message}", ex);
                return new StatusDto
                {
                    Success = false,
                    Status = 500,
                    Message = $"发送订阅消息异常：{ex.Message}"
                };
            }
        }
    }
}


