using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    [Description("用户变更记录实体")]
    /// <summary>
    /// 用户实体
    /// </summary>
    public class UserChangeContentEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Description("创建日期")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        [Description("创建者")]
        public string Creator { get; set; }

        /// <summary>
        /// 登录账号
        /// </summary>
        [Description("用户姓名")]
        public string UserNane { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        [Description("用户id")]
        public string UserId { get; set; }

        /// <summary>
        /// 小组名称
        /// </summary>
        [Description("小组名称")]
        public string GroupName { get; set; }

        /// <summary>
        /// 小组id
        /// </summary>
        [Description("小组id")]
        public string GroupId { get; set; }

        /// <summary>
        ///  部门名称
        /// </summary>
        [Description("部门名称")]
        public string DepartmentName { get; set; }

        /// <summary>
        ///  部门id
        /// </summary>
        [Description("部门id")]
        public string DepartmentId { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [Description("开始时间")]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [Description("结束时间")]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 员工状态
        /// </summary>
        [Description("员工状态")]
        public string UserState { get; set; }
    }
}
