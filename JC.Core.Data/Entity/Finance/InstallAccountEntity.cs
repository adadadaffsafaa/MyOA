using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 新装挂账表
    /// </summary>
    [Description("新装挂账表实体")]
    public class InstallAccountEntity : BaseEntity
    {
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
        /// 隶属车队
        /// </summary>
        [Description("隶属车队")]
        [MaxLength(100)]
        public string MotorCade { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Description("车类型")]
        [MaxLength(100)]
        public string CarType { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        [Description("使用状态")]
        [MaxLength(100)]
        public string UseState { get; set; }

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
        /// 所属业务员ID
        /// </summary>
        [Description("所属业务员ID")]
        [MaxLength(36)]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Description("所属业务员")]
        [MaxLength(20)]
        public string BelongingBusiness { get; set; }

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
        /// 缴费方式
        /// </summary>
        [Description("缴费方式")]
        [MaxLength(36)]
        public string PaymentMode { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        [Description("安装费")]
        public decimal? InstallFee { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Description("服务费")]
        public decimal? ServiceFee { get; set; }

        /// <summary>
        /// 应收金额（安装费）
        /// </summary>
        [Description("应收金额")]
        public decimal? ReceivableAmount { get; set; }

        /// <summary>
        /// 已收金额
        /// </summary>
        [Description("已收金额")]
        public decimal? ReceivedAmount { get; set; }

        /// <summary>
        /// 未收金额（应收金额）
        /// </summary>
        [Description("未收金额")]
        public decimal? NotReceivedAmount { get; set; }

        /// <summary>
        /// 回款状态(未回款、部分回款、已回款)
        /// </summary>
        [Description("回款状态")]
        public string PaymentState { get; set; } = "未回款";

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
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }
    }
}
