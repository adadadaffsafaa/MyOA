using System;

namespace JC.Core.Models.Filters.OtherTasks
{
    /// <summary>
    /// 任务汇总查询过滤器
    /// </summary>
    public class TaskSummaryFilters : BaseFilter
    {
        /// <summary>
        /// 当前用户ID
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        public string RoleId { get; set; }

        /// <summary>
        /// 任务类别（RoutineTask-常规任务, ChangeTask-变更任务）
        /// </summary>
        public string TaskCategory { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public string TaskType { get; set; }

        // 常规任务查询条件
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
        /// 下单人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 客服处理状态
        /// </summary>
        public string CustomerHandleState { get; set; }

        /// <summary>
        /// 财务处理状态
        /// </summary>
        public string FinanceHandleState { get; set; }

        /// <summary>
        /// 下单时间开始
        /// </summary>
        public DateTime? OrdertimeStart { get; set; }

        /// <summary>
        /// 下单时间结束
        /// </summary>
        public DateTime? OrdertimeEnd { get; set; }

        /// <summary>
        /// 任务描述
        /// </summary>
        public string TaskDescribe { get; set; }

        // 变更任务查询条件
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 所属业务员ID
        /// </summary>
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 创建时间开始
        /// </summary>
        public DateTime? StartCreateDateTime { get; set; }

        /// <summary>
        /// 创建时间结束
        /// </summary>
        public DateTime? EndCreateDateTime { get; set; }
    }
}

