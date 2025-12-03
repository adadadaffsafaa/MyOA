using DingTalk.Api.Response;
using JC.Core.Data;
using JC.Core.Data.Entity.DingTalkConfiguration;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.DingTalk;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.DingTalk
{
    public class DingTalkService : IDingTalkService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly MySQLContext _context;

        public DingTalkService(IMemoryCache memoryCache, MySQLContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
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

        /// <summary>
        /// 发送钉钉工作通知给个人（支持 text / markdown）
        /// </summary>
        /// <param name="accessToken">token</param>
        /// <param name="agentId">应用id</param>
        /// <param name="userName">用户名称</param>
        /// <param name="userId">用户userid</param>
        /// <param name="dUserId">钉钉用户userid</param>
        /// <param name="associationId">关联表id</param>
        /// <param name="type">类型（0-安装、1-维护、2-入账、3-转网、4-续费证明、5、变更、6、一站式、7、定时）</param>
        /// <param name="content">正文内容</param>
        /// <param name="title">markdown 标题（text 模式可不传）</param>
        /// <param name="useMarkdown">true=markdown格式，false=text格式</param>
        public async Task<bool> SendWorkNoticeAsync(
            string accessToken,
            string agentId,
            string userName,
            string userId,
            string dUserId,
            string associationId,
            int type,
            string content,
            string title,
            bool useMarkdown)
        {
            var url = $"https://oapi.dingtalk.com/topapi/message/corpconversation/asyncsend_v2?access_token={accessToken}";

            object msgBody;

            if (useMarkdown)
            {
                msgBody = new
                {
                    msgtype = "markdown",
                    markdown = new
                    {
                        title = title,
                        text = content
                    }
                };
            }
            else
            {
                msgBody = new
                {
                    msgtype = "text",
                    text = new
                    {
                        content = content
                    }
                };
            }

            var body = new
            {
                agent_id = agentId,
                userid_list = dUserId,
                msg = msgBody
            };

            var jsonBody = JsonConvert.SerializeObject(body);

            using var client = new HttpClient();
            var response = await client.PostAsync(
                url,
                new StringContent(jsonBody, Encoding.UTF8, "application/json")
            );

            var result = await response.Content.ReadAsStringAsync();
            var jo = JsonConvert.DeserializeObject<DingTalkResponse>(result);

            DingTalkNoticeEntity entity = new()
            {
                Id = Guid.NewGuid().ToString("N"),
                Content = content,
                NoticeName = userName,
                NoticeUserId = userId,
                NoticeDUserId = dUserId,
                NoticeTime = DateTime.Now,
                AssociationId = associationId,
                Type = type,
                SendStatus = jo.errmsg
            };
            await _context.DingTalkNotice.AddAsync(entity);
            await _context.SaveChangesAsync();

            return jo != null && jo.errcode == 0;
        }

        /// <summary>
        /// 钉钉通用响应格式
        /// </summary>
        private class DingTalkResponse
        {
            public int errcode { get; set; }
            public string errmsg { get; set; }
            public string request_id { get; set; }
            public long task_id { get; set; }
        }
    }
}
