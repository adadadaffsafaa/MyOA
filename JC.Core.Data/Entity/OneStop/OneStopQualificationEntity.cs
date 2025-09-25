using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.OneStop
{
    /// <summary>
    /// 一站式从业资格证表实体
    /// </summary>
    [Description("一站式从业资格证表实体")]
    public class OneStopQualificationEntity : BaseEntity
    {
        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }

        /// <summary>
        /// 所属人
        /// </summary>
        [Description("所属人")]
        public string BelongsPerson { get; set; }

        /// <summary>
        /// 所属人Id
        /// </summary>
        [Description("所属人id")]
        public string BelongsPersonId { get; set; }

        /// <summary>
        ///  名称
        /// </summary>
        [Description("名称")]
        public string Name { get; set; }

        /// <summary>
        ///  业务类型
        /// </summary>
        [Description("业务类型")]
        public string BusinessTypes { get; set; }

        /// <summary>
        ///  金额
        /// </summary>
        [Description("金额")]
        public decimal Amount { get; set; }

        /// <summary>
        /// 购买时间
        /// </summary>
        [Description("购买时间")]
        public DateTime PurchaseDate { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Description("入账方式")]
        public string EntryType { get; set; }

        /// <summary>
        /// 是否需要提醒
        /// </summary>
        [Description("是否需要提醒")]
        public bool IsNeedRemind { get; set; }

        /// <summary>
        /// 提醒的期限
        /// </summary>
        [Description("提醒的期限")]
        public int RemindDeadline { get; set; }

        /// <summary>
        /// 入账状态
        /// </summary>
        [Description("入账状态")]
        public string RecordedState { get; set; }

        /// <summary>
        /// 入账审核状态备注
        /// </summary>
        [Description("入账审核状态备注")]
        public string EntryAuditStateRemarks { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 实际收款人
        /// </summary>
        [Description("实际收款人")]
        public string RealityCollectionPeople { get; set; }

        /// <summary>
        /// 实际收款人id
        /// </summary>
        [Description("实际收款人id")]
        public string RealityCollectionPeopleId { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        [Description("审核人")]
        public string AuditName { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        [Description("审核时间")]
        public DateTime? AuditTime { get; set; }

        /// <summary>
        /// 保险系统id
        /// </summary>
        [Description("保险系统id")]
        public string InsurancePlatformId { get; set; }
    }
}
