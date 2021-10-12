using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HanSa.Core.Models.Sys
{
    public class UserPwdDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public string Id { get; set; }
        ///<summary>
        /// 原密码
        ///</summary>
        [Display(Name = "原密码")]
        [Required, MinLength(6), MaxLength(12)]
        [Remote("VerifyPwd", "User", ErrorMessage = "原密码不正确")]
        public string OldPassword { get; set; }
        ///<summary>
        /// 密码
        ///</summary>
        [Display(Name = "新密码")]
        [Required,MinLength(6), MaxLength(12)]
        public string Password { get; set; }

        ///<summary>
        /// 确认密码
        ///</summary>
        [Display(Name = "确认新密码")]
        [Required,MinLength(6), MaxLength(12), Compare("Password")]
        public string ConfirmPwd { get; set; }
    }
}
