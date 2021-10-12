
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.XJData
{
    /// <summary>
    /// F7移动端-历史维护任务列表Dto
    /// </summary>
    public class AppHistoryMaintainDataDto
    {
        /// <summary>
		/// 键
		/// </summary>
		[Display(Name = "id")]
        public String id { get; set; }

        /// <summary>
		///车牌
		/// </summary>
		[Display(Name = "车牌")]
        public String CarNum { get; set; }

        /// <summary>
		///维护日期
		/// </summary>
		[Display(Name = "维护日期")]
        public String MaintainDateString { get; set; }

    }
}
