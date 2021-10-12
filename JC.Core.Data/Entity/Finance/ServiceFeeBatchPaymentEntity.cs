using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 服务费批量收款记录表
    /// </summary>
    [Description("服务费批量收款记录表实体")]
    public class ServiceFeeBatchPaymentEntity : BaseEntity
    {
        /// <summary>
        /// 应收金额
        /// </summary>
        [Description("应收金额")]
        public decimal? ReceivableAmount { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Description("入账金额")]
        public decimal? EntryAmount { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Description("入账时间")]
        public DateTime? EntryDate { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Description("入账方式")]
        [MaxLength(36)]
        public string EntryType { get; set; }

        /// <summary>
        /// 缴费方式
        /// </summary>
        [Description("缴费方式")]
        [MaxLength(36)]
        public string PaymentMode { get; set; }

        /// <summary>
        /// 本次应缴费时间
        /// </summary>
        [Description("本次应缴费时间")]
        public DateTime? LastTimePayDate { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Description("下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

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
        /// 基础资料挂账Id集
        /// </summary>
        [Description("基础资料挂账Id集")]
        public string BasicInformationIds { get; set; }

        /// <summary>
        /// 车牌号集
        /// </summary>
        [Description("车牌号集")]
        public string CarNums { get; set; }

        /// <summary>
        /// 安装业务员ID
        /// </summary>
        [Description("安装业务员ID")]
        [MaxLength(36)]
        public string BusinessId { get; set; }

        /// <summary>
        /// 安装业务员
        /// </summary>
        [Description("安装业务员")]
        [MaxLength(20)]
        public string Business { get; set; }

        /// <summary>
        /// 入账业务员ID
        /// </summary>
        [Description("入账业务员ID")]
        [MaxLength(36)]
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Description("入账业务员")]
        [MaxLength(20)]
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 市场费
        /// </summary>
        [Description("市场费")]
        public decimal? MarketFee { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }
    }
}
