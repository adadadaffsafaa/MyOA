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

        public string GetDingTalkAccessToken()
        {
            var dingTalkAccessToken = "";
            var exitstsDingTalkAccessToken = _memoryCache.TryGetValue("DingTalkAccessToken", out var cacheDingTalkAccessToken);
            if (!exitstsDingTalkAccessToken)
            {
                try
                {
                    OapiGettokenResponse tokenResponse = DingDingHelper.GetAccessTokenResponse();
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

        public string GetDingTalkUserId(string code, string token)
        {
            //钉钉用户id
            string userId = "";
            OapiUserGetuserinfoResponse userInfo = DingDingHelper.GetUserInfo(code, token);
            if (null != userInfo && !string.IsNullOrEmpty(userInfo.Userid))
            {
                userId = userInfo.Userid;
            }

            return userId;
        }
    }
}
