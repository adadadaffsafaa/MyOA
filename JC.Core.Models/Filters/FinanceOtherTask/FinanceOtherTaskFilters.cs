using System;

namespace JC.Core.Models.Filters.FinanceOtherTask
{
    public class FinanceOtherTaskFilters :BaseFilter
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string CostomerType { get; set; }

        /// <summary>
        /// 安装业务员ID
        /// </summary>
        public string BusinessId { get; set; }

        /// <summary>
        /// 入账业务员ID
        /// </summary>
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 第一签约人ID
        /// </summary>
        public string FirstSignerId { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        public DateTime? StartInstallDate { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        public DateTime? EndInstallDate { get; set; }

        /// <summary>
        /// 部门ID
        /// </summary>
        public string DepartmentId { get; set; }

        /// <summary>
        /// 缴费方式
        /// </summary>
        public string PaymentMode { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        public string UseState { get; set; }

        /// <summary>
        /// 安装模式
        /// </summary>
        public string InstallationMode { get; set; }

        /// <summary>
        /// 业务员Id数组
        /// </summary>
        public string[] BusinessIdArray { get; set; }

        /// <summary>
        /// 字段
        /// </summary>
        public string Field { get; set; }

        /// <summary>
        /// 分隔符
        /// </summary>
        public string Separator { get; set; }

        /// <summary>
        /// 车票/ID字符串
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 车牌号数组
        /// </summary>
        public string[] CarNumArray { get; set; }

        /// <summary>
        /// 车载号数组
        /// </summary>
        public string[] TerminalIDArray { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        public string HandleStatus { get; set; }
    }
}
