using DingTalk.Api;
using DingTalk.Api.Request;
using DingTalk.Api.Response;

namespace JC.Core.Infrastructure.Utilities
{
    public class DingDingHelper
    {
        /// <summary>
        /// 获取包含 AccessToken 的数据实体
        /// </summary>
        /// <returns></returns>
        public static OapiGettokenResponse GetAccessTokenResponse()
        {
            OapiGettokenResponse oapiGettokenResponse = new();
            string appkey = Appsettings.app(new string[] { "DingTalkSetting", "AppKey" }).ObjToString(); //应用的唯一标识key
            string appsecret = Appsettings.app(new string[] { "DingTalkSetting", "AppSecret" }).ObjToString(); //应用的密钥
            if (!string.IsNullOrEmpty(appkey) && !string.IsNullOrEmpty(appsecret))
            {
                IDingTalkClient client = new DefaultDingTalkClient("https://oapi.dingtalk.com/gettoken");
                OapiGettokenRequest req = new() { Appkey = appkey, Appsecret = appsecret };
                req.SetHttpMethod("Get");
                oapiGettokenResponse = client.Execute(req);
            }
            return oapiGettokenResponse;
        }

        /// <summary>
        /// 获取钉钉上的用户数据
        /// </summary>
        /// <param name="code">免登授权码</param>
        /// <param name="token">调用接口凭证</param>
        /// <returns></returns>
        public static OapiUserGetuserinfoResponse GetUserInfo(string code, string token)
        {
            //判断code是否为空，返回消息方便调试
            if (string.IsNullOrEmpty(code))
            {
                return null;
            }

            //判断token是否为空，返回消息方便调试
            if (string.IsNullOrEmpty(token))
            {
                return null;
            }

            IDingTalkClient client = new DefaultDingTalkClient("https://oapi.dingtalk.com/user/getuserinfo");
            OapiUserGetuserinfoRequest req = new()
            {
                Code = code
            };
            req.SetHttpMethod("GET");
            
            OapiUserGetuserinfoResponse rsp = client.Execute(req, token);
        
            return rsp;
        }
    }
}
