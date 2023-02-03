using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.AppDto
{
    public class AppUserDto
    {
        /// <summary>
		/// 用户id
		/// </summary>
		[Display(Name = "用户id"), Required]
        public string UserId { get; set; }

        /// <summary>
        /// 小组业务员Id集
        /// </summary>
        [Display(Name = "小组业务员Id集"), Required]
        public List<string> BelongingBusinessIdList { get; set; }
    }
}
