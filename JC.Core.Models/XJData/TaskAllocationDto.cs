using JC.Core.Data.Entity.XJData;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.XJData
{
    /// <summary>
    /// F7移动端-任务分配专用Dto
    /// </summary>
    public class TaskAllocationDto
    {
        /// <summary>
		/// id
		/// </summary>
		[Display(Name = "id")]
        public String id { get; set; }

        /// <summary>
		/// 区域
		/// </summary>
		[Display(Name = "区域")]
        public String key { get; set; }

        /// <summary>
		/// 数量
		/// </summary>
		[Display(Name = "数量")]
        public String count { get; set; }

        /// <summary>
        /// 维护日期
        /// </summary>
        [Display(Name = "维护日期")]
        public String MaintainDataString { get; set; }

        public List<MaintainDataEntity> List { get; set; }
    }
}
