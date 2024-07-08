using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.OneStop
{
    /// <summary>
    /// 一站式Dto
    /// </summary>
    public class OneStopDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        /// 入账人
        /// </summary>
        [Display(Name = "入账人")]
        public String EntryPerson { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public String EntryType { get; set; }

        /// <summary>
        /// 所属人
        /// </summary>
        [Display(Name = "所属人")]
        public String BelongsPerson { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public String CustomerUnit { get; set; }

        /// <summary>
        /// 所属人扩展
        /// </summary>
        [Display(Name = "所属人扩展")]
        public String BelongsPersonExt { get; set; }
        
        /// <summary>
        /// 所属人Id
        /// </summary>
        [Display(Name = "所属人Id")]
        public String BelongsPersonId { get; set; }

        /// <summary>
        /// 购买时间
        /// </summary>
        [Display(Name = "购买时间")]
        public DateTime PurchaseDate { get; set; }

        /// <summary>
        /// 到期时间
        /// </summary>
        [Display(Name = "到期时间")]
        public DateTime? ExpireDate { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        [Display(Name = "服务类型")]
        public String ServiceTypes { get; set; }

        /// <summary>
        /// 入账状态
        /// </summary>
        [Display(Name = "入账状态")]
        public String RecordedState { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

        /// <summary>
        /// 财务支出备注
        /// </summary>
        [Display(Name = "财务支出备注")]
        public String FinanceSpendingRemarks { get; set; }

        /// <summary>
        /// 入账审核状态备注
        /// </summary>
        [Display(Name = "入账审核状态备注")]
        public String EntryAuditStateRemarks { get; set; }

        /// <summary>
        /// 是否需要提醒
        /// </summary>
        [Display(Name = "是否需要提醒")]
        public bool IsNeedRemind { get; set; }

        /// <summary>
        /// 提醒的期限
        /// </summary>
        [Display(Name = "提醒的期限")]
        public int RemindDeadline { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public decimal EntryMoney { get; set; }

        /// <summary>
        /// 支出金额
        /// </summary>
        [Display(Name = "支出金额")]
        public decimal SpendingMoney { get; set; }

        /// <summary>
        /// 利润
        /// </summary>
        [Display(Name = "利润")]
        public decimal Profit { get; set; }

        /// <summary>
        /// 入账车辆数
        /// </summary>
        [Display(Name = "入账车辆数")]
        public decimal EntryCarSum { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Display(Name = "金额")]
        public decimal Money { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        [Display(Name = "总金额")]
        public decimal TotalMoney { get; set; }

        /// <summary>
        /// 总支出金额
        /// </summary>
        [Display(Name = "总支出金额")]
        public decimal TotalSpendingMoney { get; set; }

        /// <summary>
        /// 总利润
        /// </summary>
        [Display(Name = "总利润")]
        public decimal TotalProfit { get; set; }

        /// <summary>
        /// 异常车辆数（退回）
        /// </summary>
        [Display(Name = "异常车辆数（退回）")]
        public int AbnormalEntryCount { get; set; }

        /// <summary>
        /// 实际收款人
        /// </summary>
        [Display(Name = "实际收款人")]
        public String RealityCollectionPeople { get; set; }

        /// <summary>
        /// 实际收款人扩展
        /// </summary>
        [Display(Name = "实际收款人扩展")]
        public String RealityCollectionPeopleExt { get; set; }

        /// <summary>
        /// 实际收款人Id
        /// </summary>
        [Display(Name = "实际收款人Id")]
        public String RealityCollectionPeopleId { get; set; }

        /// <summary>
        /// 批量入账id
        /// </summary>
        [Display(Name = "批量入账id")]
        public String BatchRecordedId { get; set; }
    }
}
