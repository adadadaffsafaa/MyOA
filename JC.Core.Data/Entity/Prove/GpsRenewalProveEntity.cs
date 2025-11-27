using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.Prove
{
    /// <summary>
    /// GPS续费证明实体
    /// </summary>
    public class GpsRenewalProveEntity : BaseEntity
    {
        /// <summary>
        /// 是否作废证明
        /// </summary>
        [Description("是否作废证明")]
        public bool IsInvalidated { get; set; }

        /// <summary>
        /// 申请作废状态
        /// </summary>
        [Description("申请作废状态")]
        public string InvalidatedState { get; set; }

        /// <summary>
        /// 当前作废审核员
        /// </summary>
        [Description("当前作废审核员")]
        public string CurrentInvalidatedAuditName { get; set; }

        /// <summary>
        /// 当前作废审核员Id
        /// </summary>
        [Description("当前作废审核员Id")]
        public string CurrentInvalidatedAuditId { get; set; }

        /// <summary>
        /// 历史作废审核员
        /// </summary>
        [Description("历史作废审核员")]
        public string HistoryInvalidatedAuditName { get; set; }

        /// <summary>
        /// 历史作废审核员Id
        /// </summary>
        [Description("历史作废审核员Id")]
        public string HistoryInvalidatedAuditId { get; set; }

        /// <summary>
        /// 是否打印实体证明
        /// </summary>
        [Description("是否打印实体证明")]
        public bool IsPrinted { get; set; }

        /// <summary>
        /// 打印时间
        /// </summary>
        [Description("打印时间")]
        public DateTime? PrintedTime { get; set; }

        /// <summary>
        /// 打印人
        /// </summary>
        [Description("打印人")]
        public string Printed { get; set; }

        /// <summary>
        /// 打印处理状态
        /// </summary>
        [Description("打印处理状态")]
        public string PrintedHandleState { get; set; }

        /// <summary>
        /// 生成电子档时间
        /// </summary>
        [Description("生成电子档时间")]
        public DateTime? GeneratedTime { get; set; }

        /// <summary>
        /// 生成电子档人
        /// </summary>
        [Description("生成电子档人")]
        public string Generated { get; set; }

        /// <summary>
        /// 生成电子档状态
        /// </summary>
        [Description("生成电子档状态")]
        public string GeneratedState { get; set; }

        /// <summary>
        /// 是否更改货运时间
        /// </summary>
        [Description("是否更改货运时间")]
        public bool IsFreight { get; set; }

        /// <summary>
        /// 货运处理时间
        /// </summary>
        [Description("货运处理时间")]
        public DateTime? FreightTime { get; set; }

        /// <summary>
        /// 货运处理人
        /// </summary>
        [Description("货运处理人")]
        public string Freight { get; set; }

        /// <summary>
        /// 货运处理状态
        /// </summary>
        [Description("货运处理状态")]
        public string FreightHandleState { get; set; }

        /// <summary>
        /// 货运处理备注
        /// </summary>
        [Description("货运处理备注")]
        public string FreightHandleRemarks { get; set; }

        /// <summary>
        /// 还原货运时间处理状态
        /// </summary>
        [Description("还原货运时间处理状态")]
        public string RevertFreightHandleState { get; set; }

        /// <summary>
        /// 回款状态
        /// </summary>
        [Description("回款状态")]
        public string PaymentState { get; set; }

        /// <summary>
        /// 是否需要销账
        /// </summary>
        [Description("是否需要销账")]
        public bool IsWrittenOff { get; set; }

        /// <summary>
        /// 证明编号
        /// </summary>
        [Description("证明编号")]
        public string ProveNumber { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Description("金额")]
        public decimal? Money { get; set; }

        /// <summary>
        /// 业主/车主
        /// </summary>
        [Description("业主/车主")]
        public string CarOwner { get; set; }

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
        /// 车载终端型号
        /// </summary>
        [Description("车载终端型号")]
        public string VehicleTerminalModel { get; set; }

        /// <summary>
        /// 交通运输部公告批次
        /// </summary>
        [Description("交通运输部公告批次")]
        public string AnnouncementBatch { get; set; }

        /// <summary>
        /// 生产厂家
        /// </summary>
        [Description("生产厂家")]
        public string ProduceFactory { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        [Description("车牌颜色")]
        public string LicensePlateColor { get; set; }

        /// <summary>
        /// 卫星定位装置模式
        /// </summary>
        [Description("卫星定位装置模式")]
        public string GpsDeviceMode { get; set; }

        /// <summary>
        /// 入网时间
        /// </summary>
        [Description("入网时间")]
        public DateTime? NetworkAccessDate { get; set; }

        /// <summary>
        /// 最后上线时间
        /// </summary>
        [Description("最后上线时间")]
        public DateTime? LastOnlineDate { get; set; }

        /// <summary>
        /// 服务有效期开始时间
        /// </summary>
        [Description("服务有效期开始时间")]
        public DateTime? ServeValidStartDate { get; set; }

        /// <summary>
        /// 服务有效期结束时间
        /// </summary>
        [Description("服务有效期结束时间")]
        public DateTime? ServeValidLastDate { get; set; }

        /// <summary>
        /// 原服务有效期结束时间
        /// </summary>
        [Description("原服务有效期结束时间")]
        public DateTime? OldServeValidLastDate { get; set; }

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
        /// 证明备注
        /// </summary>
        [Description("证明备注")]
        public string ProveRemarks { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 作废备注
        /// </summary>
        [Description("作废备注")]
        public string InvalidatedRemarks { get; set; }

        /// <summary>
        /// 作废审核备注
        /// </summary>
        [Description("作废审核备注")]
        public string InvalidatedAuditRemarks { get; set; }

        /// <summary>
        /// 批量下单Id
        /// </summary>
        [Description("批量下单Id")]
        public string BatchPlaceAnOrderId { get; set; }

        /// <summary>
        /// 批量作废Id
        /// </summary>
        [Description("批量作废Id")]
        public string BatchInvalidatedId { get; set; }

        /// <summary>
        /// 基础资料Id
        /// </summary>
        [Description("基础资料Id")]
        public string BasicInformationId { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }

        /// <summary>
        /// 证明电子档地址
        /// </summary>
        [Description("证明电子档地址")]
        public string ProveUrlAddress { get; set; }

        /// <summary>
        /// 证明电子档图片地址
        /// </summary>
        [Description("证明电子档图片地址")]
        public string ImageUrlAddress { get; set; }
    }
}
