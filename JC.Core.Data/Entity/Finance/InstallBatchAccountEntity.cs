using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 新装批量挂账记录表
    /// </summary>
    [Description("新装批量挂账记录表实体")]
    public class InstallBatchAccountEntity : BaseEntity
    {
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
