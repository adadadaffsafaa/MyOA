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

        public DingTalkUiPackage(string agentId, string timeStamp, string nonceStr, string signature)
        {
            AgentId = agentId;
            TimeStamp = timeStamp;
            NonceStr = nonceStr;
            Signature = signature;
        }
    }
}
