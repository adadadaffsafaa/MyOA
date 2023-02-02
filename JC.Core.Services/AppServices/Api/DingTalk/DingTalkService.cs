using DingTalk.Api.Response;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.DingTalk;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.IO;
using System.Net;

namespace JC.Core.Services.AppServices.Api.DingTalk
{
    public class DingTalkService : IDingTalkService
    {
        private readonly IMemoryCache _memoryCache;

        public DingTalkService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        /// <summary>
        /// 获取钉钉 AccessToken
        /// </summary>
        /// <returns></returns>
        public string GetDingTalkAccessToken()
        {
            var dingTalkAccessToken = "";
            var exitstsDingTalkAccessToken = _memoryCache.TryGetValue("DingTalkAccessToken", out var cacheDingTalkAccessToken);
            if (!exitstsDingTalkAccessToken)
            {
                try
                {
                    OapiGettokenResponse tokenResponse = DingTalkHelper.GetAccessTokenResponse();
                    if (tokenResponse.Errcode == 0)
                    {
                        dingTalkAccessToken = tokenResponse.AccessToken;
                        long expiresIn = tokenResponse.ExpiresIn;
                        MemoryCacheEntryOptions options = new()
                        {
                            AbsoluteExpiration = DateTime.Now.AddSeconds(expiresIn - 60)
                        };
                        _memoryCache.Set("DingTalkAccessToken", dingTalkAccessToken, options);
                    }
                }
                catch (WebException ex)
                {
                    if (ex.Response != null)
                    {
                        string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                        throw new Exception($"response :{responseContent}", ex);
                    }
                    throw;
                }
            }
            else
            {
                dingTalkAccessToken = cacheDingTalkAccessToken.ToString();
            }

            return dingTalkAccessToken;
        }

        /// <summary>
        /// 获取钉钉 Ticket
        /// </summary>
        /// <returns></returns>
        public string GetDingTalkTicket()
        {
            var dingTalkTicket = "";
            var exitstsDingTalkTicket = _memoryCache.TryGetValue("DingTalkTicket", out var cacheDingTalkTicket);
            if (!exitstsDingTalkTicket)
            {
                try
                {
                    OapiGetJsapiTicketResponse ticketResponse = DingTalkHelper.GetJsApiTicket(GetDingTalkAccessToken());
                    if (ticketResponse.Errcode == 0)
                    {
                        dingTalkTicket = ticketResponse.Ticket;
                        long expiresIn = ticketResponse.ExpiresIn;
                        MemoryCacheEntryOptions options = new()
                        {
                            AbsoluteExpiration = DateTime.Now.AddSeconds(expiresIn - 60)
                        };
                        _memoryCache.Set("DingTalkTicket", dingTalkTicket, options);
                    }
                }
                catch (WebException ex)
                {
                    if (ex.Response != null)
                    {
                        string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                        throw new Exception($"response :{responseContent}", ex);
                    }
                    throw;
                }
            }
            else
            {
                dingTalkTicket = cacheDingTalkTicket.ToString();
            }

            return dingTalkTicket;
        }

        /// <summary>
        /// 获取给UI使用的钉钉信息包
        /// </summary>
        /// <param name="agentId">agentId</param>
        /// <param name="corpId">corpId</param>
        /// <param name="ticket">ticket</param>
        /// <param name="url">当前网页的URL，不包含#及其后面部分</param>
        /// <returns></returns>
        public DingTalkUiPackage GetDingTalkUiPackage(string agentId, string corpId, string ticket, string url)
        {
            return DingTalkHelper.GetDingTalkUiPackage(agentId, corpId, ticket, url);
        }

        /// <summary>
        /// 获取钉钉用户Id
        /// </summary>
        /// <param name="code">免登授权码</param>
        /// <param name="token">调用接口凭证</param>
        /// <returns></returns>
        public string GetDingTalkUserId(string code, string token)
        {
            //钉钉用户id
            string userId = "";
            OapiUserGetuserinfoResponse userInfo = DingTalkHelper.GetUserInfo(code, token);
            if (null != userInfo && !string.IsNullOrEmpty(userInfo.Userid))
            {
                userId = userInfo.Userid;
            }

            return userId;
        }
    }
}
