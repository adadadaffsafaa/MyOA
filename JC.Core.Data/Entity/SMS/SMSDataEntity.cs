using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Data.Entity.SMS
{
    /// <summary>
    /// 测试实体
    /// </summary>
    [Description("测试实体")]
    public class SMSDataEntity: BaseEntity
    {
        /// <summary>
        /// 短信内容
        /// </summary>
        [Description("短信内容")]
        public string Content { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        [Description("手机号码")]
        public string Phone { get; set; }

        /// <summary>
        /// 发送状态
        /// </summary>
        [Description("发送状态")]
        public int Status { get; set; }

        /// <summary>
        /// 发送场景
        /// </summary>
        [Description("发送场景")]
        public int Scene { get; set; }

        /// <summary>
        /// 发送异常信息
        /// </summary>
        [Description("发送异常信息")]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// 发送回执 ID
        /// </summary>
        [Description("发送回执ID")]
        public string BizId { get; set; }
    }
}
