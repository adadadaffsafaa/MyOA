using System;

namespace JC.Core.Models.Filters
{
    public class InstallAccountFilters :BaseFilter
    {
        /// <summary>
        /// 主键id数组字符串
        /// </summary>
        public string Ids { get; set; }

        /// <summary>
        /// 使用状态（在网、退网、暂停、已报废）
        /// </summary>
        public string UseState { get; set; }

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
        /// 所属业务员ID
        /// </summary>
        public string BelongingBusinessId { get; set; }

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
        /// 缴费方式
        /// </summary>
        public string PaymentMode { get; set; }

        /// <summary>
        /// 应收金额（安装费）
        /// </summary>
        public decimal ReceivableAmount { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        public decimal ServiceFee { get; set; }

        /// <summary>
        /// 未收金额
        /// </summary>
        public decimal NotReceivedAmount { get; set; }

        /// <summary>
        /// 回款状态
        /// </summary>
        public string PaymentState { get; set; }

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
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 是否拥有查看个人车辆所有的角色
        /// </summary>
        public bool IsPrivateCarFlag { get; set; }
    }
}
