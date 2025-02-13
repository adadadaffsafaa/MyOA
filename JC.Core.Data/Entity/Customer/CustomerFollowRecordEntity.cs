using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.Customer
{
    /// <summary>
    /// 客户跟进记录表实体
    /// </summary>
    [Description("客户跟进记录表实体")]
    public class CustomerFollowRecordEntity : BaseEntity
    {
        /// <summary>
        /// 跟进模式（客户跟进、费用跟进）
        /// </summary>
        [Description("跟进模式（客户跟进、费用跟进）")]
        public string FollowUpMode { get; set; }

        /// <summary>
        /// 客户档案Id
        /// </summary>
        [Description("客户档案Id")]
        public string CustomerArchivesId { get; set; }

        /// <summary>
        /// 客户联系表id
        /// </summary>
        [Description("客户联系表id")]
        public string CustomerContactId { get; set; }

        /// <summary>
        /// 跟进人id
        /// </summary>
        [Description("跟进人id")]
        public string FollowUpPersonId { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Description("客户名称")]
        public string CustomerName { get; set; }

        /// <summary>
        /// 跟进人
        /// </summary>
        [Description("跟进人")]
        public string FollowUpPerson { get; set; }

        /// <summary>
        /// 跟进类型
        /// </summary>
        [Description("跟进类型")]
        public string FollowUpType { get; set; }

        /// <summary>
        /// 上次跟进时间
        /// </summary>
        [Description("上次跟进时间")]
        public DateTime? LastFollowUpDate { get; set; }

        /// <summary>
        /// 下次跟进时间
        /// </summary>
        [Description("下次跟进时间")]
        public DateTime? NextFollowUpDate { get; set; }

        /// <summary>
        /// 跟进描述
        /// </summary>
        [Description("跟进描述")]
        public string FollowUpDescription { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [Description("地址")]
        public string Address { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }
    }
}
