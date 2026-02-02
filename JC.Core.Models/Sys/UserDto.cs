using System;
using System.Collections.Generic;

namespace JC.Core.Models
{
    /// <summary>
    /// 用户DTO
    /// </summary>
    public class UserDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 登录账号
        /// </summary>
        public string LoginName { get; set; }

        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 用户状态
        /// </summary>
        public string UserState { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 用户状态时间字符串
        /// </summary>
        public string UserStateTimeStr { get; set; }

        /// <summary>
        ///  公司Id
        /// </summary>
        public string DepartmentId { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        public string DepartmentName { get; set; }

        /// <summary>
        /// 小组名称
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// 用户拥有的角色
        /// </summary>
        public virtual IList<UserRoleDto> UserRoles { get; set; }

        /// <summary>
        /// 数据权限（个人权限/组权限/管理权限）
        /// </summary>
        public string DataPermission { get; set; }


        /// <summary>
        /// 岗位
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
        /// 是否可以授权（默认：否）
        /// </summary>
        public bool IsAuthorizer { get; set; }

        /// <summary>
        /// 钉钉上的用户Id
        /// </summary>
        public string DUserId { get; set; }

        /// <summary>
        /// 离职时间
        /// </summary>
        public DateTime? DimissionTime { get; set; }

        /// <summary>
        /// 是否参与统计
        /// </summary>
        public bool IsParticipateStats { get; set; }

        /// <summary>
        /// 是否参与统计字符串
        /// </summary>
        public string IsParticipateStatsStr { get; set; }

        /// <summary>
        /// 所属大客户经理Id
        /// </summary>
        public string BelongsKeyCustomersMangerId { get; set; }

        /// <summary>
        /// 所属大客户经理
        /// </summary>
        public string BelongsKeyCustomersManger { get; set; }
    }
}
