using System.Collections.Generic;

namespace JC.Core.Models.OtherTasks
{
    /// <summary>
    /// 按角色汇总的任务数据DTO
    /// </summary>
    public class TaskSummaryByRoleDto
    {
        /// <summary>
        /// 角色ID
        /// </summary>
        public string RoleId { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// 任务类型汇总列表
        /// </summary>
        public List<TaskTypeSummaryDto> TaskTypeSummaries { get; set; }
    }

    /// <summary>
    /// 任务类型汇总DTO
    /// </summary>
    public class TaskTypeSummaryDto
    {
        /// <summary>
        /// 任务类别
        /// </summary>
        public string TaskCategory { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public string TaskType { get; set; }

        /// <summary>
        /// 未处理数量
        /// </summary>
        public int PendingCount { get; set; }
    }

    /// <summary>
    /// 任务详情列表DTO
    /// </summary>
    public class TaskDetailListDto
    {
        /// <summary>
        /// 任务列表
        /// </summary>
        public List<TaskDetailDto> Tasks { get; set; }

        /// <summary>
        /// 总记录数
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// 每页数量
        /// </summary>
        public int Rows { get; set; }
    }

    /// <summary>
    /// 任务详情DTO
    /// </summary>
    public class TaskDetailDto
    {
        /// <summary>
        /// 任务ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 任务类别
        /// </summary>
        public string TaskCategory { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public string TaskType { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 客户姓名
        /// </summary>
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string CostomerType { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        public string Bussiness { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public System.DateTime? CreateDateTime { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 处理状态（变更任务）
        /// </summary>
        public string HandleState { get; set; }

        /// <summary>
        /// 客服处理状态（常规任务）
        /// </summary>
        public string CustomerHandleState { get; set; }

        /// <summary>
        /// 财务处理状态（常规任务）
        /// </summary>
        public string FinanceHandleState { get; set; }

        /// <summary>
        /// 车牌号（变更任务）
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 车辆数量（变更任务）
        /// </summary>
        public int? CarCount { get; set; }

        /// <summary>
        /// 任务描述（常规任务）
        /// </summary>
        public string TaskDescribe { get; set; }
    }
}

