using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 个人货车跟进记录表
    /// </summary>
    [Description("个人货车跟进记录表实体")]
    public class PrivateTruckChangeContentEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Description("创建日期")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        [Description("创建者")]
        public string Creator { get; set; }

        /// <summary>
        /// 客户档案Id
        /// </summary>
        [Description("客户档案Id")]
        public string BasicInformationId { get; set; }

        /// <summary>
        /// 变更内容
        /// </summary>
        [Description("变更内容")]
        public string ModifiedContent { get; set; }

        /// <summary>
        /// 跟进类型
        /// </summary>
        [Description("跟进类型")]
        public string FollowUpType { get; set; }
    }
}