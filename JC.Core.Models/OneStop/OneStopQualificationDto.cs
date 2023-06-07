using System;
using System.ComponentModel.DataAnnotations;


namespace JC.Core.Models.OneStop
{
    /// <summary>
    /// 一站式从业资格证Dto
    /// </summary>
    public class OneStopQualificationDto
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [Display(Name = "主键Id")]
        public String Id { get; set; }

        /// <summary>
        /// 所属人
        /// </summary>
        [Display(Name = "所属人")]
        public String BelongsPerson { get; set; }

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
        /// 到期时间
        /// </summary>
        [Display(Name = "姓名")]
        public String Name { get; set; }

        /// <summary>
        /// 业务种类
        /// </summary>
        [Display(Name = "业务种类")]
        public String BusinessTypes { get; set; }

        /// <summary>
        /// 购买时间
        /// </summary>
        [Display(Name = "购买时间")]
        public DateTime? PurchaseDate { get; set; }

        /// <summary>
        /// 购买时间字符串
        /// </summary>
        [Display(Name = "购买时间字符串")]
        public String PurchaseDateStr { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public String EntryType { get; set; }

        /// <summary>
        /// 入账方式名称
        /// </summary>
        [Display(Name = "入账方式名称")]
        public String EntryTypeName { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Display(Name = "金额")]
        public decimal Amount { get; set; }

        /// <summary>
        /// 是否需要提醒
        /// </summary>
        [Display(Name = "是否需要提醒")]
        public bool IsNeedRemind { get; set; }

        /// <summary>
        /// 是否需要提醒字符串
        /// </summary>
        [Display(Name = "是否需要提醒字符串")]
        public String IsNeedRemindStr { get; set; }

        /// <summary>
        /// 提醒的期限(日)
        /// </summary>
        [Display(Name = "提醒的期限(日)")]
        public int RemindDeadline { get; set; }

        /// <summary>
        /// 入账状态
        /// </summary>
        [Display(Name = "入账状态")]
        public String RecordedState { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        [Display(Name = "下单人")]
        public String OaOperator { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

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
    }
}
