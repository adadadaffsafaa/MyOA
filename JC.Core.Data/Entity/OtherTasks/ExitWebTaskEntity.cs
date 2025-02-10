using JC.Core.Infrastructure.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Data.Entity.OtherTasks
{
    /// <summary>
    /// OA退网任务表Entity
    /// </summary>
    [Description("OA退网任务表")]
    public class ExitWebTaskEntity : BaseEntity
    {

        /// <summary>
        /// 基础资料id
        /// </summary>
        [Description("基础资料id")]
        public string BasicInformationId { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        [Description("客户单位")]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Description("所属业务员")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 所属业务员Id
        /// </summary>
        [Description("所属业务员Id")]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 变更后的所属业务员
        /// </summary>
        [Description("变更后的所属业务员")]
        public string ChangeBelongingBusiness { get; set; }

        /// <summary>
        /// 变更后的所属业务员Id
        /// </summary>
        [Description("变更后的所属业务员Id")]
        public string ChangeBelongingBusinessId { get; set; }

        /// <summary>
        /// 变更后的车牌
        /// </summary>
        [Description("变更后的车牌")]
        public string ChangeCarNum { get; set; }

        /// <summary>
        /// 变更后的客户名称
        /// </summary>
        [Description("更新后的客户名称")]
        public string ChangeCostomerUnit { get; set; }

        /// <summary>
        /// 变更车类型
        /// </summary>
        [Description("变更车类型")]
        public string ChangeCarType { get; set; }

        /// <summary>
        /// 车主
        /// </summary>
        [Description("车主")]
        public string Owners { get; set; }

        /// <summary>
        /// 车主联系方式
        /// </summary>
        [Description("车主联系方式")]
        public string OwnersContact { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Description("车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        [Description("车辆类型")]
        public string CarType { get; set; }

        /// <summary>
        ///处理状态（已处理、待处理）
        /// </summary>
        [Description("处理状态（已处理、待处理）")]
        public string HandleState { get; set; }

        /// <summary>
        /// 处理时间
        /// </summary>
        [Description("处理时间")]
        public DateTime? HandleTime { get; set; }

        /// <summary>
        /// 处理人
        /// </summary>
        [Description("处理人")]
        public string HandleName { get; set; }

        /// <summary>
        /// 处理人Id
        /// </summary>
        [Description("处理人Id")]
        public string HandleNameId { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 批量下单id
        /// </summary>
        [Description("批量下单id")]
        public string BatchPlaceOrderId { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        [Description("任务类型")]
        public string TaskType { get; set; }

        /// <summary>
        /// 处理备注
        /// </summary>
        [Description("处理备注")]
        public string HandleRemarks { get; set; }

        /// <summary>
        /// 退网修改金额状态
        /// </summary>
        [Description("退网修改金额状态")]
        public string ExitWebUpdateMoneyState { get; set; }


        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }
    }
}
