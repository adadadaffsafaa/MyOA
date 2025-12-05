using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 基础资料表
    /// </summary>
    [Description("基础资料表实体")]
    public class BasicInformationEntity : BaseEntity
    {
        /// <summary>
        /// 新装表Id
        /// </summary>
        [Description("新装表Id")]
        [MaxLength(36)]
        public string InstallId { get; set; }

        /// <summary>
        /// 仓库SIM信息表Id
        /// </summary>
        [Description("仓库SIM信息表Id")]
        [MaxLength(36)]
        public string CKSIMInfoId { get; set; }

        /// <summary>
        /// 安装模式
        /// </summary>
        [Description("安装模式")]
        [MaxLength(36)]
        public string InstallationMode { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        [MaxLength(50)]
        public string CarNum { get; set; }

        /// <summary>
        /// 车牌号
        /// 对 CarNum 作特殊处理，便于查询过滤
        /// 例如：CarNum 值为：吉AY6251（01号），处理后 CarNum_query 值为：吉AY6251
        /// </summary>
        [Description("用于查询过滤车牌号")]
        [MaxLength(50)]
        public string CarNum_query { get; set; }

        /// <summary>
        /// 第二车牌号
        /// </summary>
        [Description("第二车牌号")]
        [MaxLength(50)]
        public string SecondCarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Description("自编号")]
        [MaxLength(100)]
        public string SelfMadeNumber { get; set; }

        /// <summary>
        /// 客户单位名称
        /// </summary>
        [Description("客户单位名称")]
        [MaxLength(200)]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        [MaxLength(100)]
        public string CostomerType { get; set; }

        /// <summary>
        /// SIM 卡号
        /// </summary>
        [Description("SIM 卡号")]
        [MaxLength(20)]
        public string SimID { get; set; }

        /// <summary>
        /// 车载号（终端ID号）
        /// </summary>
        [Description("车载号")]
        [MaxLength(20)]
        public string TerminalID { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        [Description("车架号")]
        [MaxLength(30)]
        public string FrameNumber { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        [Description("隶属车队")]
        [MaxLength(100)]
        public string MotorCade { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Description("设备名称")]
        [MaxLength(100)]
        public string EquipmentName { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        [Description("安装日期")]
        public DateTime? InstallDate { get; set; }

        /// <summary>
        /// 部门Id
        /// </summary>
        [Description("部门Id")]
        [MaxLength(36)]
        public string DepartmentId { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        [Description("部门名称")]
        [MaxLength(200)]
        public string DepartmentName { get; set; }

        /// <summary>
        /// 下单业务员ID
        /// </summary>
        [Description("下单业务员ID")]
        [MaxLength(36)]
        public string BusinessId { get; set; }

        /// <summary>
        /// 下单业务员
        /// </summary>
        [Description("下单业务员")]
        [MaxLength(20)]
        public string Business { get; set; }

        /// <summary>
        /// 入账业务员ID
        /// </summary>
        [Description("入账业务员ID")]
        [MaxLength(36)]
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Description("入账业务员")]
        [MaxLength(20)]
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 第一签约人ID
        /// </summary>
        [Description("第一签约人ID")]
        [MaxLength(36)]
        public string FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约人（业务员）
        /// </summary>
        [Description("第一签约人")]
        [MaxLength(20)]
        public string FirstSigner { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Description("第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 平台类型
        /// </summary>
        [Description("平台类型")]
        [MaxLength(100)]
        public string PlatformType { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Description("服务费")]
        public decimal? ServiceFee { get; set; }

        /// <summary>
        /// 服务费单位（月/年）
        /// </summary>
        [Description("服务费单位")]
        [MaxLength(10)]
        public string ServiceFeeUnit { get; set; }

        /// <summary>
        /// 缴费方式
        /// </summary>
        [Description("缴费方式")]
        [MaxLength(36)]
        public string PaymentMode { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        [Description("安装费")]
        public decimal? InstallFee { get; set; }

        /// <summary>
        /// 上次缴费时间
        /// </summary>
        [Description("上次缴费时间")]
        public DateTime? ThisTimePayDate { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Description("下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        /// <summary>
        /// 最后入账时间
        /// </summary>
        [Description("最后入账时间")]
        public DateTime? LastPayDate { get; set; }

        /// <summary>
        /// 使用状态（在网、退网、暂停、已报废）
        /// </summary>
        [Description("使用状态")]
        [MaxLength(36)]
        public string UseState { get; set; }

        // <summary>
        /// 使用状态更改时间
        /// </summary>
        [Description("使用状态更改时间")]
        public DateTime? UseStateUpdateDate { get; set; }

        // <summary>
        /// 退网/暂停时间
        /// </summary>
        [Description("退网/暂停时间")]
        public DateTime? UseStateDate { get; set; }

        /// <summary>
        /// 车主联系方式
        /// </summary>
        [Description("车主联系方式")]
        [MaxLength(36)]
        public string ContactMode { get; set; }

        /// <summary>
        /// 市场费
        /// </summary>
        [Description("市场费")]
        public decimal? MarketFee { get; set; }

        /// <summary>
        /// 是否已挂账(true 挂账、false 未挂账)
        /// </summary>
        [Description("是否已挂账")]
        public bool IsOnAccount { get; set; } = false;

        /// <summary>
        /// 是否已阅读(true 已阅读、false 未阅读)
        /// </summary>
        [Description("是否已阅读")]
        public bool IsRead { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 变更内容
        /// </summary>
        [Description("变更内容")]
        public string ModifiedContents { get; set; }

        /// <summary>
        /// 审核状态【已审核、未审核】
        /// </summary>
        [Description("审核状态")]
        public string CheckStatus { get; set; } = "未审核";

        /// <summary>
        /// 记录字段旧的内容（格式是：ThisTimePayDate：相应的字段值|NextTimePayDate：相应的字段值|...|EntryBusiness：相应的字段值），方便恢复，以下是记录的字段
        /// 1、ThisTimePayDate（上次缴费时间）
        /// 2、NextTimePayDate（下次缴费时间）
        /// 3、LastPayDate（最后入账时间）
        /// 4、MarketFee（市场费）
        /// 5、EntryBusinessId（入账业务员ID）
        /// 6、EntryBusiness（入账业务员）
        /// </summary>
        [Description("旧内容")]
        public string OldContent { get; set; }

        /// <summary>
        /// 车类型【行业车或是个人车辆】
        /// </summary>
        [Description("车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 所属业务员ID
        /// </summary>
        [Description("所属业务员ID")]
        [MaxLength(36)]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Description("所属业务员")]
        [MaxLength(20)]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 1、ThisTimePayDate（上次缴费时间）
        /// 2、NextTimePayDate（下次缴费时间）
        /// 3、LastPayDate（最后入账时间）
        /// 4、MarketFee（市场费）
        /// 5、EntryBusinessId（入账业务员ID）
        /// 6、EntryBusiness（入账业务员）
        /// </summary>
        [Description("新装回款旧内容")]
        public string InstallPayOldContent { get; set; }

        /// <summary>
        /// 收费状态【收费、不收费】
        /// </summary>
        public string ChargeStatus { get; set; } = "收费";

        /// <summary>
        /// 收费说明
        /// </summary>
        public string ChargeDescription { get; set; }

        /// <summary>
        /// 最后跟进时间
        /// </summary>
        [Description("最后跟进时间")]
        public DateTime? EndFollowTime { get; set; }

        /// <summary>
        /// 下次跟进时间
        /// </summary>
        [Description("下次跟进时间")]
        public DateTime? NextFollowTime { get; set; }

        /// <summary>
        /// 最后开证明时间
        /// </summary>
        [Description("最后开证明时间")]
        public DateTime? EndCertifyTime { get; set; }

        /// <summary>
        /// 行驶证到期时间
        /// </summary>
        [Description("行驶证到期时间")]
        public DateTime? LicenseExpirationTime { get; set; }

        /// <summary>
        /// 转入公司
        /// </summary>
        [Description("转入公司")]
        public string MoveCompany { get; set; }

        /// <summary>
        /// 卫星定位装置模式
        /// </summary>
        [Description("卫星定位装置模式")]
        public string GpsDeviceMode { get; set; }

        /// <summary>
        /// 是否手动取消挂账
        /// </summary>
        [Description("是否手动取消挂账")]
        public bool IsManualCancelAccount { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }
    }
}
