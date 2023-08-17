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
        /// 保险费用
        /// </summary>
        [Display(Name = "保险费用")]
        public decimal InSuranceFees { get; set; }

        /// <summary>
        /// 提成1状态
        /// </summary>
        [Display(Name = "提成1状态")]
        public String CommissionOneState { get; set; }

        /// <summary>
        /// 提成1(金额)
        /// </summary>
        [Display(Name = "提成1(金额)")]
        public decimal CommissionOneMoney { get; set; }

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
        public decimal CommissionTwoMoney { get; set; }

        /// <summary>
        /// 提成2比例(百分比)
        /// </summary>
        [Display(Name = "提成2比例(百分比)")]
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

    }
}
