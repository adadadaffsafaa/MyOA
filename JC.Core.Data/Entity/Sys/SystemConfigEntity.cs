using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 系统配置
    /// </summary>
    [Description("系统配置")]
    public class SystemConfigEntity : BaseEntity
    {
        /// <summary>
        /// 系统名称
        /// </summary>
        [Description("系统名称")]
        public string SystemName { get; set; }

        /// <summary>
        /// 数据初始化是否完成
        /// </summary>
        [Description("数据初始化是否完成")]
        public bool IsDataInited { get; set; }

        /// <summary>
        /// 数据初始化时间
        /// </summary>
        [Description("数据初始化时间")]
        public DateTime DataInitedDate { get; set; }
    }
}
