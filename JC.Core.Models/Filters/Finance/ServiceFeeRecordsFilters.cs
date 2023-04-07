using System;

namespace JC.Core.Models.Filters
{
    public class ServiceFeeRecordsFilters : BaseFilter
    {
        /// <summary>
        /// 客户单位
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        public string MotorCade { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        public string SelfMadeNumber { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        public string EquipmentName { get; set; }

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
        /// 入账金额
        /// </summary>
        public decimal EntryAmount { get; set; } = 0;

        /// <summary>
        /// 入账方式
        /// </summary>
        public string EntryType { get; set; }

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
        /// 入账日期
        /// </summary>
        public DateTime? StartEntryDate { get; set; }

        /// <summary>
        /// 入账日期
        /// </summary>
        public DateTime? EndEntryDate { get; set; }

        /// <summary>
        ///审核状态【已审核、未审核】
        /// </summary>
        public string CheckStatus { get; set; }

        /// <summary>
        /// 行业入账ID
        /// </summary>
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 时间异常车辆查询
        /// </summary>
        public bool QueryAbnormalCarSum { get; set; } = false;

        /// <summary>
        /// 金额异常车辆查询
        /// </summary>
        public bool QueryAmountSearchAbnormalCarSum { get; set; } = false;
    }
}
