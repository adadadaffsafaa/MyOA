using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class PrivateTruckDto
    {
        /// <summary>
        /// 跟进状态
        /// </summary>
        [Display(Name = "跟进状态")]
        public string FollowState { get; set; }

        /// <summary>
        /// 最后跟进时间
        /// </summary>
        [Display(Name = "最后跟进时间")]
        public string EndFollowTime { get; set; }

        /// <summary>
        /// 客户全称
        /// </summary>
        [Display(Name = "客户全称")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 车主联系方式
        /// </summary>
        [Display(Name = "车主联系方式")]
        public string ContactMode { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间")]
        public string nextTimePayDate { get; set; }

        /// <summary>
        /// 第一签约人Id
        /// </summary>
        [Display(Name = "第一签约人Id")]
        public string FirstSignatoryId { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Display(Name = "第一签约人")]
        public string FirstSignatory { get; set; }

        /// <summary>
        /// 第一签约人拓展
        /// </summary>
        [Display(Name = "第一签约人拓展")]
        public string FirstSignatoryExt { get; set; }

    }
}
