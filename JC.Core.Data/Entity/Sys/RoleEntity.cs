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


using System.Collections.Generic;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 角色实体
    /// </summary>
    [Description("角色实体")]
    public class RoleEntity : BaseEntity
    {

        /// <summary>
        /// 角色名称
        /// </summary>
        [Description("角色名称")]
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Description("描述")]
        public string Description { get; set; }

        /// <summary>
        /// 用户角色关系
        /// </summary>
        [Description("用户角色关系")]
        public virtual IList<UserRoleEntity> UserRoles { get; set; }

        /// <summary>
        /// 角色菜单关系
        /// </summary>
        [Description("角色菜单关系")]
        public virtual IList<RoleMenuEntity> RoleMenus { get; set; } 
    }
}
