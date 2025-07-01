using System;

namespace JC.Core.Models.Filters
{
    public class BasicInformationFilters : BaseFilter
    {
        /// <summary>
        /// 安装模式
        /// </summary>
        public string InstallationMode { get; set; }

        /// <summary>
        /// 批量导入Id数组字符串
        /// </summary>
        public string UploadFilesIds { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        public string CarType { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 车队
        /// </summary>
        public string MotorCade { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 是否查询欠款
        /// </summary>
        public bool IsSelectExpirat { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string CostomerType { get; set; }

        /// <summary>
        /// 业务员ID
        /// </summary>
        public string BusinessId { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        public DateTime? StartInstallDate { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        public DateTime? EndInstallDate { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        public DateTime? StartNextTimePayDate { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        public DateTime? EndNextTimePayDate { get; set; }

        /// <summary>
        /// 平台类型
        /// </summary>
        public string PlatformType { get; set; }

        /// <summary>
        /// 第一签约人ID
        /// </summary>
        public string FirstSignerId { get; set; }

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
        /// 是否已挂账
        /// </summary>
        public string IsOnAccount { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public string InstallId { get; set; }

        /// <summary>
        /// 业务员Id数组
        /// </summary>
        public string[] BusinessIdArray { get; set; }

        /// <summary>
        /// 批量查询ID
        /// </summary>
        public string BatchQueryId { get; set; }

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
        /// 第一签约时间
        /// </summary>
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 所属业务员ID
        /// </summary>
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员Id数组
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 是否拥有查看个人车辆所有角色
        /// </summary>
        public bool IsPrivateCarFlag { get; set; }

        /// <summary>
        /// 欠款情况
        /// </summary>
        public string DebtSituation { get; set; }
    }
}
