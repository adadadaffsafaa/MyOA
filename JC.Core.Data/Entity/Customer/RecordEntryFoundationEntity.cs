using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.Customer
{
    /// <summary>
    /// 入账记录查询基础表
    /// </summary>
    [Description("入账记录查询基础表")]
    public class RecordEntryFoundationEntity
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
        /// 入账时间
        /// </summary>
        [Description("入账时间")]
        public DateTime? EntryDate { get; set; }

        /// <summary>
        /// 客户全称
        /// </summary>
        [Description("客户全称")]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Description("入账金额")]
        public decimal? EntryAmount { get; set; }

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
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 车类型【行业车或是个人货车】
        /// </summary>
        [Description("车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Description("费用类型")]
        public string CostType { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Description("入账业务员")]
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员id
        /// </summary>
        [Description("入账业务员id")]
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Description("车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Description("入账方式")]
        public string EntryType { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Description("自编号")]
        public string SelfMadeNumber { get; set; }

        /// <summary>
        /// 应回款时间
        /// </summary>
        [Description("应回款时间")]
        public DateTime? ReceivablesTime { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Description("下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Description("所属业务员")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 所属业务员id
        /// </summary>
        [Description("所属业务员id")]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 行业入账ID
        /// </summary>
        [Description("行业入账Id")]
        public string IndustryCustomerAccountId { get; set; }
    }
}
