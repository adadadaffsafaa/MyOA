using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Sys
{
    /// <summary>
    /// 用户变更记录表dto
    /// </summary>
    public class UserChangeContentDto
    {
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "ID")]
        public string Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        [Display(Name = "创建者")]
        public string Creator { get; set; }

        /// <summary>
        /// 更改者
        /// </summary>
        [Display(Name = "更改者")]
        public string Updater { get; set; }

        /// <summary>
        /// 更改时间
        /// </summary>
        [Display(Name = "更改时间")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        [Display(Name = "用户姓名")]
        public string UserName { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        [Display(Name = "用户id")]
        public string UserId { get; set; }

        /// <summary>
        /// 小组名称
        /// </summary>
        [Display(Name = "小组名称")]
        public string GroupName { get; set; }

        /// <summary>
        /// 小组id
        /// </summary>
        [Display(Name = "小组id")]
        public string GroupId { get; set; }

        /// <summary>
        /// 小组名称扩展
        /// </summary>
        [Display(Name = "小组名称扩展")]
        public string GroupNameExt { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        [Display(Name = "部门名称")]
        public string DepartmentName { get; set; }

        /// <summary>
        /// 部门id
        /// </summary>
        [Display(Name = "部门id")]
        public string DepartmentId { get; set; }

        /// <summary>
        /// 部门名称扩展
        /// </summary>
        [Display(Name = "部门名称扩展")]
        public string DepartmentNameExt { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [Display(Name = "开始时间")]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 开始时间字符串
        /// </summary>
        [Display(Name = "开始时间字符串")]
        public string StartTimeStr { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [Display(Name = "结束时间")]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 结束时间字符串
        /// </summary>
        [Display(Name = "结束时间字符串")]
        public string EndTimeStr { get; set; }

        /// <summary>
        /// 员工状态
        /// </summary>
        [Display(Name = "员工状态")]
        public string UserState { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 备注扩展
        /// </summary>
        [Display(Name = "备注扩展")]
        public string RemarksExt { get; set; }

    }
}
