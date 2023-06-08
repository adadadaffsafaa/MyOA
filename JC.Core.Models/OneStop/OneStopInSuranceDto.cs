using System;
using System.ComponentModel.DataAnnotations;


namespace JC.Core.Models.OneStop
{
    /// <summary>
    /// 一站式保险Dto
    /// </summary>
    public class OneStopInSuranceDto
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [Display(Name = "主键Id")]
        public String Id { get; set; }

        /// <summary>
        /// 主键Id数组
        /// </summary>
        [Display(Name = "主键Id数组")]
        public String[] Ids { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Display(Name ="车类型")]
        public String CarType { get; set; }

        /// <summary>
        ///  客户名称
        /// </summary>
        [Display(Name ="客户名称")]
        public String CustomerUnit { get; set; }

        /// <summary>
        ///  车牌号
        /// </summary>
        [Display(Name ="车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        ///  车载号
        /// </summary>
        [Display(Name ="车载号")]
        public String TerminalID { get; set; }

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
        /// 保险到期时间
        /// </summary>
        [Display(Name ="保险到期时间")]
        public DateTime InSuranceExpireDate { get; set; }

        /// <summary>
        /// 保险到期时间字符串
        /// </summary>
        [Display(Name = "保险到期时间字符串")]
        public String InSuranceExpireDateStr { get; set; }

        /// <summary>
        /// 保险种类
        /// </summary>
        [Display(Name ="保险种类")]
        public String InSuranceTypes { get; set; }

        /// <summary>
        /// 保险费用
        /// </summary>
        [Display(Name ="保险费用")]
        public decimal InSuranceFees { get; set; }

        /// <summary>
        /// 提成1状态
        /// </summary>
        [Display(Name = "提成1状态")]
        public String CommissionOneState { get; set; }

        /// <summary>
        /// 提成1(金额)
        /// </summary>
        [Display(Name ="提成1(金额)")]
        public decimal CommissionOne { get; set; }

        /// <summary>
        /// 提成1比例(百分比)
        /// </summary>
        [Display(Name = "提成1比例(百分比)")]
        public decimal CommissionOneRatio { get; set; }


        /// <summary>
        /// 提成2状态
        /// </summary>
        [Display(Name = "提成2状态")]
        public String CommissionTwoState { get; set; }

        /// <summary>
        /// 提成2(金额)
        /// </summary>
        [Display(Name = "提成2(金额)")]
        public decimal CommissionTwo { get; set; }

        /// <summary>
        /// 提成2比例(百分比)
        /// </summary>
        [Display(Name = "提成2比例(百分比)")]
        public decimal CommissionTwoRatio { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Display(Name ="联系人")]
        public String ContactPerson { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [Display(Name ="联系人电话")]
        public String ContactNumber { get; set; }

        /// <summary>
        /// 保险公司名称
        /// </summary>
        [Display(Name ="保险公司名称")]
        public String InSuranceCompanyName { get; set; }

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
        [Display(Name ="备注")]
        public String Remarks { get; set; }

        /// <summary>
        /// 车辆信息数组字符串
        /// </summary>
        [Display(Name = "车辆信息数组字符串")]
        public String CarMessageArrayStr { get; set; }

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
