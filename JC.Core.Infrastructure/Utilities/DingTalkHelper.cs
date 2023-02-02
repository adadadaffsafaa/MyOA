using DingTalk.Api;
using DingTalk.Api.Request;
using DingTalk.Api.Response;
using System;
using System.Security.Cryptography;
using System.Text;

namespace JC.Core.Infrastructure.Utilities
{
    public class DingTalkHelper
    {
        /// <summary>
        /// 获取随机字符串
        /// </summary>
        /// <returns></returns>
        public static string GetNoncestr()
        {
            return EncryptHelper.GetMD5(Guid.NewGuid().ToString(), "UTF-8");
        }

        /// <summary>
        /// 获取时间戳
        /// </summary>
        /// <returns></returns>
        public static string GetTimeStamp()
        {
            return DateTimeHelper.GetUnixDateTime(DateTimeOffset.Now).ToString();
        }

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
        /// 获取给UI使用的钉钉信息包
        /// </summary>
        /// <param name="agentId">agentId</param>
        /// <param name="corpId">corpId</param>
        /// <param name="ticket">ticket</param>
        /// <param name="url">当前网页的URL，不包含#及其后面部分</param>
        /// <returns></returns>
        public static DingTalkUiPackage GetDingTalkUiPackage(string agentId, string corpId, string ticket, string url)
        {
            string timeStamp = GetTimeStamp();
            string noncestr = GetNoncestr();
            string signature = GetSignature(ticket, noncestr, timeStamp, url);
            return new DingTalkUiPackage(agentId, corpId, timeStamp, noncestr, signature);
        }

        /// <summary>
        /// 获取jsapi_ticket
        /// </summary>
        /// <param name="accessToken">accessToken</param>
        /// <returns></returns>
        public static OapiGetJsapiTicketResponse GetJsApiTicket(string accessToken)
        {
            IDingTalkClient client = new DefaultDingTalkClient("https://oapi.dingtalk.com/get_jsapi_ticket");
            OapiGetJsapiTicketRequest req = new();
            req.SetHttpMethod("GET");
            OapiGetJsapiTicketResponse rsp = client.Execute(req, accessToken);

            return rsp;
        }

        /// <summary>
        /// 获取权限验证的签名Signature
        /// </summary>
        /// <param name="ticket">ticket</param>
        /// <param name="noncestr">noncestr</param>
        /// <param name="timeStamp">timeStamp</param>
        /// <param name="url">url</param>
        /// <returns></returns>
        public static string GetSignature(string ticket, string noncestr, string timeStamp, string url)
        {
            string plain = "jsapi_ticket=" + ticket + "&noncestr=" + noncestr + "&timestamp=" + timeStamp + "&url=" + DecodeUrl(url);
            try
            {
                SHA256Managed sha256 = new();
                byte[] SHA256Data = Encoding.UTF8.GetBytes(plain);
                byte[] by = sha256.ComputeHash(SHA256Data);
                string ret = ByteToHex(by);
                return ret;
            }
            catch (Exception e)
            {
                throw new Exception(e.ToString());
            }
        }

        /// <summary>
        /// 字节数组转化成十六进制字符串
        /// </summary>
        /// <param name="hash">字节数组</param>
        /// <returns></returns>
        private static string ByteToHex(byte[] hash)
        {
            StringBuilder builder = new();
            for (int i = 0; i < hash.Length; i++)
            {
                builder.AppendFormat("{0:x2}", hash[i]);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 因为ios端上传递的url是encode过的，android是原始的url。开发者使用的也是原始url, 所以需要把参数进行一般urlDecode
        /// </summary>
        /// <param name="url">url</param>
        /// <returns></returns>
        private static string DecodeUrl(string url)
        {
            string urlDecode = System.Web.HttpUtility.UrlDecode(url, Encoding.UTF8);
            return urlDecode;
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
