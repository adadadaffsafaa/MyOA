namespace JC.Core.Models.Filters.OtherTasks
{
    /// <summary>
    /// 任务类型角色配置查询过滤器
    /// </summary>
    public class TaskTypeRoleConfigFilters
    {
        /// <summary>
        /// 页码
        /// </summary>
        public int page { get; set; } = 1;

        /// <summary>
        /// 每页数量
        /// </summary>
        public int rows { get; set; } = 15;

        /// <summary>
        /// 任务类别
        /// </summary>
        public string TaskCategory { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public string TaskType { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        public string RoleId { get; set; }

        /// <summary>
        /// 关键词搜索
        /// </summary>
        public string keywords { get; set; }
    }
}

