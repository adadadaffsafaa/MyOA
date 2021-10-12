using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.Sys
{
    /// <summary>
    /// 
    /// </summary>
    public class admCarDto
    {
        /// <summary>
        /// Id
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// SimID
        /// </summary>
        [Display(Name = "SimID")]
        public string SimID { get; set; }

        /// <summary>
        /// 微信昵称
        /// </summary>
        [Display(Name = "微信昵称")]
        public string WXName { get; set; }

        /// <summary>
        /// OpenID
        /// </summary>
        [Display(Name = "OpenID")]
        public string OpenID { get; set; }

        /// <summary>
        /// 车队
        /// </summary>
        [Display(Name = "车队")]
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        [Display(Name = "审核状态")]
        public string AuditStatus { get; set; }

        /// <summary>
        /// 录入时间
        /// </summary>
        [Display(Name = "录入时间")]
        public DateTime LRTime { get; set; }

        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
    }
}
