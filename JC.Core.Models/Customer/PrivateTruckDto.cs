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
    }
}
