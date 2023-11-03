using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.TimingStorageTask.DataAnalyse
{
    /// <summary>
    /// 回款管理数据分析实体
    /// </summary>
    [Description("回款管理数据分析实体")]
    public class PaymentDataAnalyseEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Description("创建时间")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [Description("是否删除")]
        public bool IsDeleted { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        [Description("用户id")]
        public string UserId { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        [Description("用户姓名")]
        public string UserName { get; set; }

        /// <summary>
        /// 小组id
        /// </summary>
        [Description("小组id")]
        public string GroupId { get; set; }

        /// <summary>
        /// 小组姓名
        /// </summary>
        [Description("小组姓名")]
        public string GroupName { get; set; }

        /// <summary>
        /// 部门id
        /// </summary>
        [Description("部门id")]
        public string DepartmentId { get; set; }

        /// <summary>
        /// 部门姓名
        /// </summary>
        [Description("部门姓名")]
        public string DepartmentName { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [Description("开始时间")]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [Description("结束时间")]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 一站式回款
        /// </summary>
        [Description("一站式回款")]
        public decimal OneStopPayment { get; set; }

        /// <summary>
        /// 保险回款
        /// </summary>
        [Description("保险回款")]
        public decimal InSurancePayment { get; set; }

        /// <summary>
        /// gps服务回款
        /// </summary>
        [Description("gps服务回款")]
        public decimal GpsServicePayment { get; set; }

        /// <summary>
        /// gps安装回款
        /// </summary>
        [Description("gps安装回款")]
        public decimal GpsInstallPayment { get; set; }
    }
}
