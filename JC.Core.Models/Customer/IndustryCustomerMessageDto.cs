using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Customer
{
    public class IndustryCustomerMessageDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public string Id { get; set; }

        /// <summary>
        /// 入账id
        /// </summary>
        [Display(Name = "入账id")]
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 新装表id
        /// </summary>
        [Display(Name = "新装表id")]
        public string InstallAccountId { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 是否开票字符串
        /// </summary>
        [Display(Name = "是否开票字符串")]
        public string IsNotInvoiceStr { get; set; }

        /// <summary>
        /// 车辆总数
        /// </summary>
        [Display(Name = "车辆总数")]
        public int CarCount { get; set; }

        /// <summary>
        /// 车牌号字符串
        /// </summary>
        [Display(Name = "车牌号字符串")]
        public string CarNumString { get; set; }

        /// <summary>
        /// 车队名
        /// </summary>
        [Display(Name = "车队名")]
        public string MotorCade { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 服务起始时间
        /// </summary>
        [Display(Name = "服务起始时间")]
        public DateTime? ServiceBeginTime { get; set; }

        /// <summary>
        /// 服务截至时间
        /// </summary>
        [Display(Name = "服务截至时间")]
        public DateTime? ServiceEndTime { get; set; }

        /// <summary>
        /// 月份
        /// </summary>
        [Display(Name = "月份")]
        public string Month { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Display(Name = "服务费/年")]
        public decimal? ServiceFee { get; set; }

        /// <summary>
        /// 设备费/套(安装费)
        /// </summary>
        [Display(Name = "设备费/套")]
        public decimal? InstallFee { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Display(Name = "金额")]
        public decimal Money { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Display(Name = "服务类型")]
        public string FeeType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 状态  
        /// </summary>
        [Display(Name = "状态")]
        public string State { get; set; }

        /// <summary>
        /// 所属集团 
        /// </summary>
        [Display(Name = "所属集团 ")]
        public string MemberShipGroup { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        [Display(Name = "车辆类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Display(Name = "第一签约人")]
        public string FirstSigner { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Display(Name = "第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 所属人
        /// </summary>
        [Display(Name = "所属人")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 所属业务员id
        /// </summary>
        [Display(Name = "所属业务员id")]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public string SelfMadeNumber { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        [Display(Name = "使用状态")]
        public string UseState { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        [Display(Name = "应收金额")]
        public decimal ReceivablesMoney { get; set; }

        /// <summary>
        /// 业务联系人
        /// </summary>
        [Display(Name = "业务联系人")]
        public string BusinessContacts { get; set; }

        /// <summary>
        /// 入账审核状态
        /// </summary>
        [Display(Name = "入账审核状态")]
        public string EntryAuditState { get; set; }

        /// <summary>
        /// 审核状态备注
        /// </summary>
        [Display(Name = "入账审核状态备注")]
        public string EntryAuditStateRemarks { get; set; }

        /// <summary>
        /// 明细审核状态
        /// </summary>
        [Display(Name = "明细审核状态")]
        public string DetailAuditState { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name ="入账业务员")]
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员id
        /// </summary>
        [Display(Name = "入账业务员id")]
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 第一签约人id
        /// </summary>
        [Display(Name = "第一签约人id")]
        public string FirstSignerId { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name ="入账金额")]
        public decimal? EntryMoney { get; set; }

        /// <summary>
        /// 入账总金额
        /// </summary>
        [Display(Name = "入账总金额")]
        public decimal? EntryMoneySum { get; set; }

        /// <summary>
        /// 入账总金额
        /// </summary>
        [Display(Name = "入账总金额")]
        public decimal? EntryMoneyTotal { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        [Display(Name = "总金额")]
        public decimal? TotalMoney { get; set; }

        /// <summary>
        /// 总车数
        /// </summary>
        [Display(Name = "总车数")]
        public int TotalCar { get; set; }

        /// <summary>
        /// 入账异常车辆数（退回）
        /// </summary>
        [Display(Name = "入账异常车辆数（退回）")]
        public int AbnormalEntryCount { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name ="入账时间")]
        public DateTime? EntryTime { get; set; }

        /// <summary>
        /// 入账时间字符串
        /// </summary>
        [Display(Name = "入账时间字符串")]
        public string EntryTimeStr { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name ="入账方式")]
        public string EntryType { get; set; }

        /// <summary>
        /// 基础资料ID
        /// </summary>
        [Display(Name = "基础资料ID")]
        public string BasicinformationId { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [Display(Name = "修改时间")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        [Display(Name = "修改人")]
        public string Updater { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [Display(Name = "是否删除")]
        public bool IsDeleted { get; set; }

        /// <summary>
        /// 优惠金额（默认0）
        /// </summary>
        [Display(Name = "优惠金额")]
        public decimal? PreferentialAmount { get; set; } = 0;

        /// <summary>
        /// 优惠月数（默认0）
        /// </summary>
        [Display(Name = "优惠月数")]
        public int PreferentialMonths { get; set; } = 0;

        /// <summary>
        /// 入账备注
        /// </summary>
        [Display(Name = "入账备注")]
        public String EntryRemarks { get; set; }

        /// <summary>
        /// 数据来源字符串
        /// </summary>
        [Display(Name = "数据来源字符串")]
        public String DataSourceStr { get; set; }

        /// <summary>
        /// 实际收款人
        /// </summary>
        [Display(Name = "实际收款人")]
        public String RealityCollectionPeople { get; set; }

        /// <summary>
        /// 实际收款人Id
        /// </summary>
        [Display(Name = "实际收款人Id")]
        public String RealityCollectionPeopleId { get; set; }
    }
}
