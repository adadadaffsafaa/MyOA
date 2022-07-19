using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class IndustryCustomerEditDto
    {

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public string SelfMadeNumber { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间")]
        public string NextTimePayDate { get; set; }

        /// <summary>
        /// 最后回款时间
        /// </summary>
        [Display(Name = "最后回款时间")]
        public string LastPayDate { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        [Display(Name = "使用状态")]
        public string UseState { get; set; }
    }
}
