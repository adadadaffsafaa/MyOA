using System;
using System.Collections.Generic;
using System.ComponentModel;
using JC.Core.Data.Entity;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 部门实体
    /// </summary>
    [Description("部门实体")]

    public class DepartmentEntity : BaseEntity
    {
        /// <summary>
        /// 部门名称
        /// </summary>
        [Description("部门名称")]
        public string Name { get; set; }

        /// <summary>
        /// 全称(上级部门的名称-当前部门名称)
        /// </summary>
        [Description("全称(上级部门的名称-当前部门名称)")]
        public string FullName { get; set; }

        /// <summary>
        /// 上级部门
        /// </summary>
        [Description("上级部门")]
        public string ParentId { get; set; }

        /// <summary>
        /// 路径码=(上级的路径码+当前的Code)
        /// </summary>
        [Description("路径码=(上级的路径码+当前的Code)")]
        public string PathCode { get; set; }

        /// <summary>
        /// 此部门下的用户
        /// </summary>
        [Description("此部门下的用户")]
        public virtual IList<UserEntity> Users { get; set; }
    }
}
