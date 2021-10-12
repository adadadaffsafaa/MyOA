using System;
using System.Collections.Generic;

namespace JC.Core.Models
{
    /// <summary>
    /// 技术心得DTO
    /// </summary>
    public class ShareMessDto
    {
        /// <summary>
        /// ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        public string TroubleMess { get; set; }

        /// <summary>
        /// 分享内容
        /// </summary>
        public string ShareMess { get; set; }

        /// <summary>
        /// 分享人
        /// </summary>
        public string ShareMan { get; set; }

        /// <summary>
        /// 分享时间
        /// </summary>
        public string ShareDate { get; set; }
        
    }
}
