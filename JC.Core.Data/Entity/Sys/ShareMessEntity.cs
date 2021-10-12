using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.Sys
{
    /// <summary>
    /// 技术心得Entity
    /// </summary>
    [Description("技术心得信息")]
    public class ShareMessEntity : BaseEntity
    {
        /// <summary>
        /// 故障描述
        /// </summary>
        [Description("故障描述")]
        public string troubleMess { get; set; }

        /// <summary>
        /// 分享内容
        /// </summary>
        [Description("分享内容")]
        public string shareMess { get; set; }

        /// <summary>
        /// 分享人
        /// </summary>
        [Description("分享人")]
        public string shareMan { get; set; }

        /// <summary>
        /// 分享时间
        /// </summary>
        [Description("分享时间")]
        public string shareDate { get; set; }

        //____________关联主表的字段___________________________

        /// <summary>
        /// 用户ID
        /// </summary>
        [Description("用户ID")]
        public string UserId { get; set; }

        ///_____________关联的表________________________
        /// <summary>
        /// 用户表关联：主
        /// </summary>
        [Description("用户表")]
        public virtual UserEntity Users { get; set; }
    }
}
