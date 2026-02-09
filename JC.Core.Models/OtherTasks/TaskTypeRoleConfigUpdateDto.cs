using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.OtherTasks
{
    /// <summary>
    /// 任务类型角色配置更新DTO
    /// </summary>
    public class TaskTypeRoleConfigUpdateDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Required(ErrorMessage = "主键不能为空")]
        public string Id { get; set; }

        /// <summary>
        /// 任务类别（RoutineTask-常规任务, ChangeTask-变更任务）
        /// </summary>
        [Display(Name = "任务类别")]
        [Required(ErrorMessage = "任务类别不能为空")]
        public string TaskCategory { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        [Display(Name = "任务类型")]
        [Required(ErrorMessage = "任务类型不能为空")]
        public string TaskType { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        [Display(Name = "角色ID")]
        [Required(ErrorMessage = "角色ID不能为空")]
        public string RoleId { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remark { get; set; }
    }
}

