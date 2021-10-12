using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.XJData
{
    /// <summary>
    /// 客户信息表Entity
    /// </summary>
    [Description("客户信息表")]
    public class CustomerInfoEntity : BaseEntity
    {
        /// <summary>
        /// 维护跟进表id
        /// </summary>
        [Description("维护跟进表id")]
        public string MaintainDataID { get; set; }

        /// <summary>
        /// 客户id
        /// </summary>
        [Description("客户id")]
        public string XJUserID { get; set; }

        /// <summary>
        /// 沟通心得
        /// </summary>
        [Description("沟通心得")]
        public string CommunicateExperience { get; set; }
    }
}
