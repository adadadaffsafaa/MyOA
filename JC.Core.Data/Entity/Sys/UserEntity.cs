

using JC.Core.Data.Entity.Sys;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    [Description("用户实体")]
    /// <summary>
    /// 用户实体
    /// </summary>
    public class UserEntity : BaseEntity
    {

        /// <summary>
        /// 登录账号
        /// </summary>
        [Description("登录账号")]
        public string LoginName { get; set; }

        /// <summary>
        /// 真实姓名
        /// </summary>
        [Description("真是姓名")]
        public string RealName { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        [Description("邮箱")]
        public string Email { get; set; }

        /// <summary>
        /// 登录密码
        /// </summary>
        [Description("登录密码")]
        public string Password { get; set; }

        /// <summary>
        /// 是否是超级管理员
        /// </summary>
        [Description("是否是超级管理员")]
        public bool IsSuperMan { get; set; }

        /// <summary>
        ///  部门Id
        /// </summary>
        [Description("部门ID")]
        public string DepartmentId { get; set; }

        /// <summary>
        /// 用户拥有的角色
        /// </summary>
        [Description("用户拥有的角色")]
        public virtual ICollection<UserRoleEntity> UserRoles { get; set; }

        /// <summary>
        /// 部门
        /// </summary>
        [Description("部门")]
        public virtual DepartmentEntity Department { get; set; }


        /// <summary>
        /// 岗位
        /// </summary>
        public string Post { get; set; }

        /// <summary>
        /// 岗位名称
        /// </summary>
        public string PostName { get; set; }

        /// <summary>
        /// 巡检所属区域
        /// </summary>
        public string XJArea { get; set; }

        /// <summary>
        /// 技服所属区域
        /// </summary>
        public string JFArea { get; set; }

        /// <summary>
        /// 通知所属区域（用于安装等业务通知，一个用户可管理多个区域，建议逗号分隔存储）
        /// </summary>
        public string NotificationArea { get; set; }

        /// <summary>
        /// 安装维护区域（用于安装维护单异常池等业务，一个用户可管理多个区域，建议逗号分隔存储）
        /// </summary>
        public string InstallMaintainArea { get; set; }

        /// <summary>
        /// OpenId
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 是否可以授权
        /// </summary>
        public bool IsAuthorizer { get; set; }

        /// <summary>
        /// 所属大客户经理Id
        /// </summary>
        public string BelongsKeyCustomersMangerId { get; set; }

        /// <summary>
        /// 所属大客户经理
        /// </summary>
        public string BelongsKeyCustomersManger { get; set; }

        /// <summary>
        /// 钉钉上的用户Id
        /// </summary>
        public string DUserId { get; set; }

        /// <summary>
        /// 用户状态
        /// </summary>
        public string UserState { get; set; }

        /// <summary>
        /// 离职时间
        /// </summary>
        public DateTime? DimissionTime { get; set; }

        /// <summary>
        /// 是否参与统计
        /// </summary>
        public bool IsParticipateStats { get; set; }

        /// <summary>
        /// 数据权限（个人权限/组权限/管理权限）
        /// </summary>
        [Description("数据权限（个人权限/组权限/管理权限）")]
        public string DataPermission { get; set; }

        ///_____________关联的表________________________
        /// <summary>
        /// 关联技术心得表：一对多双向关联：子
        /// </summary>
        [Description("此车辆下的所有驾驶员")]
        public virtual IList<ShareMessEntity> ShareMess { get; set; }
    }
}
