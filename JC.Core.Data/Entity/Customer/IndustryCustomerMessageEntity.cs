using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.Customer
{
    /// <summary>
    /// 行业客户信息表
    /// </summary>
    [Description("行业客户信息表")]
    public class IndustryCustomerMessageEntity : BaseEntity
    {
        /// <summary>
        /// 客户名称
        /// </summary>
        [Description("客户名称")]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 车队名
        /// </summary>
        [Description("车队名")]
        public string MotorCade { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 所属业务员id
        /// </summary>
        [Description("所属业务员id")]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Description("车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 服务起始时间
        /// </summary>
        [Description("服务起始时间")]
        public DateTime? ServiceBeginTime { get; set; }

        /// <summary>
        /// 服务截至时间
        /// </summary>
        [Description("服务截至时间")]
        public DateTime? ServiceEndTime { get; set; }

        /// <summary>
        /// 月份
        /// </summary>
        [Description("月份")]
        public string Month { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Description("服务费/年")]
        public decimal? ServiceFee { get; set; }

        /// <summary>
        /// 设备费/套(安装费)
        /// </summary>
        [Description("设备费/套")]
        public decimal? InstallFee { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Description("金额")]
        public decimal Money { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        [Description("服务类型")]
        public string FeeType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 状态  
        /// </summary>
        [Description("状态")]
        public string State { get; set; }

        /// <summary>
        /// 所属集团 
        /// </summary>
        [Description("所属集团 ")]
        public string MemberShipGroup { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Description("第一签约人")]
        public string FirstSigner { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Description("第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 所属人
        /// </summary>
        [Description("所属人")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Description("自编号")]
        public string SelfMadeNumber { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        [Description("使用状态")]
        public string UseState { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        [Description("应收金额")]
        public decimal ReceivablesMoney { get; set; }

        /// <summary>
        /// 优惠金额（默认0）
        /// </summary>
        [Description("优惠金额")]
        public decimal? PreferentialAmount { get; set; } = 0;

        /// <summary>
        /// 优惠月数（默认0）
        /// </summary>
        [Description("优惠月数")]
        public int PreferentialMonths { get; set; } = 0;

        /// <summary>
        /// 业务联系人
        /// </summary>
        [Description("业务联系人")]
        public string BusinessContacts { get; set; }

        /// <summary>
        /// 明细审核状态
        /// </summary>
        [Description("明细审核状态")]
        public string DetailAuditState { get; set; }

        /// <summary>
        /// 入账审核状态
        /// </summary>
        [Description("入账审核状态")]
        public string EntryAuditState { get; set; }

        /// <summary>
        /// 入账审核状态备注
        /// </summary>
        [Description("入账审核状态备注")]
        public string EntryAuditStateRemarks { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Description("入账业务员")]
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Description("入账金额")]
        public decimal? EntryMoney { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Description("入账时间")]
        public DateTime? EntryTime { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Description("入账方式")]
        public string EntryType { get; set; }

        /// <summary>
        /// 基础资料ID
        /// </summary>
        [Description("基础资料ID")]
        public string BasicinformationId { get; set; }

        /// <summary>
        /// 入账ID
        /// </summary>
        [Description("入账ID")]
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 入账业务员Id
        /// </summary>
        [Description("入账业务员Id")]
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 第一签约人id
        /// </summary>
        [Description("第一签约人id")]
        public string FirstSignerId { get; set; }

        /// <summary>
        /// 新装表ID
        /// </summary>
        [Description("新装表ID")]
        public string InstallAccountId { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }

        /// <summary>
        /// 是否开票
        /// </summary>
        [Description("是否开票")]
        public bool IsNotInvoice { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Description("车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 入账备注
        /// </summary>
        [Description("入账备注")]
        public string EntryRemarks { get; set; }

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
