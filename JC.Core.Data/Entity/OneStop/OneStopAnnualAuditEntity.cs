using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.OneStop
{
    /// <summary>
    /// 一站式年审实体表
    /// </summary>
    [Description("一站式年审实体表")]
    public class OneStopAnnualAuditEntity :BaseEntity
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
        ///  车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        ///  车载号
        /// </summary>
        [Description("车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        ///  一站式车辆类型
        /// </summary>
        [Description("一站式车辆类型")]
        public string OneStopCarType { get; set; }

        /// <summary>
        /// 购买时间
        /// </summary>
        [Description("购买时间")]
        public DateTime PurchaseDate { get; set; }

        /// <summary>
        /// 年审时间
        /// </summary>
        [Description("年审时间")]
        public DateTime AnnualAuditDate { get; set; }

        /// <summary>
        ///  业务种类
        /// </summary>
        [Description("业务种类")]
        public string BusinessTypes { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Description("联系人")]
        public string ContactPerson { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Description("联系电话")]
        public string ContactNumber { get; set; }

        /// <summary>
        /// 年审费
        /// </summary>
        [Description("年审费")]
        public decimal AnnualAuditFees { get; set; }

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

        /// <summary>
        /// 批量入账id
        /// </summary>
        [Description("批量入账id")]
        public string BatchRecordedId { get; set; }
    }
}
