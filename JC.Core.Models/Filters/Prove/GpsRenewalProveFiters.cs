using System;

namespace JC.Core.Models.Filters.Prove
{
    /// <summary>
    /// 续费证明查询过滤类
    /// </summary>
    public class GpsRenewalProveFiters : BaseFilter
    {
        /// <summary>
        /// 主键id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 主键id数组
        /// </summary>
        public string[] IdArray { get; set; }

        /// <summary>
        /// 主键id数组字符串
        /// </summary>
        public string IdArrayStr { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 所属业务员小组
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 车主
        /// </summary>
        public string CarOwner { get; set; }

        /// <summary>
        /// 打印处理状态
        /// </summary>
        public string PrintedHandleState { get; set; }

        /// <summary>
        /// 货运处理状态
        /// </summary>
        public string FreightHandleState { get; set; }

        /// <summary>
        /// 货运处理备注
        /// </summary>
        public string FreightHandleRemarks { get; set; }

        /// <summary>
        /// 还原货运处理状态
        /// </summary>
        public string RevertFreightHandleState { get; set; }

        /// <summary>
        /// 生成电子档状态
        /// </summary>
        public string GeneratedState { get; set; }

        /// <summary>
        /// 回款状态
        /// </summary>
        public string PaymentState { get; set; }

        /// <summary>
        /// 入账状态
        /// </summary>
        public string EntryState { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string CreatorId { get; set; }

        /// <summary>
        /// 下单日期开始
        /// </summary>
        public DateTime? StartCreateDateTime { get; set; }

        /// <summary>
        /// 下单日期结束
        /// </summary>
        public DateTime? EndCreateDateTime { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNumListStr { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        public string FrameNumber { get; set; }

        /// <summary>
        /// 客户单位名称
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员id
        /// </summary>
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 所属业务员ID
        /// </summary>
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 安装业务员ID
        /// </summary>
        public string BusinessId { get; set; }

        /// <summary>
        /// 安装业务员
        /// </summary>
        public string Business { get; set; }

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
        /// 安装日期开始
        /// </summary>
        public DateTime? StartInstallDate { get; set; }

        /// <summary>
        /// 安装日期结束
        /// </summary>
        public DateTime? EndInstallDate { get; set; }

        /// <summary>
        /// 车牌号数组
        /// </summary>
        public string[] CarNumArray { get; set; }

        /// <summary>
        /// 车载号数组
        /// </summary>
        public string[] TerminalIDArray { get; set; }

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
        /// 车牌/ID字符串
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 批量下单id
        /// </summary>
        public string BatchPlaceAnOrderId { get; set; }

        /// <summary>
        /// 证明编号
        /// </summary>
        public string ProveNumber { get; set; }

        /// <summary>
        /// 证明编号
        /// </summary>
        public string ProveNumberListStr { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        public string UseState { get; set; }

        /// <summary>
        /// 是否拥有超级管理员角色
        /// </summary>
        public bool IsSuperAdminFlag { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public decimal? Money { get; set; }

        /// <summary>
        /// 入账备注
        /// </summary>
        public string EntryRemarks { get; set; }

        /// <summary>
        /// 是否作废
        /// </summary>
        public string IsInvalidatedStr { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal? PreferentialAmount { get; set; }

        /// <summary>
        /// 优惠月数
        /// </summary>
        public int PreferentialMonths { get; set; }

    }
}
