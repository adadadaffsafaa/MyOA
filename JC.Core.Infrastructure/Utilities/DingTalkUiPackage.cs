namespace JC.Core.Infrastructure.Utilities
{
    public class DingTalkUiPackage
    {
        /// <summary>
        /// 钉钉AgentId
        /// </summary>
        public string AgentId
        {
            get;
            set;
        }

        /// <summary>
        /// 钉钉CorpId
        /// </summary>
        public string CorpId
        {
            get;
            set;
        }

        /// <summary>
        /// 时间戳
        /// </summary>
        public string TimeStamp
        {
            get;
            set;
        }

        /// <summary>
        /// 随机串
        /// </summary>
        public string NonceStr
        {
            get;
            set;
        }

        /// <summary>
        /// 签名
        /// </summary>
        public string Signature
        {
            get;
            set;
        }

        public DingTalkUiPackage(string agentId,string corpId, string timeStamp, string nonceStr, string signature)
        {
            AgentId = agentId;
            CorpId = corpId;
            TimeStamp = timeStamp;
            NonceStr = nonceStr;
            Signature = signature;
        }
    }
}
