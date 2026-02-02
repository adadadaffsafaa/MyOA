using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using System;

namespace JC.Core.Models
{
    /// <summary>
    /// 用户DTO
    /// </summary>
    public class UserAddDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 登录账号
        /// </summary>
        [Display(Name = "登录账号"), Required(ErrorMessage = "登录账号不能为空"), MinLength(4, ErrorMessage = "登录账号最少位4位"), MaxLength(20, ErrorMessage = "登录账号最多位20位")]
        [RegularExpression("^[^_][a-zA-Z0-9_]*$",ErrorMessage = "登录账号必须是字母、数字或者下划线的组合")]
        [Remote("VerifyLoginName", "User",ErrorMessage = "登录帐号已经存在")]
        public string LoginName { get; set; }

        /// <summary>
        /// 真实姓名
        /// </summary>
        [Display(Name = "真实姓名"), Required(ErrorMessage = "真实姓名不能为空"), MinLength(2, ErrorMessage = "真实姓名最少位2位"), MaxLength(20, ErrorMessage = "真实姓名最多位20位")]
        public string RealName { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        [Display(Name = "邮箱")]
        //[RegularExpression(@"^[\w-]+(\.[\w-]+)*@[\w-]+(\.[\w-]+)+$",ErrorMessage = "请输入正确的邮箱地址")]
        public string Email { get; set; }

        ///<summary>
        /// 密码
        ///</summary>
        [Display(Name = "登录密码")]
        [Required(ErrorMessage = "登录密码不能为空"), MinLength(6, ErrorMessage = "登录密码最少位6位"), MaxLength(12, ErrorMessage = "登录密码最多位12位")]
        public string Password { get; set; }

        ///<summary>
        /// 确认密码
        ///</summary>
        [Display(Name = "确认密码")]
        [Required(ErrorMessage = "确认密码不能为空"), MinLength(6, ErrorMessage = "确认密码最少位6位"), MaxLength(12, ErrorMessage = "确认密码最多位12位"), Compare("Password", ErrorMessage = "确认密码和登录密码不一致")]
        public string ConfirmPwd { get; set; }

        [Display(Name = "所属部门")]
        [Required(ErrorMessage ="请选择属部门")]
        public string DepartmentId { get; set; }

        /// <summary>
        /// 岗位
        /// </summary>
        [Display(Name = "岗位")]
        public string PostName { get; set; }

        /// <summary>
        /// 巡检所属区域
        /// </summary>
        [Display(Name = "巡检所属区域")]
        public string XJArea { get; set; }

        /// <summary>
        /// 技服所属区域
        /// </summary>
        [Display(Name = "技服所属区域")]
        public string JFArea { get; set; }

        /// <summary>
        /// 通知所属区域（用于安装等业务通知，一个用户可管理多个区域，建议逗号分隔存储）
        /// </summary>
        [Display(Name = "通知所属区域")]
        public string NotificationArea { get; set; }

        /// <summary>
        /// 安装维护区域（用于安装维护单异常池等业务，一个用户可管理多个区域，建议逗号分隔存储）
        /// </summary>
        [Display(Name = "安装维护区域")]
        public string InstallMaintainArea { get; set; }

        /// <summary>
        /// 是否可以授权（否认：否）
        /// </summary>
        [Display(Name = "是否可以授权")]
        public bool IsAuthorizer { get; set; }

        /// <summary>
        /// 数据权限（个人权限/组权限/管理权限）
        /// </summary>
        [Display(Name = "数据权限")]
        public string DataPermission { get; set; }

        /// <summary>
        /// 所属大客户经理
        /// </summary>
        [Display(Name = "所属大客户经理")]
        public string BelongsKeyCustomersManger { get; set; }

        /// <summary>
        /// 所属大客户经理Id
        /// </summary>
        [Display(Name = "所属大客户经理Id")]
        public string BelongsKeyCustomersMangerId { get; set; }

        /// <summary>
        /// 钉钉用户id
        /// </summary>
        [Display(Name = "钉钉用户id")]
        public string DUserId { get; set; }

        /// <summary>
        /// 是否参与统计（否认：否）
        /// </summary>
        [Display(Name = "是否参与统计")]
        public bool IsParticipateStats { get; set; }
    }
}
