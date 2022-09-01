using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class IndustryCustomerCarPayDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 创建者
        /// </summary>
        [Display(Name = "创建者")]
        public String Creator { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        [Display(Name = "客户单位")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        [Display(Name = "所属集团")]
        public string MemberShipGroup { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        [Display(Name = "车辆数")]
        public int CarCount { get; set; }

        /// <summary>
        /// 费用类别
        /// </summary>
        [Display(Name = "费用类型")]
        public string FeeType { get; set; }

        /// <summary>
        /// 业务联系人
        /// </summary>
        [Display(Name = "业务联系人")]
        public string BusinessContacts { get; set; }

        /// <summary>
        /// 批量所选车辆ID
        /// </summary>
        [Display(Name = "批量所选车辆Id")]
        public string Ids { get; set; }

        /// <summary>
        /// 所选车辆信息
        /// </summary>
        [Display(Name = "所选车辆信息")]
        public string SelectCar { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        /// [Display(Name = "金额")]
        public decimal? Money { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        [Display(Name = "应收金额")]
        public decimal? AmountReceivable { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public decimal? EntryMoney { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public string EntryType { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name = "入账时间")]
        public DateTime? EntryTime { get; set; }

        /// <summary>
        /// 入账时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "入账时间字符串")]
        public String EntryTimeStr { get; set; }

        /// <summary>
        /// 存储车辆编辑信息
        /// </summary>
        [Display(Name = "存储车辆编辑信息")]
        public string Store { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        [Display(Name = "总金额")]
        public decimal? AllMoney { get; set; }

        /// <summary>
        /// 总金额中文大写
        /// </summary>
        [Display(Name = "总金额中文大写")]
        public string AllMoneyChinese { get; set; }

        /// <summary>
        /// 当前年份
        /// </summary>
        [Display(Name = "当前年份")]
        public string NowTimeYear { get; set; }

        /// <summary>
        /// 当前时间(yyyy-MM-dd)
        /// </summary>
        [Display(Name = "当前时间(yyyy-MM-dd)")]
        public string NowTime { get; set; }

        /// <summary>
        /// 入账表ID
        /// </summary>
        [Display(Name = "入账表Id")]
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 入账业务员Id
        /// </summary>
        [Display(Name = "入账业务员Id")]
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员")]
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员拓展
        /// </summary>
        [Display(Name = "入账业务员拓展")]
        public string EntryBusinessExt { get; set; }
    }
}