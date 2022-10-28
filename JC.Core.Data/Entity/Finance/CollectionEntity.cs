using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity.Finance
{
    /// <summary>
    /// 回款表
    /// </summary>
    [Description("回款表实体")]
    public class CollectionEntity : BaseEntity
    {
        // <summary>
        /// 行业客户入账id
        /// </summary>
        [Description("行业客户入账id")]
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 基础资料表Id
        /// </summary>
        [Description("基础资料表Id")]
        [MaxLength(36)]
        public string BasicInformationId { get; set; }

        /// <summary>
        /// 新装表Id
        /// </summary>
        [Description("新装表Id")]
        [MaxLength(36)]
        public string InstallId { get; set; }

        /// <summary>
        /// 新装挂账表Id
        /// </summary>
        [Description("新装挂账表Id")]
        [MaxLength(36)]
        public string InstallAccountId { get; set; }

        /// <summary>
        /// 批量Id
        /// </summary>
        [Description("批量Id")]
        [MaxLength(36)]
        public string BatchId { get; set; }

        /// <summary>
        /// 单位名称
        /// </summary>
        [Description("单位名称")]
        [MaxLength(200)]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 车类型【行业车或是个人货车】
        /// </summary>
        [Description("车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        [Description("隶属车队")]
        [MaxLength(100)]
        public string MotorCade { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        [MaxLength(50)]
        public string CarNum { get; set; }

        /// <summary>
        /// 车牌号
        /// 对 CarNum 作特殊处理，便于查询过滤
        /// 例如：CarNum 值为：吉AY6251（01号），处理后 CarNum_query 值为：吉AY6251
        /// </summary>
        [Description("用于查询车牌号")]
        [MaxLength(50)]
        public string CarNum_query { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Description("自编号")]
        [MaxLength(100)]
        public string SelfMadeNumber { get; set; }

        /// <summary>
        /// 车载号（终端ID号）
        /// </summary>
        [Description("车载号")]
        [MaxLength(20)]
        public string TerminalID { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Description("设备名称")]
        [MaxLength(100)]
        public string EquipmentName { get; set; }

        /// <summary>
        /// 部门Id
        /// </summary>
        [Description("部门Id")]
        [MaxLength(36)]
        public string DepartmentId { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        [Description("部门名称")]
        [MaxLength(200)]
        public string DepartmentName { get; set; }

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
        /// 所属业务员id
        /// </summary>
        [Description("所属业务员id")]
        [MaxLength(36)]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Description("所属业务员")]
        [MaxLength(20)]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 第一签约人ID
        /// </summary>
        [Description("第一签约人ID")]
        [MaxLength(36)]
        public string FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约人（业务员）
        /// </summary>
        [Description("第一签约人")]
        [MaxLength(20)]
        public string FirstSigner { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Description("第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        [Description("安装日期")]
        public DateTime? InstallDate { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        [Description("安装费")]
        public decimal? InstallFee { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Description("下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        [Description("应收金额")]
        public decimal? ReceivableAmount { get; set; } = 0;

        /// <summary>
        /// 入账金额（服务费）
        /// </summary>
        [Description("入账金额")]
        public decimal? EntryAmount { get; set; } = 0;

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
        /// 费用类型(服务费/安装费)
        /// </summary>
        [Description("费用类型")]
        [MaxLength(36)]
        public string CostType { get; set; }

        /// <summary>
        /// 本次应缴费时间(对应基础资料表的下次缴费时间)
        /// </summary>
        [Description("本次应缴费时间")]
        public DateTime? ThisTimePayDate { get; set; }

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
        /// 是否异常（默认false）
        /// </summary>
        [Description("是否异常")]
        public bool IsAbnormal { get; set; } = false;

        /// <summary>
        /// 市场费
        /// </summary>
        [Description("市场费")]
        public decimal? MarketFee { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        [Description("审核状态")]
        public string CheckStatus { get; set; } = "未审核";

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 旧(ServiceFeeRecords或是InstallPayment)表ID
        /// </summary>
        [Description("旧表ID")]
        public string OldId { get; set; }
    }
}
