using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 客户档案变更记录表
    /// </summary>
    [Description("客户档案变更记录表实体")]
    public class CustomerArchivesChangeContentEntity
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
        public string CustomerArchivesId { get; set; }

        /// <summary>
        /// 变更内容
        /// </summary>
        [Description("变更内容")]
        public string ModifiedContent { get; set; }

        /// <summary>
        /// 所属业务员Id
        /// </summary>
        [Description("所属业务员Id")]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Description("所属业务员")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 意向转行业时间
        /// </summary>
        [Description("意向转行业时间")]
        public DateTime? IntentionTransferIndustryTime { get; set; }

        /// <summary>
        /// 行业转意向时间
        /// </summary>
        [Description("行业转意向时间")]
        public DateTime? IndustryTransferIntentionTime { get; set; }
    }
}
