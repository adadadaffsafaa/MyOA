using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 提成表
    /// </summary>
    [Description("提成表实体")]
    public class CommissionEntity : BaseEntity
    {
        // <summary>
        /// 外键Id
        /// </summary>
        [Description("外键Id")]
        [MaxLength(36)]
        public string ForeignKeysId { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Description("费用类型")]
        [MaxLength(36)]
        public string CostType { get; set; }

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
        /// 单位名称
        /// </summary>
        [Description("单位名称")]
        [MaxLength(200)]
        public string CostomerUnit { get; set; }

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
        /// 车载号（终端ID号）
        /// </summary>
        [Description("车载号")]
        [MaxLength(20)]
        public string TerminalID { get; set; }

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
        /// 安装日期
        /// </summary>
        [Description("安装日期")]
        public DateTime? InstallDate { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Description("第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 应回款时间（上次缴费时间）
        /// </summary>
        [Description("应回款时间")]
        public DateTime? ReceivablesTime { get; set; }

        /// <summary>
        /// 收款时间
        /// </summary>
        [Description("收款时间")]
        public DateTime? CollectionDate { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Description("入账金额")]
        public decimal? EntryAmount { get; set; }

        /// <summary>
        /// 提成金额
        /// </summary>
        [Description("提成金额")]
        public decimal? CommissionAmount { get; set; }

        /// <summary>
        /// 扣款金额
        /// </summary>
        [Description("扣款金额")]
        public decimal? DeductionAmount { get; set; }

        /// <summary>
        /// 剩余提成金额
        /// (剩余提成金额=提成金额-扣款金额-部门经费)
        /// </summary>
        [Description("剩余提成金额")]
        public decimal? SurplusCommissionAmount { get; set; }

        /// <summary>
        /// 是否已提成(true 已提成、false 未提成)
        /// </summary>
        [Description("是否已提成")]
        public bool IsCommission { get; set; } = false;

        /// <summary>
        /// 审核状态
        /// </summary>
        [Description("审核状态")]
        [MaxLength(20)]
        public string CheckStatus { get; set; }

        /// <summary>
        /// 扣款原因
        /// </summary>
        [Description("扣款原因")]
        public string DeductionReason { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 市场费
        /// </summary>
        [Description("市场费")]
        public decimal? MarketFee { get; set; }

        /// <summary>
        /// 部门经费
        /// </summary>
        [Description("部门经费")]
        public decimal? DepartmentFee { get; set; }

        /// <summary>
        /// 提成点数
        /// </summary>
        [Description("提成点数")]
        public decimal? CommissionPoint { get; set; }

        /// <summary>
        /// 提成模式【回款就算提成、回款完成才算提成】
        /// </summary>
        [Description("提成模式")]
        [MaxLength(36)]
        public string CommissionModel { get; set; }

        /// <summary>
        /// 是否异常（默认false）
        /// </summary>
        [Description("是否异常")]
        public bool IsAbnormal { get; set; } = false;
    }
}
