using JC.Core.Data.Entity;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity.OtherTasks
{
    /// <summary>
    /// 任务类型角色配置表Entity
    /// </summary>
    [Description("任务类型角色配置表")]
    public class TaskTypeRoleConfigEntity : BaseEntity
    {
        /// <summary>
        /// 任务类别（RoutineTask-常规任务, ChangeTask-变更任务）
        /// </summary>
        [Description("任务类别（RoutineTask-常规任务, ChangeTask-变更任务）")]
        [MaxLength(50)]
        [Required]
        public string TaskCategory { get; set; }

        /// <summary>
        /// 任务类型（如：报表、销售、报停、退网、变更车牌、变更客户名称等）
        /// </summary>
        [Description("任务类型")]
        [MaxLength(100)]
        [Required]
        public string TaskType { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        [Description("角色ID")]
        [MaxLength(36)]
        [Required]
        public string RoleId { get; set; }

        /// <summary>
        /// 角色名称（冗余字段，便于查询）
        /// </summary>
        [Description("角色名称")]
        [MaxLength(100)]
        public string RoleName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remark { get; set; }

        /// <summary>
        /// 角色（导航属性）
        /// </summary>
        public virtual RoleEntity Role { get; set; }
    }
}

