using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class CommissionUpdateDto
    {
        /// <summary>
        /// 外键Id
        /// </summary>
        [Display(Name = "外键Id")]
        public String ForeignKeysId { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Display(Name = "费用类型")]
        public string CostType { get; set; }

        /// <summary>
        /// 部门Id
        /// </summary>
        [Display(Name = "部门Id")]
        public String DepartmentId { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        [Display(Name = "部门名称")]
        public String DepartmentName { get; set; }

        /// <summary>
        /// 部门名称扩展
        /// </summary>
        [Display(Name = "部门名称扩展")]
        public String DepartmentNameExt { get; set; }

        /// <summary>
        /// 单位名称
        /// </summary>
        [Display(Name = "单位名称")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        /// 车牌号
        /// 对 CarNum 作特殊处理，便于查询过滤
        /// 例如：CarNum 值为：吉AY6251（01号），处理后 CarNum_query 值为：吉AY6251
        /// </summary>
        [Display(Name = "用于查询过滤车牌号")]
        public String CarNum_query { get; set; }

        /// <summary>
        /// 车载号（终端ID号）
        /// </summary>
        [Display(Name = "车载号")]
        public String TerminalID { get; set; }

        /// <summary>
        /// 安装业务员ID
        /// </summary>
        [Display(Name = "安装业务员ID")]
        public String BusinessId { get; set; }

        /// <summary>
        /// 安装业务员
        /// </summary>
        [Display(Name = "安装业务员")]
        public String Business { get; set; }

        /// <summary>
        /// 安装业务员扩展
        /// </summary>
        [Display(Name = "安装业务员扩展")]
        public String BusinessExt { get; set; }

        /// <summary>
        /// 入账业务员ID
        /// </summary>
        [Display(Name = "入账业务员ID")]
        public String EntryBusinessId { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员")]
        public String EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员扩展
        /// </summary>
        [Display(Name = "入账业务员扩展")]
        public String EntryBusinessExt { get; set; }

        /// <summary>
        /// 第一签约人ID
        /// </summary>
        [Display(Name = "第一签约人ID")]
        public String FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Display(Name = "第一签约人")]
        public String FirstSigner { get; set; }

        /// <summary>
        /// 第一签约人扩展
        /// </summary>
        [Display(Name = "第一签约人扩展")]
        public String FirstSignerExt { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        [Display(Name = "安装日期")]
        public DateTime? InstallDate { get; set; }

        /// <summary>
        /// 安装日期字符串格式
        /// </summary>
        [Display(Name = "安装日期字符串格式")]
        public String InstallDateStr { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Display(Name = "第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 第一签约时间字符串格式
        /// </summary>
        [Display(Name = "第一签约时间字符串格式")]
        public String FirstSigningTimeStr { get; set; }

        /// <summary>
        /// 应回款时间
        /// </summary>
        [Display(Name = "应回款时间")]
        public DateTime? ReceivablesTime { get; set; }

        /// <summary>
        /// 应回款时间字符串格式
        /// </summary>
        [Display(Name = "应回款时间字符串格式")]
        public String ReceivablesTimeStr { get; set; }

        /// <summary>
        /// 收款时间
        /// </summary>
        [Display(Name = "收款时间")]
        public DateTime? CollectionDate { get; set; }

        /// <summary>
        /// 收款时间字符串格式
        /// </summary>
        [Display(Name = "收款时间字符串格式")]
        public String CollectionDateStr { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public decimal? EntryAmount { get; set; }

        /// <summary>
        /// 提成金额
        /// </summary>
        [Display(Name = "提成金额")]
        public decimal? CommissionAmount { get; set; }

        /// <summary>
        /// 扣款金额
        /// </summary>
        [Display(Name = "扣款金额")]
        public decimal? DeductionAmount { get; set; }

        /// <summary>
        /// 剩余提成金额
        /// </summary>
        [Display(Name = "剩余提成金额")]
        public decimal? SurplusCommissionAmount { get; set; }

        /// <summary>
        /// 是否已提成
        /// </summary>
        [Display(Name = "是否已提成")]
        public Boolean IsCommission { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        [Display(Name = "审核状态")]
        public String CheckStatus { get; set; }

        /// <summary>
        /// 扣款原因
        /// </summary>
        [Display(Name = "扣款原因")]
        public String DeductionReason { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

        /// <summary>
        /// 市场费
        /// </summary>
        [Display(Name = "市场费")]
        public decimal? MarketFee { get; set; }

        /// <summary>
        /// 部门经费
        /// </summary>
        [Display(Name = "部门经费")]
        public decimal? DepartmentFee { get; set; }

        /// <summary>
        /// 提成点数
        /// </summary>
        [Display(Name = "提成点数")]
        public decimal? CommissionPoint { get; set; }

        /// <summary>
        /// 提成模式
        /// </summary>
        [Display(Name = "提成模式")]
        public String CommissionModel { get; set; }

        /// <summary>
        /// 是否异常（默认false）
        /// </summary>
        [Display(Name = "是否异常")]
        public bool IsAbnormal { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        [Display(Name = "创建者")]
        public String Creator { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        [Display(Name = "更新人")]
        public String Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [Display(Name = "是否删除")]
        public Boolean IsDeleted { get; set; }
    }
}
