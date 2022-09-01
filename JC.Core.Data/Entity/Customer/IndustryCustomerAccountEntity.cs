using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 行业客户入账表
    /// </summary>
    [Description("行业客户入账表实体")]
    public class IndustryCustomerAccountEntity : BaseEntity
    {
        /// <summary>
        /// 客户单位Id
        /// </summary>
        [Description("客户单位")]
        [MaxLength(36)]
        public string CustomerUnitId { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        [Description("客户单位")]
        [MaxLength(60)]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        [Description("所属集团")]
        [MaxLength(60)]
        public string MemberShipGroup { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        [MaxLength(20)]
        public string CustomerType { get; set; }

        /// <summary>
        /// 第一签约人Id
        /// </summary>
        [Description("第一签约人Id")]
        [MaxLength(36)]
        public string FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Description("第一签约人")]
        [MaxLength(20)]
        public string FirstSigner { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        [Description("第一签约时间")]
        [MaxLength(11)]
        public int CarCount { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Description("费用类型")]
        [MaxLength(10)]
        public string FeeType { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        [Description("应收金额")]
        [MaxLength(10)]
        public decimal? Money { get; set; }

        /// <summary>
        /// 所属业务员Id
        /// </summary>
        [Description("所属业务员Id")]
        [MaxLength(36)]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Description("业务负责人")]
        [MaxLength(20)]
        public string BusinessContacts { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Description("所属业务员")]
        [MaxLength(20)]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Description("第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 是否入账
        /// </summary>
        [Description("是否入账")]
        public bool IsEntry { get; set; }
    }
}