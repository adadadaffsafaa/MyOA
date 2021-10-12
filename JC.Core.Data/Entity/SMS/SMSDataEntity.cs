using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    }
}
