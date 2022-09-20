using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Customer
{
    public class IndustryCustomerMessageIndexDto
    {
        //-----------行业客户信息首页Dto--------------

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        [Display(Name = "客户单位")]
        public String CustomerUnit { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        [Display(Name = "车辆数")]
        public decimal? CarCount { get; set; }

        /// <summary>
        /// 最早到期时间
        /// </summary>
        [Display(Name = "最早到期时间")]
        public DateTime? FirstExpireTime { get; set; }

        /// <summary>
        /// 状态（已到期，近三个月到期，未到期）
        /// </summary>
        public String State { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        [Display(Name = "所属集团")]
        public String MemberShipGroup { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public String CustomerType { get; set; }

        /// <summary>
        /// 第一签约人Id
        /// </summary>
        [Display(Name = "第一签约人Id")]
        public String FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Display(Name = "第一签约人")]
        public String FirstSigner { get; set; }

        /// <summary>
        /// 第一签约人拓展
        /// </summary>
        [Display(Name = "第一签约人拓展")]
        public String FirstSignerExt { get; set; }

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
        /// 所属业务员Id
        /// </summary>
        [Display(Name = "所属业务员Id")]
        public String BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Display(Name = "所属业务员")]
        public String BelongingBusiness { get; set; }

        /// <summary>
        /// 所属业务员拓展
        /// </summary>
        [Display(Name = "所属业务员拓展")]
        public String BelongingBusinessExt { get; set; }

    }
}
