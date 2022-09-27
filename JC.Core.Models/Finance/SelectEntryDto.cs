using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.Finance
{
    /// <summary>
    /// 【新装回款】【服务费回款】Dto
    /// </summary>
    public class SelectEntryDto
    {
        //-----------新装回款表Dto--------------
        /// <summary>
        /// 新装挂账表Id
        /// </summary>
        [Display(Name = "新装挂账表Id")]
        public String InstallAccountId { get; set; }

        /// <summary>
        /// 基础资料表Id
        /// </summary>
        [Display(Name = "基础资料表Id")]
        public String BasicInformationId { get; set; }

        /// <summary>
        /// 新装表Id
        /// </summary>
        [Display(Name = "新装表Id")]
        public String InstallId { get; set; }

        /// <summary>
        /// 批量Id
        /// </summary>
        [Display(Name = "批量Id")]
        public String BatchId { get; set; }

        /// <summary>
        /// 单位名称
        /// </summary>
        [Display(Name = "单位名称")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        [Display(Name = "隶属车队")]
        public String MotorCade { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Display(Name = "车类型")]
        public String CarType { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public String SelfMadeNumber { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        public String TerminalID { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Display(Name = "设备名称")]
        public String EquipmentName { get; set; }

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
        /// 第一签约时间
        /// </summary>
        [Display(Name = "第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        [Display(Name = "安装日期")]
        public DateTime? InstallDate { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        [Display(Name = "安装费")]
        public decimal? InstallFee { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public decimal? EntryAmount { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name = "入账时间")]
        public DateTime? EntryDate { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public String EntryType { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Display(Name = "费用类型")]
        public String CostType { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        [Display(Name = "优惠金额")]
        public decimal? PreferentialAmount { get; set; }

        /// <summary>
        /// 是否异常（默认false）
        /// </summary>
        [Display(Name = "是否异常")]
        public bool IsAbnormal { get; set; }

        /// <summary>
        /// 市场费
        /// </summary>
        [Display(Name = "市场费")]
        public decimal? MarketFee { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        [Display(Name = "审核状态")]
        public String CheckStatus { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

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

        //-----------新装回款表Dto--------------
        /// <summary>
        /// 应收金额
        /// </summary>
        [Display(Name = "应收金额")]
        public decimal? ReceivableAmount { get; set; }

        /// <summary>
        /// 优惠月数
        /// </summary>
        [Display(Name = "优惠月数")]
        public Int32 PreferentialMonths { get; set; }


        ///---------提成表Dto------------------
        /// <summary>
        /// 应回款时间
        /// </summary>
        [Display(Name = "应回款时间")]
        public DateTime? ReceivablesTime { get; set; }

        /// <summary>
        /// 收款时间
        /// </summary>
        [Display(Name = "收款时间")]
        public DateTime? CollectionDate { get; set; }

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
        /// 剩余提成金额
        /// </summary>
        [Display(Name = "剩余提成金额")]
        public decimal? SurplusCommissionAmount { get; set; }

        /// <summary>
        /// 所属业务员ID
        /// </summary>
        [Display(Name = "所属业务员ID")]
        public String BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Display(Name = "所属业务员")]
        public String BelongingBusiness { get; set; }


    }
}
