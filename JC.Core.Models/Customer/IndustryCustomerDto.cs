using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
     public class IndustryCustomerDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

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
        /// 第一签约人Id
        /// </summary>
        [Display(Name = "第一签约人Id")]
        public string FirstSignerId { get; set; }

        /// <summary>
        /// 状态（已到期，近三个月到期，未到期）
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Display(Name = "第一签约人")]
        public string FirstSigner { get; set; }

        /// <summary>
        /// 第一签约人拓展
        /// </summary>
        [Display(Name = "第一签约人拓展")]
        public string FirstSignerExt { get; set; }

        /// <summary>
        /// 所属业务员Id
        /// </summary>
        [Display(Name = "所属业务员Id")]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Display(Name = "所属业务员")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 所属业务员拓展
        /// </summary>
        [Display(Name = "所属业务员拓展")]
        public string BelongingBusinessExt { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Display(Name = "第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 第一签约时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "第一签约时间字符串")]
        public String FirstSigningTimeStr { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        public int CarCount { get; set; }

        /// <summary>
        /// 最早到期时间
        /// </summary>
        [Display(Name = "第一签约时间")]
        public DateTime? FirstExpireTime { get; set; }
    }
}
