using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Enum
{
    /// <summary>
    /// 公共返回类
    /// </summary>
    [Display(Name = "公共返回类")]
    public class StatusDto
    {
        /// <summary>
		/// 状态
		/// </summary>
		[Display(Name = "状态")]
        public bool Success { get; set; }

        /// <summary>
        /// 状态码
        /// </summary>
        [Display(Name = "状态码")]
        public int Status { get; set; } = 200;

        /// <summary>
		/// 提示词
		/// </summary>
		[Display(Name = "提示词")]
        public string Message { get; set; }

        /// <summary>
		/// 返回值
		/// </summary>
		[Display(Name = "返回值")]
        public string Data { get; set; }

        /// <summary>
		/// 返回数据
		/// </summary>
		[Display(Name = "返回数据")]
        public Object DataList { get; set; }

        /// <summary>
		/// 地址
		/// </summary>
		[Display(Name = "地址")]
        public String Url { get; set; }
    }
}
