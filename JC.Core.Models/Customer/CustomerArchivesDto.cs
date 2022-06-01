using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class CustomerArchivesDto
    {
        /// <summary>
        /// 客户单位
        /// </summary>
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        public string MemberShipGroup { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public Boolean IsDeleted { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; }

    }
}
