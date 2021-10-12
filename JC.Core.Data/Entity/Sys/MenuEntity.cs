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
using System.Collections.Generic;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 菜单
    /// </summary>
    [Description("菜单")]
    public class MenuEntity : BaseEntity
    {
        /// <summary>
        /// 上级ID
        /// </summary>
        [Description("上级ID")]
        public string ParentId { get; set; }

        /// <summary>
        /// 编码
        /// </summary>
        [Description("编码")]
        public string Code { get; set; }

        /// <summary>
        /// 路径码=(上级的路径码+当前的Code)
        /// </summary>
        [Description("路径码=（上级的路径码+当前的Code）")]
        public string PathCode { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Description("名称")]
        public string Name { get; set; }

        /// <summary>
        /// URL
        /// </summary>
        [Description("URL")]
        public string Url { get; set; }

        /// <summary>
        /// 排序越大越靠后
        /// </summary>
        [Description("排序越大越靠后")]
        public int Order { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        [Description("图标")]
        public string Icon { get; set; }

        /// <summary>
        /// 菜单类型
        /// </summary>
        [Description("菜单类型")]
        public byte Type { get; set; }

        /// <summary>
        /// 角色菜单关系
        /// </summary>
        [Description("角色菜单关系")]
        public virtual IList<RoleMenuEntity> RoleMenus { get; set; }
    }
}
