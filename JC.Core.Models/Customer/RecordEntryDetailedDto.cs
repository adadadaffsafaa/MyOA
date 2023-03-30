using JC.Core.Models.Filters;
using System;
using System.ComponentModel.DataAnnotations;


namespace JC.Core.Models.Customer
{
    public class RecordEntryDetailedDto
    {
        //-----------入账记录查询表Dto(车辆明细)--------------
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
        /// 应回款时间
        /// </summary>
        [Display(Name = "应回款时间")]
        public DateTime? ReceivablesTime { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name = "入账时间")]
        public DateTime? EntryDate { get; set; }

        /// <summary>
        /// 入账时间字符串
        /// </summary>
        [Display(Name = "入账时间字符串")]
        public string EntryDateStr { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        /// <summary>
        /// 下次缴费时间字符串
        /// </summary>
        [Display(Name = "下次缴费时间字符串")]
        public string NextTimePayDateStr { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员")]
        public String EntryBusiness { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public String EntryType { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public decimal? EntryAmount { get; set; }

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
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

    }
}
