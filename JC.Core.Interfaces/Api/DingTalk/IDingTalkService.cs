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
        /// 获取钉钉用户id
        /// </summary>
        /// <param name="code">免登授权码</param>
        /// <param name="token">调用接口凭证</param>
        /// <returns></returns>
        string GetDingTalkUserId(string code, string token);
    }
}
