/*******************************************************************************
* Copyright (C) Jcts.Com
* 
* Author: dj.wong
* Create Date: 09/04/2015 11:47:14
* Description: Automated building by service@Jcts.com 
* 
* Revision History:
* Date         Author               Description
*
*********************************************************************************/

using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 用户角色关系实体
    /// </summary>
    [Description("用户角色关系实体")]
    public class UserRoleEntity : BaseEntity
    {

        /// <summary>
        /// 用户ID
        /// </summary>
        [Description("用户ID")]
        public string UserId { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        [Description("角色ID")]
        public string RoleId { get; set; }

        /// <summary>
        /// 所属用户
        /// </summary>
        [Description("所属用户")]
        public virtual UserEntity User { get; set; }

        /// <summary>
        /// 角色
        /// </summary>
        [Description("角色")]
        public virtual RoleEntity Role { get; set; }
    }
}
