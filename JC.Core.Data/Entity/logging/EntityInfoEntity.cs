using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.logging
{
    [Description("权限-实体信息")]
    public class EntityInfoEntity:BaseEntity
    {
        [Description("实体类型全名")]
        /// <summary>
        /// 获取或设置 实体类型全名
        /// </summary>
        public string ClassName { get; set; }

        [Description("实体名称")]
        /// <summary>
        /// 获取或设置 实体名称
        /// </summary>
        public string Name { get; set; }

        [Description("是否启用数据日志")]
        /// <summary>
        /// 获取或设置 是否启用数据日志
        /// </summary>
        public bool DataLogEnabled { get; set; }

        [Description("实体属性信息Json字符串")]
        /// <summary>
        /// 获取或设置 实体属性信息Json字符串
        /// </summary>
        public string PropertyNamesJson { get; set; }

        //[Description("是否已逻辑删除")]
        /// <summary>
        /// 获取或设置 是否已逻辑删除
        /// </summary>
        //public bool IsDeleted { get; set; }
    }
}
