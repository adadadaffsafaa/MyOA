using JC.Core.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Models.Filters.RoutineTask
{
    public class RoutineTaskFilters :BaseFilter
    {

        /// <summary>
        /// 业务负责人
        /// </summary>
        public string bussiness { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string costomerunit { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string costomerName { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string costomerType { get; set; }

        /// <summary>
        /// 客服跟进状态
        /// </summary>
        public string customerHandleState { get; set; }

        /// <summary>
        /// 财务跟进状态
        /// </summary>
        public string financeHandleState { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public string taskType { get; set; }

        /// <summary>
        /// 下单日期
        /// </summary>
        public DateTime? ordertime_start { get; set; }

        /// <summary>
        /// 下单日期
        /// </summary>
        public DateTime? ordertime_end { get; set; }

        /// <summary>
        /// 流转人
        /// </summary>
        public string transferOperator { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string creator { get; set; }

        /// <summary>
        /// 任务描述
        /// </summary>
        public string taskDescribe { get; set; }
    }
}
