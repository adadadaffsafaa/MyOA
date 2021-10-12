
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.XJData
{
    /// <summary>
    /// F7移动端-下拉框键值对Dto
    /// </summary>
    public class AppSelectDto
    {
        /// <summary>
		/// 键
		/// </summary>
		[Display(Name = "id")]
        public String id { get; set; }

        /// <summary>
		///值
		/// </summary>
		[Display(Name = "值")]
        public String Value { get; set; }

    }
}
