using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.AbnormalDaily
{
    /// <summary>
    /// 异常说明表
    /// </summary>
    [Description("异常说明表")]
    public class AbnormalRemarkEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 异常池ID
        /// </summary>
        [Description("异常池ID")]
        public string AbnormalId { get; set; }

        /// <summary>
        /// 角色类型（Business / Coordinate / Manager）
        /// </summary>
        [Description("角色类型")]
        public string RoleType { get; set; }

        /// <summary>
        /// 说明内容
        /// </summary>
        [Description("说明内容")]
        public string Content { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [Description("用户")]
        public string CreatedBy { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Description("创建时间")]
        public DateTime CreatedTime { get; set; }
    }
}


