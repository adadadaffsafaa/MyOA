using System;
using System.ComponentModel.DataAnnotations;


namespace JC.Core.Models.OneStop
{
    /// <summary>
    /// 一站式过户Dto
    /// </summary>
    public class OneStopTransferDto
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
        ///  变更后车牌号
        /// </summary>
       [Display(Name ="变更后车牌号")]
        public String CarNum { get; set; }


        /// <summary>
        ///  旧车牌号
        /// </summary>
        [Display(Name = "旧车牌号")]
        public String OldCarNum { get; set; }

        /// <summary>
        ///  车载号
        /// </summary>
        [Display(Name ="车载号")]
        public String TerminalID { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
       [Display(Name ="车辆类型")]
        public String OneStopCarType { get; set; }

        /// <summary>
        /// 过户类型
        /// </summary>
        [Display(Name = "过户类型")]
        public String TransferTypes { get; set; }

        /// <summary>
        /// 迁出地区
        /// </summary>
        [Display(Name = "迁出地区")]
        public String MoveOutArea { get; set; }

        /// <summary>
        /// 迁入地区
        /// </summary>
        [Display(Name = "迁入地区")]
        public String IngoingArea { get; set; }

        /// <summary>
        /// 购买时间
        /// </summary>
        [Display(Name ="购买时间")]
        public DateTime PurchaseDate { get; set; }

        /// <summary>
        /// 购买时间字符串
        /// </summary>
        [Display(Name = "购买时间字符串")]
        public String PurchaseDateStr { get; set; }

        /// <summary>
        /// 年审时间
        /// </summary>
        [Display(Name ="年审时间")]
        public DateTime AnnualAuditDate { get; set; }

        /// <summary>
        /// 年审时间字符串
        /// </summary>
        [Display(Name = "年审时间字符串")]
        public String AnnualAuditDateStr { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Display(Name ="联系人")]
        public String ContactPerson { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
       [Display(Name ="联系电话")]
        public String ContactNumber { get; set; }

        /// <summary>
        /// 过户费
        /// </summary>
        [Display(Name ="过户费")]
        public decimal TransferFees { get; set; }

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
        /// 是否需要提醒
        /// </summary>
        [Display(Name ="是否需要提醒")]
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
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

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
