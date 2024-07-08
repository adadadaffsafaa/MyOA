using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.OneStop
{
    /// <summary>
    /// 一站式保险购买种类
    /// </summary>
    public class OneStopinSurancePurchaseTypesDto
    {
        /// <summary>
        ///  主键id
        /// </summary>
        [Display(Name = "主键id")]
        public String Id { get; set; }

        /// <summary>
        ///  一站式保险表id
        /// </summary>
        [Display(Name = "一站式保险表id")]
        public String OneStopinSuranceId { get; set; }

        /// <summary>
        ///  车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        ///  车载号
        /// </summary>
        [Display(Name = "车载号")]
        public String TerminalID { get; set; }


        /// <summary>
        /// 保险种类
        /// </summary>
        [Display(Name = "保险种类")]
        public String InSuranceTypes { get; set; }

        /// <summary>
        /// 保单金额
        /// </summary>
        [Display(Name = "保单金额")]
        public decimal InSuranceFees { get; set; }

        /// <summary>
        /// 返点状态
        /// </summary>
        [Display(Name = "返点状态")]
        public String CommissionOneState { get; set; }

        /// <summary>
        /// 返点(金额)
        /// </summary>
        [Display(Name = "返点(金额)")]
        public decimal CommissionOneMoney { get; set; }

        /// <summary>
        /// 返点比例(百分比)
        /// </summary>
        [Display(Name = "返点比例(百分比)")]
        public decimal CommissionOneRatio { get; set; }


        /// <summary>
        /// 支出状态
        /// </summary>
        [Display(Name = "支出状态")]
        public String CommissionTwoState { get; set; }

        /// <summary>
        /// 支出(金额)
        /// </summary>
        [Display(Name = "支出(金额)")]
        public decimal CommissionTwoMoney { get; set; }

        /// <summary>
        /// 支出比例(百分比)
        /// </summary>
        [Display(Name = "支出比例(百分比)")]
        public decimal CommissionTwoRatio { get; set; }

        /// <summary>
        /// 购买保险数量
        /// </summary>
        [Display(Name = "购买保险数量")]
        public decimal PurchaseSuranceNum { get; set; }

        /// <summary>
        /// 入账总金额
        /// </summary>
        [Display(Name = "入账总金额")]
        public decimal EntryMoney { get; set; }

        /// <summary>
        /// 总保费
        /// </summary>
        [Display(Name = "总保费")]
        public decimal InSuranceTotalFees { get; set; }

        /// <summary>
        /// 利润
        /// </summary>
        [Display(Name = "利润")]
        public decimal Profit { get; set; }

    }
}
