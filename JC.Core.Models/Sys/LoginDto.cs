using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    /// <summary>
    /// 登录DTO
    /// </summary>
    public class LoginDto
    {
        /// <summary>
        /// 登录名
        /// </summary>
        [Display(Name = "登录账号"), Required(ErrorMessage = "登陆账号不能为空"), MinLength(4, ErrorMessage = "登录账号必须大于4位"), MaxLength(20, ErrorMessage = "登录账号必须小于20位")]
        [RegularExpression("^[^_][a-zA-Z0-9_]*$", ErrorMessage = "登录账号必须是字母、数字或者下划线的组合")]
        public string LoginName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        [Display(Name = "登录密码")]
        [Required(ErrorMessage = "登陆密码不能为空"), MinLength(6, ErrorMessage = "登录密码必须大于6位"), MaxLength(12, ErrorMessage = "登录密码必须小于12位")]
        public string Password { get; set; }

        /// <summary>
        /// 记住我
        /// </summary>
        public bool RememberMe { get; set; }

        /// <summary>
        /// 登陆成功后跳转的地址
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        /// 登录IP
        /// </summary>
        public string LoginIP { get; set; }

        public string Code { get; set; }

        public string OpenId { get; set; }

        public string Keys { get; set; }
    }
}
