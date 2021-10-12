using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    /// <summary>
    /// 技术心得UpdateDTO
    /// </summary>
    public class ShareMessUpdateDto
    {
        /// <summary>
        /// ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        [Display(Name = "故障描述")]
        [Required(ErrorMessage = "故障描述不能为空！")]
        public string TroubleMess { get; set; }

        /// <summary>
        /// 分享内容
        /// </summary>
        [Display(Name = "分享内容")]
        [Required(ErrorMessage = "分享内容不能为空！")]
        public string ShareMess { get; set; }

        /// <summary>
        /// 分享人
        /// </summary>
        [Display(Name = "分享人")]
        [Required(ErrorMessage = "分享人不能为空！")]
        public string ShareMan { get; set; }

        /// <summary>
        /// 分享时间
        /// </summary>
        [Display(Name = "分享时间")]
        [Required(ErrorMessage = "分享时间不能为空！")]
        public string ShareDate { get; set; }

    }
}
