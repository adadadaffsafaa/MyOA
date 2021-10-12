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
using System.Text.Json.Serialization;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 数据字典
    /// </summary>
    [Description("数据字典")]

    public class TypeEntity : BaseEntity
    {
        /// <summary>
        /// 字典Code
        /// </summary>
        [Description("字典Code")]
        public string TypeCode { get; set; }

        /// <summary>
        /// 字典名称
        /// </summary>
        [Description("字典名称")]
        public string TypeName { get; set; }

        /// <summary>
        /// 类型组Id
        /// </summary>
        [Description("类型组ID")]
        public string TypeGroupId { get; set; }

        /// <summary>
        /// 类型组
        /// </summary>
        [Description("类型组")]
        public virtual TypeGroupEntity TypeGroup { get; set; }

    }

    public class TypeExt
    {
        /// <summary>
        /// Id
        /// </summary>
        [Description("Id")]
        public string Id { get; set; }

        /// <summary>
        /// 字典Code
        /// </summary>
        [Description("字典Code")]
        public string TypeCode { get; set; }

        /// <summary>
        /// 字典名称
        /// </summary>
        [Description("字典名称")]
        public string TypeName { get; set; }

        /// <summary>
        /// 类型组Id
        /// </summary>
        [Description("类型组ID")]
        public string TypeGroupId { get; set; }
    }
}
