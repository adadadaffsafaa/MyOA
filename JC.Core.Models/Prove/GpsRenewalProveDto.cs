using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Prove
{
    /// <summary>
    /// GPS续费证明Dto
    /// </summary>
    [Display(Name = "GPS续费证明Dto")]
    public class GpsRenewalProveDto
    {
        /// <summary>
		/// 主键id
		/// </summary>
		[Display(Name = "主键id")]
        public String Id { get; set; }

        /// <summary>
        /// 主键id数组
        /// </summary>
        [Display(Name = "主键id数组")]
        public String[] IdArray { get; set; }

        /// <summary>
        /// 主键id数组字符串
        /// </summary>
        [Display(Name = "主键id数组字符串")]
        public String IdArrayStr { get; set; }

        /// <summary>
		/// 操作人
		/// </summary>
		[Display(Name = "操作人")]
        public String UserName { get; set; }

        /// <summary>
		/// 操作人Id
		/// </summary>
		[Display(Name = "操作人Id")]
        public String UserId { get; set; }

        /// <summary>
        /// 生成电子档状态
        /// </summary>
        [Display(Name = "生成电子档状态")]
        public String GeneratedState { get; set; }

        /// <summary>
        /// 打印处理状态
        /// </summary>
        [Display(Name = "打印处理状态")]
        public String PrintedHandleState { get; set; }

        /// <summary>
        /// 货运处理状态
        /// </summary>
        [Display(Name = "货运处理状态")]
        public String FreightHandleState { get; set; }

        /// <summary>
        /// 还原货运处理状态
        /// </summary>
        [Display(Name = "还原货运处理状态")]
        public String RevertFreightHandleState { get; set; }

        /// <summary>
        /// 回款状态
        /// </summary>
        [Display(Name = "回款状态")]
        public String PaymentState { get; set; }

        /// <summary>
        /// 入账状态
        /// </summary>
        [Display(Name = "入账状态")]
        public String EntryState { get; set; }

        /// <summary>
        /// 未回款金额
        /// </summary>
        [Display(Name = "未回款金额")]
        public decimal? NotPaymentMoney { get; set; }

        /// <summary>
        /// 未回款数量
        /// </summary>
        [Display(Name = "未回款数量")]
        public int NotPaymentSum { get; set; }

        /// <summary>
        /// 已入账、未回款数量
        /// </summary>
        [Display(Name = "已入账、未回款数量")]
        public int EntryNotPaymentSum { get; set; }

        /// <summary>
        /// 已回款金额
        /// </summary>
        [Display(Name = "已回款金额")]
        public decimal? AlreadyPaymentMoney { get; set; }

        /// <summary>
        /// 已作废证明数量
        /// </summary>
        [Display(Name = "已作废证明数量")]
        public int InvalidatedProveCount { get; set; }

        /// <summary>
        /// 证明数量
        /// </summary>
        [Display(Name = "证明数量")]
        public int ProveCount { get; set; }

        /// <summary>
        /// 车主
        /// </summary>
        [Display(Name = "车主")]
        public String CarOwner { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        [Display(Name = "车辆数")]
        public int CarSum { get; set; }

        /// <summary>
        /// 车辆信息字符串
        /// </summary>
        [Display(Name = "车辆信息字符串")]
        public string CarMessageStr { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        [Display(Name = "创建者")]
        public String Creator { get; set; }

        /// <summary>
        /// 批量id
        /// </summary>
        [Display(Name = "批量id")]
        public String BatchPlaceAnOrderId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 基础资料id
        /// </summary>
        [Display(Name = "基础资料id")]
        public String BasicInformationId { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 打印人
        /// </summary>
        [Display(Name = "打印人")]
        public String Printed { get; set; }

        /// <summary>
		/// 打印人扩展
		/// </summary>
		[Display(Name = "打印人扩展")]
        public String PrintedExt { get; set; }

        /// <summary>
        /// 打印时间
        /// </summary>
        [Display(Name = "打印时间")]
        public DateTime? PrintedTime { get; set; }

        /// <summary>
        /// 货运处理人
        /// </summary>
        [Display(Name = "货运处理人")]
        public String Freight { get; set; }

        /// <summary>
		/// 货运处理人扩展
		/// </summary>
		[Display(Name = "货运处理人扩展")]
        public String FreightExt { get; set; }

        /// <summary>
        /// 货运处理时间
        /// </summary>
        [Display(Name = "货运处理时间")]
        public DateTime? FreightTime { get; set; }

        /// <summary>
        /// 货运处理备注
        /// </summary>
        [Display(Name = "货运处理备注")]
        public String FreightHandleRemarks { get; set; }

        /// <summary>
        /// 生成电子档人
        /// </summary>
        [Display(Name = "生成电子档人")]
        public String Generated { get; set; }

        /// <summary>
		/// 生成电子档人扩展
		/// </summary>
		[Display(Name = "生成电子档人扩展")]
        public String GeneratedExt { get; set; }

        /// <summary>
        /// 生成电子档时间
        /// </summary>
        [Display(Name = "生成电子档时间")]
        public DateTime? GeneratedTime { get; set; }

        /// <summary>
		/// 所属人
		/// </summary>
		[Display(Name = "所属人")]
        public String BelongingBusiness { get; set; }

        /// <summary>
        /// 所属人扩展
        /// </summary>
        [Display(Name = "所属人扩展")]
        public String BelongingBusinessExt { get; set; }

        /// <summary>
        /// 所属人id
        /// </summary>
        [Display(Name = "所属人id")]
        public String BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属人名称
        /// </summary>
        [Display(Name = "所属人名称")]
        public String BelongingBusinessName { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Display(Name = "金额")]
        public decimal? Money { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public decimal? EntryMoney { get; set; }

        /// <summary>
        /// 证明编号
        /// </summary>
        [Display(Name = "证明编号")]
        public string ProveNumber { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        /// 车牌号数组字符串
        /// </summary>
        [Display(Name = "车牌号数组字符串")]
        public String CarNumString { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        public String TerminalID { get; set; }

        /// <summary>
        /// 是否作废字符串
        /// </summary>
        [Display(Name = "是否作废字符串")]
        public String IsInvalidatedStr { get; set; }

        /// <summary>
        /// 申请作废状态
        /// </summary>
        [Display(Name = "申请作废状态")]
        public String InvalidatedState { get; set; }

        /// <summary>
        /// 当前作废审核员
        /// </summary>
        [Display(Name = "当前作废审核员")]
        public String CurrentInvalidatedAuditName { get; set; }

        /// <summary>
        /// 历史作废审核员
        /// </summary>
        [Display(Name = "历史作废审核员")]
        public String HistoryInvalidatedAuditName { get; set; }

        /// <summary>
        /// 是否打印实体证明字符串
        /// </summary>
        [Display(Name = "是否打印实体证明")]
        public String IsPrintedStr { get; set; }

        /// <summary>
        /// 是否更改货运时间字符串
        /// </summary>
        [Display(Name = "是否更改货运时间字符串")]
        public String IsFreightStr { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Display(Name = "设备名称")]
        public String EquipmentName { get; set; }

        /// <summary>
        /// 车载终端型号
        /// </summary>
        [Display(Name = "车载终端型号")]
        public String VehicleTerminalModel { get; set; }

        /// <summary>
        /// 车载终端型号扩展
        /// </summary>
        [Display(Name = "车载终端型号扩展")]
        public String VehicleTerminalModelExt { get; set; }

        /// <summary>
        /// 生产厂家
        /// </summary>
        [Display(Name = "生产厂家")]
        public String ProduceFactory { get; set; }

        /// <summary>
        /// 交通运输部公告批次   
        /// </summary>
        [Display(Name = "交通运输部公告批次")]
        public String AnnouncementBatch { get; set; }

        /// <summary>
        /// 车牌颜色  
        /// </summary>
        [Display(Name = "车牌颜色")]
        public String LicensePlateColor { get; set; }

        /// <summary>
        /// 卫星定位装置模式   
        /// </summary>
        [Display(Name = "卫星定位装置模式")]
        public String GpsDeviceMode { get; set; }

        /// <summary>
        /// 入网时间
        /// </summary>
        [Display(Name = "入网时间")]
        public DateTime? NetworkAccessDate { get; set; }

        /// <summary>
        /// 入网时间字符串
        /// </summary>
        [Display(Name = "入网时间字符串")]
        public String NetworkAccessDateStr { get; set; }

        /// <summary>
        /// 最后上线时间
        /// </summary>
        [Display(Name = "最后上线时间")]
        public DateTime? LastOnlineDate { get; set; }

        /// <summary>
        /// 最后上线时间字符串
        /// </summary>
        [Display(Name = "最后上线时间字符串")]
        public String LastOnlineDateStr { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        /// <summary>
        /// 服务有效期开始时间
        /// </summary>
        [Display(Name = "服务有效期开始时间")]
        public DateTime? ServeValidStartDate { get; set; }

        /// <summary>
        /// 服务有效期开始时间字符串
        /// </summary>
        [Display(Name = "服务有效期开始时间字符串")]
        public String ServeValidStartDateStr { get; set; }

        /// <summary>
        /// 原服务有效期结束时间
        /// </summary>
        [Display(Name = "原服务有效期结束时间")]
        public DateTime? OldServeValidLastDate { get; set; }

        /// <summary>
        /// 服务有效期结束时间
        /// </summary>
        [Display(Name = "服务有效期结束时间")]
        public DateTime? ServeValidLastDate { get; set; }

        /// <summary>
        /// 服务有效期结束时间字符串
        /// </summary>
        [Display(Name = "服务有效期结束时间字符串")]
        public String ServeValidLastDateStr { get; set; }

        /// <summary>
        /// 服务有效期时间字符串
        /// </summary>
        [Display(Name = "服务有效期时间字符串")]
        public String ServeValidDateStr { get; set; }

        /// <summary>
        /// 证明备注
        /// </summary>
        [Display(Name = "证明备注")]
        public String ProveRemarks { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

        /// <summary>
        /// 入账备注
        /// </summary>
        [Display(Name = "入账备注")]
        public String EntryRemarks { get; set; }

        /// <summary>
        /// 申请作废备注
        /// </summary>
        [Display(Name = "申请作废备注")]
        public String InvalidatedRemarks { get; set; }

        /// <summary>
        /// 审核作废审核备注
        /// </summary>
        [Display(Name = "审核作废审核备注")]
        public String InvalidatedAuditRemarks { get; set; }

        /// <summary>
        /// 批量申请作废id
        /// </summary>
        [Display(Name = "批量申请作废id")]
        public String BatchInvalidatedId { get; set; }

        /// <summary>
        /// 电子档地址
        /// </summary>
        [Display(Name = "电子档地址")]
        public String ProveUrlAddress { get; set; }

        /// <summary>
        /// 电子档图片地址
        /// </summary>
        [Display(Name = "电子档图片地址")]
        public String ImageUrlAddress { get; set; }

        /// <summary>
        /// 批量展示备注
        /// </summary>
        [Display(Name = "批量展示备注")]
        public String ShowRemarks { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name = "入账时间")]
        public String EntryTime { get; set; }

        /// <summary>
        /// 入账业务员Id
        /// </summary>
        [Display(Name = "入账业务员Id")]
        public String EntryBusinessId { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员")]
        public String EntryBusiness { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public String EntryType { get; set; }

        /// <summary>
        /// 实际收款人
        /// </summary>
        [Display(Name = "实际收款人")]
        public String RealityCollectionPeople { get; set; }

        /// <summary>
        /// 实际收款人Id
        /// </summary>
        [Display(Name = "实际收款人Id")]
        public String RealityCollectionPeopleId { get; set; }

        /// <summary>
        /// 车辆使用状态
        /// </summary>
        [Display(Name = "车辆使用状态")]
        public String UseState { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Display(Name = "车类型")]
        public String CarType { get; set; }

        /// <summary>
        /// 是否直接生成电子档
        /// </summary>
        [Display(Name = "是否直接生成电子档")]
        public bool IsGenerated { get; set; }

        /// <summary>
        /// 是否拥有超级管理员的角色
        /// </summary>
        [Display(Name = "是否拥有超级管理员的角色")]
        public bool IsSuperAdminFlag { get; set; }

        /// <summary>
        /// 批量查询分隔符
        /// </summary>
        [Display(Name = "批量查询分隔符")]
        public String Separator { get; set; }

        /// <summary>
        /// 批量查询内容
        /// </summary>
        [Display(Name = "批量查询内容")]
        public String Content { get; set; }

        /// <summary>
        /// 字段
        /// </summary>
        [Display(Name = "字段")]
        public String Field { get; set; }

        /// <summary>
        /// 电子档类型 （image为图片，pdf为PDF文档）
        /// </summary>
        [Display(Name = "电子档类型 （image为图片，pdf为PDF文档）")]
        public String Type { get; set; }


        /// <summary>
        /// 异常时间字符串
        /// </summary>
        [Display(Name = "异常时间字符串")]
        public string AbnormalDateStr { get; set; }

        /// <summary>
        /// 优惠金额（默认0）
        /// </summary>
        [Display(Name = "优惠金额")]
        public decimal? PreferentialAmount { get; set; } = 0;

        /// <summary>
        /// 优惠月数（默认0）
        /// </summary>
        [Display(Name = "优惠月数")]
        public int PreferentialMonths { get; set; } = 0;

    }
}
