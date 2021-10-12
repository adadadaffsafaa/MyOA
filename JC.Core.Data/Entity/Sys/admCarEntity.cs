using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.Sys
{
    /// <summary>
    /// 
    /// </summary>
    public class admCarEntity : BaseEntity
    {
        /// <summary>
        /// SimID
        /// </summary>
        [Description("SimID")]
        public string SimID { get; set; }

        /// <summary>
        /// 微信昵称
        /// </summary>
        [Description("微信昵称")]
        public string WXName { get; set; }

        /// <summary>
        /// OpenID
        /// </summary>
        [Description("OpenID")]
        public string OpenID { get; set; }

        /// <summary>
        /// 车队
        /// </summary>
        [Description("车队")]
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        [Description("审核状态")]
        public string AuditStatus { get; set; }

        /// <summary>
        /// 录入时间
        /// </summary>
        [Description("录入时间")]
        public DateTime LRTime { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [Description("手机号")]
        public string Mobile { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [Description("姓名")]
        public string UserName { get; set; }

    }
}
