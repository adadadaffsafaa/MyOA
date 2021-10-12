using System;

namespace JC.Core.Models.Filters
{
    public class CommissionFilters : BaseFilter
    {
        /// <summary>
        /// 单位名称
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 业务员ID
        /// </summary>
        public string BusinessId { get; set; }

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
        /// 第一签约时间
        /// </summary>
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 应回款时间
        /// </summary>
        public DateTime? ReceivablesTime { get; set; }

        /// <summary>
        /// 收款时间
        /// </summary>
        public DateTime? StartCollectionDate { get; set; }

        /// <summary>
        /// 收款时间
        /// </summary>
        public DateTime? EndCollectionDate { get; set; }

        /// <summary>
        /// 部门Id
        /// </summary>
        public string DepartmentId { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        public string CostType { get; set; }

        /// <summary>
        /// 是否已提成
        /// </summary>
        public string IsCommission { get; set; }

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
        /// Id
        /// </summary>
        public String Id { get; set; }

        /// <summary>
        /// 外键Id
        /// </summary>
        public String ForeignKeysId { get; set; }

        /// <summary>
        /// 提成金额
        /// </summary>
        public decimal? CommissionAmount { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public String CheckStatus { get; set; }
    }
}