using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.OneStop
{
    /// <summary>
    /// 一站式保险表实体
    /// </summary>
    [Description("一站式保险表实体")]
    public class OneStopInSuranceEntity : BaseEntity
    {

        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Description("车类型")]
        public string CarType { get; set; }

        /// <summary>
        ///  客户名称
        /// </summary>
        [Description("客户名称")]
        public string CustomerUnit { get; set; }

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
        /// 购买时间
        /// </summary>
        [Description("购买时间")]
        public DateTime PurchaseDate { get; set; }

        /// <summary>
        /// 保险到期时间
        /// </summary>
        [Description("保险到期时间")]
        public DateTime InSuranceExpireDate { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Description("联系人")]
        public string ContactPerson { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [Description("联系人电话")]
        public string ContactNumber { get; set; }

        /// <summary>
        /// 保险公司名称
        /// </summary>
        [Description("保险公司名称")]
        public string InSuranceCompanyName { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Description("入账方式")]
        public string EntryType { get; set; }

        /// <summary>
        /// 保险一状态
        /// </summary>
        [Description("保险一状态")]
        public string CommissionOneState { get; set; }

        /// <summary>
        /// 保险二状态
        /// </summary>
        [Description("保险二状态")]
        public string CommissionTwoState { get; set; }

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
        /// 财务支出备注
        /// </summary>
        [Description("财务支出备注")]
        public string FinanceSpendingRemarks { get; set; }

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
    }
}
