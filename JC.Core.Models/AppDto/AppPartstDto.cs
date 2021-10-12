
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.XJData
{
    /// <summary>
    /// F7移动端-配件表使用集合
    /// </summary>
    public class AppPartstDto
    {
        /// <summary>
		/// 配件id
		/// </summary>
		[Display(Name = "配件id")]
        public String id { get; set; }

        /// <summary>
		///配件名称
		/// </summary>
		[Display(Name = "配件名称")]
        public String PartsName { get; set; }

        /// <summary>
        ///配件数量
        /// </summary>
        [Display(Name = "配件数量")]
        public String PartsNum { get; set; }

    }
}
