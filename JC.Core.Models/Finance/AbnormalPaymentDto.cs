using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class AbnormalPaymentDto
    {
        /// <summary>
        /// Id
        /// </summary>
        [Display(Name = "Id")]
        public String Id { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Display(Name = "费用类型")]
        public String CostType { get; set; }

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
        /// 客户单位名称
        /// </summary>
        [Display(Name = "客户单位名称")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 车队
        /// </summary>
        [Display(Name = "车队")]
        public String MotorCade { get; set; }

        /// <summary>
        /// 设备名
        /// </summary>
        [Display(Name = "设备名")]
        public String EquipmentName { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        [Display(Name = "安装日期")]
        public DateTime? InstallDate { get; set; }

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
        /// 业务员ID
        /// </summary>
        [Display(Name = "业务员ID")]
        public String BusinessId { get; set; }

        /// <summary>
        /// 业务员
        /// </summary>
        [Display(Name = "业务员")]
        public String Business { get; set; }

        /// <summary>
        /// 第一签约人ID
        /// </summary>
        [Display(Name = "第一签约人ID")]
        public String FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约人（业务员）
        /// </summary>
        [Display(Name = "第一签约人")]
        public String FirstSigner { get; set; }

        /// <summary>
        /// 缴费方式
        /// </summary>
        [Display(Name = "缴费方式")]
        public String PaymentMode { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Display(Name = "异常类型")]
        public String AbnormalType { get; set; }

        /// <summary>
        /// 是否异常
        /// </summary>
        [Display(Name = "是否异常")]
        public bool IsAbnormal { get; set; }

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
        /// 使用状态（在网、退网、暂停）
        /// </summary>
        [Display(Name = "使用状态")]
        public String UseState { get; set; }

        /// <summary>
        /// 退网、暂停时录入时间
        /// </summary>
        [Display(Name = "退网/暂停时间")]
        public DateTime? UseStateDate { get; set; }

        /// <summary>
        /// 应收金额（默认0）
        /// </summary>
        [Display(Name = "应收金额")]
        public decimal? ReceivableAmount { get; set; }

        /// <summary>
        /// 优惠金额（默认0）
        /// </summary>
        [Display(Name = "优惠金额")]
        public decimal? PreferentialAmount { get; set; }

        /// <summary>
        /// 优惠月数（默认0）
        /// </summary>
        [Display(Name = "优惠月数")]
        public Int32 PreferentialMonths { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; }
    }
}