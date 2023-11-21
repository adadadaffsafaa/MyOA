using System;

namespace JC.Core.Models.Filters.Customer
{
    /// <summary>
    /// 行业客户记录过滤类
    /// </summary>
    public class IndustryCustomerRecordedFilters : BaseFilter
    {
        /// <summary>
        /// 主键id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 个人客户单位
        /// </summary>
        public string PersonalCostomerUnit { get; set; }

        /// <summary>
        /// 是否开票
        /// </summary>
        public string IsNotInvoice { get; set; }

        /// <summary>
        /// 入账Id
        /// </summary>
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string CostomerType { get; set; }

        /// <summary>
        /// 回款类型
        /// </summary>
        public string FeeType { get; set; }

        /// <summary>
        /// 明细审核状态
        /// </summary>
        public string DetailAuditState { get; set; }

        /// <summary>
        /// 入账审核状态
        /// </summary>
        public string EntryAuditState { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员id
        /// </summary>
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 所属业务员id
        /// </summary>
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 实际收款人
        /// </summary>
        public string RealityCollectionPeople { get; set; }

        /// <summary>
        /// 实际收款人id
        /// </summary>
        public string RealityCollectionPeopleId { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        public string EntryType { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        public DateTime EntryTime { get; set; }

        /// <summary>
        /// 起始入账时间
        /// </summary>
        public DateTime? StartEntryTime { get; set; }

        /// <summary>
        /// 截止入账时间
        /// </summary>
        public DateTime? EndEntryTime { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        public decimal? EntryMoney { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updater { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        public decimal ReceivablesMoney { get; set; }

        /// <summary>
        /// 已收金额
        /// </summary>
        public decimal ReceivedMoney { get; set; }

        /// <summary>
        /// 待收金额
        /// </summary>
        public decimal NotReceivedMoney { get; set; }

        /// <summary>
        /// 所属业务员Id数组
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 入账备注
        /// </summary>
        public string EntryRemarks { get; set; }

        /// <summary>
        /// 数据来源字符串
        /// </summary>
        public string DataSourceStr { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 是否点击异常车辆数按钮
        /// </summary>
        public string IsOnAbnormalEntryCount { get; set; }

        /// <summary>
        /// 是否拥有查看个人车辆所有的角色
        /// </summary>
        public bool IsPrivateCarFlag { get; set; }
    }
}
