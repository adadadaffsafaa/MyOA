using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Data.Entity.OtherTasks
{
    /// <summary>
    /// OA常规任务表Entity
    /// </summary>
    [Description("OA常规任务表")]
    public class RoutineTaskEntity : BaseEntity
    {
        /// <summary>
        /// 任务类型（报表、销售、报停、退网）
        /// </summary>
        [Description("任务类型（报表、销售、报停、退网）")]
        [MaxLength(36)]
        public string TaskType { get; set; }

        /// <summary>
        /// "财务处理状态（已处理、跟进）
        /// </summary>
        [Description("财务处理状态（已处理、跟进）")]
        [MaxLength(36)]
        public string FinanceHandleState { get; set; }

        /// <summary>
        ///客服处理状态（已处理、跟进）
        /// </summary>
        [Description("客服处理状态（已处理、跟进）")]
        [MaxLength(36)]
        public string CustomerHandleState { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        [Description("客户单位")]
        [MaxLength(100)]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 客户姓名
        /// </summary>
        [Description("客户姓名")]
        [MaxLength(100)]
        public string CostomerName { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Description("联系电话")]
        [MaxLength(200)]
        public string ContactTel { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        [MaxLength(100)]
        public string CostomerType { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        [Description("下单人")]
        [MaxLength(36)]
        public string OaOperator { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [Description("下单时间")]
        public DateTime Ordertime { get; set; }

        /// <summary>
        /// 业务负责人ID
        /// </summary>
        [Description("业务负责人ID")]
        [MaxLength(36)]
        public string BusinessId { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Description("业务负责人")]
        [MaxLength(36)]
        public string Bussiness { get; set; }


        /// <summary>
        /// 任务描述
        /// </summary>
        [Description("任务描述")]
        public string TaskDescribe { get; set; }

        /// <summary>
        /// 财务跟进情况（内容+操作人+操作时间）
        /// </summary>
        [Description("财务跟进情况（内容+操作人+操作时间）")]
        public string FinanceFollowSituation { get; set; }

        /// <summary>
        /// 客服跟进情况（内容+操作人+操作时间）
        /// </summary>
        [Description("客服跟进情况（内容+操作人+操作时间）")]
        public string CostomerFollowSituation { get; set; }

        /// <summary>
        /// 附件
        /// </summary>
        [Description("附件")]
        public string Enclosure { get; set; }

        /// <summary>
        /// 流转人
        /// </summary>
        [Description("流转人")]
        public string TransferOperator { get; set; }





    }
}
