using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.DailySummary
{
    /// <summary>
    /// 每日汇总实体
    /// </summary>
    [Description("每日汇总实体")]
    public class DailySummaryEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 业务员姓名
        /// </summary>
        [Description("业务员姓名")]
        public string BussinessName { get; set; }

        /// <summary>
        /// 业务员ID
        /// </summary>
        [Description("业务员ID")]
        public string BussinessId { get; set; }

        /// <summary>
        /// 业务员钉钉ID
        /// </summary>
        [Description("业务员钉钉ID")]
        public string BussinessDUserId { get; set; }

        /// <summary>
        /// 汇总日期（只包含日期部分）
        /// </summary>
        [Description("汇总日期")]
        public DateTime SummaryDate { get; set; }

        /// <summary>
        /// 安装车辆信息（JSON格式存储：[{CarNum, EquipmentID, Costomerunit, XMPerson, CompleteTime}]）
        /// </summary>
        [Description("安装车辆信息")]
        public string InstallCars { get; set; }

        /// <summary>
        /// 维护车辆信息（JSON格式存储：[{CarNum, CostomerName, AbnormalType, CompleteTime}]）
        /// </summary>
        [Description("维护车辆信息")]
        public string MaintainCars { get; set; }

        /// <summary>
        /// 是否已发送
        /// </summary>
        [Description("是否已发送")]
        public bool IsSent { get; set; }

        /// <summary>
        /// 发送时间
        /// </summary>
        [Description("发送时间")]
        public DateTime? SendTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Description("创建时间")]
        public DateTime? CreateDateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Description("更新时间")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [Description("是否删除")]
        public bool IsDeleted { get; set; }
    }
}




