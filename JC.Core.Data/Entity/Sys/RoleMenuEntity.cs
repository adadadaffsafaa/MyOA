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
    /// 角色菜单关系实体
    /// </summary>
    [Description("角色菜单关系实体")]
    public class RoleMenuEntity : BaseEntity
    {

        /// <summary>
        /// 角色ID
        /// </summary>
        [Description("角色ID")]
        public string RoleId { get; set; }

        /// <summary>
        /// 菜单ID
        /// </summary>
        [Description("菜单ID")]
        public string MenuId { get; set; }

        /// <summary>
        /// 角色
        /// </summary>
        [Description("角色")]
        public virtual RoleEntity Role { get; set; }

        /// <summary>
        /// 菜单
        /// </summary>
        [Description("菜单")]
        public virtual MenuEntity Menu { get; set; }
    }
}
