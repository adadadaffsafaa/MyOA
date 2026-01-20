using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Infrastructure.Utilities
{
    /// <summary>
    /// 钉钉应用配置（支持 appsettings.json + Docker 环境变量）
    /// </summary>
    public class DingTalkSetting
    {
        /// <summary>AgentId（微应用ID）</summary>
        public string AgentId { get; set; }

        /// <summary>企业CorpId</summary>
        public string CorpId { get; set; }

        /// <summary>应用AppKey</summary>
        public string AppKey { get; set; }

        /// <summary>应用AppSecret</summary>
        public string AppSecret { get; set; }
    }
}
