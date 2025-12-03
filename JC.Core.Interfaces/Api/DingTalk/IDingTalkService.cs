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
        /// <param name="agentId">应用id</param>
        /// <param name="userName">用户名称</param>
        /// <param name="userId">用户userid</param>
        /// <param name="dUserId">钉钉用户userid</param>
        /// <param name="associationId">关联表id</param>
        /// <param name="type">类型（0-安装、1-维护、2-入账、3-转网、4-续费证明、5、变更、6、一站式、7、定时）</param>
        /// <param name="content">正文内容</param>
        /// <param name="title">markdown 标题（text 模式可不传）</param>
        /// <param name="useMarkdown">true=markdown格式，false=text格式</param>
        Task<bool> SendWorkNoticeAsync(
            string accessToken,
            string agentId,
            string userName,
            string userId,
            string dUserId,
            string associationId,
            int type,
            string content,
            string? title = "工单提醒",
            bool useMarkdown = true);
    }
}
