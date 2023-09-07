using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Customer
{
    public class RecordEntryFoundationDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name = "入账时间")]
        public DateTime? EntryDate { get; set; }

        /// <summary>
        /// 客户全称
        /// </summary>
        [Display(Name = "客户全称")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public decimal? EntryAmount { get; set; }

        /// <summary>
        /// 个人货车入账金额
        /// </summary>
        [Display(Name = "个人货车入账金额")]
        public decimal? PersonalEntryAmount { get; set; }

        /// <summary>
        /// 一站式入账金额
        /// </summary>
        [Display(Name = "一站式入账金额")]
        public decimal? OneStopEntryAmount { get; set; }

        /// <summary>
        /// 保险入账金额
        /// </summary>
        [Display(Name = "保险入账金额")]
        public decimal? InSuranceEntryAmount { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public String CustomerType { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 回款类型
        /// </summary>
        [Display(Name = "回款类型")]
        public String CostType { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员")]
        public String EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员Id
        /// </summary>
        [Display(Name = "入账业务员Id")]
        public String EntryBusinessId { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        public String TerminalID { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public String EntryType { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public String SelfMadeNumber { get; set; }

        /// <summary>
        /// 应回款时间
        /// </summary>
        [Display(Name = "应回款时间")]
        public DateTime? ReceivablesTime { get; set; }

        /// <summary>
        /// 下次回款时间
        /// </summary>
        [Display(Name = "下次回款时间")]
        public DateTime? NextTimePayDate { get; set; }

        /// <summary>
        /// 所属业务员id
        /// </summary>
        [Display(Name = "所属业务员id")]
        public String BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员Name
        /// </summary>
        [Display(Name = "所属业务员Name")]
        public String BelongingBusinessName { get; set; }

    }
}
