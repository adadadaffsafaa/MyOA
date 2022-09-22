using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.Customer
{
    /// <summary>
    /// 入账记录查询行业表
    /// </summary>
    [Description("入账记录查询行业表")]
    public class RecordEntryIndustryEntity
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
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新日期
        /// </summary>
        [Description("更新日期")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 客户全称
        /// </summary>
        [Description("客户全称")]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 车辆总数
        /// </summary>
        [Description("车辆总数")]
        public string CarSum { get; set; }

        /// <summary>
        /// 入账车辆数
        /// </summary>
        [Description("入账车辆数")]
        public string EntryCarNum { get; set; }

        /// <summary>
        /// 入账总金额
        /// </summary>
        [Description("入账总金额")]
        public decimal? EntryAmounts { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Description("入账业务员")]
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Description("费用类型")]
        public string CostType { get; set; }

        /// <summary>
        /// 所属业务员id
        /// </summary>
        [Description("所属业务员id")]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 行业入账id
        /// </summary>
        [Description("行业入账id")]
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Description("入账时间")]
        public DateTime? EntryDate { get; set; }
    }
}
