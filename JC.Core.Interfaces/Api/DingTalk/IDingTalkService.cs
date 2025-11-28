using JC.Core.Infrastructure.Utilities;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.DingTalk
{
    public interface IDingTalkService
    {
        /// <summary>
        /// 获取钉钉 AccessToken
        /// </summary>
        /// <returns></returns>
        string GetDingTalkAccessToken();

        /// <summary>
        /// 获取钉钉 Ticket
        /// </summary>
        /// <returns></returns>
        string GetDingTalkTicket();

        /// <summary>
        /// 获取给UI使用的钉钉信息包
        /// </summary>
        /// <param name="agentId">agentId</param>
        /// <param name="corpId">corpId</param>
        /// <param name="ticket">ticket</param>
        /// <param name="url">当前网页的URL，不包含#及其后面部分</param>
        /// <returns></returns>
        DingTalkUiPackage GetDingTalkUiPackage(string agentId, string corpId, string ticket, string url);

        /// <summary>
        /// 获取钉钉用户id
        /// </summary>
        /// <param name="code">免登授权码</param>
        /// <param name="token">调用接口凭证</param>
        /// <returns></returns>
        string GetDingTalkUserId(string code, string token);


        /// <summary>
        /// 发送钉钉工作通知给个人
        /// </summary>
        /// <param name="accessToken">token</param>
        /// <param name="_agentId">应用id</param>
        /// <param name="userId">钉钉用户userid</param>
        /// <param name="content">发送内容</param>
        Task<bool> SendWorkNoticeAsync(
            string accessToken,
            string agentId,
            string userId,
            string content,
            string? title = "工单提醒",
            bool useMarkdown = true);
    }
}
