using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.SMS
{
    /// <summary>
    /// 短信模板
    /// </summary>
    public class SmsTemplateEntity:BaseEntity
    {
        /// <summary>
        /// 短信签名
        /// </summary>
        [Description("短信签名")]
        public string Sign { get; set; }

        /// <summary>
        /// 模板内容
        /// </summary>
        [Description("模板内容")]
        public string Content { get; set; }

        /// <summary>
        /// 发送场景
        /// </summary>
        [Description("发送场景")]
        public int Scene { get; set; }

        /// <summary>
        /// 模板代码
        /// </summary>
        [Description("模板代码")]
        public string TemplateCode { get; set; }

        /// <summary>
        /// 模板参数
        /// </summary>
        [Description("模板参数")]
        public string TemplateParam { get; set; }
    }
}
