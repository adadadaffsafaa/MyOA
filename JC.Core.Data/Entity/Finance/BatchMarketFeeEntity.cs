using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 新装批量市场费记录表
    /// </summary>
    public class BatchMarketFeeEntity : BaseEntity
    {
        /// <summary>
        /// 服务费回款Id集
        /// </summary>
        [Description("服务费回款Id集")]
        public string ServiceFeeRecordsIds { get; set; }

        /// <summary>
        /// 新装回款Id集
        /// </summary>
        [Description("新装回款Id集")]
        public string InstallPaymentIds { get; set; }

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
