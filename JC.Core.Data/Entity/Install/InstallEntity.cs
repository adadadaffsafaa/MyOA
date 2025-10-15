using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity.XJData
{
    /// <summary>
    /// 新装表Entity
    /// </summary>
    [Description("新装信息表")]
    public class InstallEntity : BaseEntity
    {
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
        public string Bussiness { get; set; }

        /// <summary>
        /// 客户名称 
        /// </summary>
        [Description("客户姓名")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Description("联系电话")]
        public string ContactTel { get; set; }

        /// <summary>
        /// 车主电话
        /// </summary>
        [Description("车主电话")]
        public string VehicleOwnerTel { get; set; }

        /// <summary>
        /// 客户单位名称Id
        /// </summary>
        [Description("客户单位名称Id")]
        public string CostomerunitId { get; set; }

        /// <summary>
        /// 客户单位名称
        /// </summary>
        [Description("客户单位名称")]
        public string Costomerunit { get; set; }

        /// <summary>
        /// 安装区域
        /// </summary>
        [Description("安装区域")]
        public string InstallArea { get; set; }

        /// <summary>
        /// 安装地址
        /// </summary>
        [Description("安装地址")]
        public string InstallAddress { get; set; }

        /// <summary>
        /// 安装异常
        /// </summary>
        [Description("安装异常")]
        public string InstallAbnormal { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 设备名称ID
        /// </summary>
        [Description("设备名称ID")]
        public string EquipmentID { get; set; }

        /// <summary>
        /// 设备名称,与仓库通用设备名称
        /// </summary>
        [Description("设备名称")]
        public string Equipment { get; set; }

        /// <summary>
        /// 常规配件ID
        /// </summary>
        [Description("常规配件ID")]
        public string RegularAccessoriesID { get; set; }

        /// <summary>
        /// 常规配件
        /// </summary>
        [Description("常规配件")]
        public string RegularAccessories { get; set; }

        /// <summary>
        /// 摄像头配件ID
        /// </summary>
        [Description("摄像头配件ID")]
        public string CameraAccessoriesID { get; set; }

        /// <summary>
        /// 摄像头配件
        /// </summary>
        [Description("摄像头配件")]
        public string CameraAccessories { get; set; }

        /// <summary>
        /// 存储配件ID
        /// </summary>
        [Description("存储配件ID")]
        public string StorageAccessoriesID { get; set; }

        /// <summary>
        /// 存储配件
        /// </summary>
        [Description("存储配件")]
        public string StorageAccessories { get; set; }

        /// <summary>
        /// 安装模式
        /// </summary>
        [Description("安装模式")]
        public string InstallationMode { get; set; }

        /// <summary>
        /// 安装标准
        /// </summary>
        [Description("安装标准")]
        public string InstallationStandard { get; set; }

        /// <summary>
        /// 现场要求
        /// </summary>
        [Description("现场要求")]
        public string SiteRequirements { get; set; }

        /// <summary>
        /// 客户付款情况
        /// </summary>
        [Description("客户付款情况")]
        public string CustomerPayment { get; set; }

        /// <summary>
        /// 代收金额
        /// </summary>
        [Display(Name = "代收金额")]
        public decimal? CollectingAmount { get; set; }

        /// <summary>
        /// 是否带证明
        /// </summary>
        [Display(Name = "是否带证明")]
        public bool IsTakeProve { get; set; }

        /// <summary>
        /// 是否带合同
        /// </summary>
        [Display(Name = "是否带合同")]
        public bool IsTakeContract { get; set; }

        /// <summary>
        /// 是否需要转网
        /// </summary>
        [Display(Name = "是否需要转网")]
        public bool IsNeedTurnTheNet { get; set; }

        /// <summary>
        /// 是否搜集货运资料
        /// </summary>
        [Display(Name = "是否搜集货运资料")]
        public bool IsCollectFreightInfo { get; set; }

        /// <summary>
        /// 计划安装时间
        /// </summary>
        [Description("计划安装时间")]
        public DateTime? PlannedInstallationTime { get; set; }

        /// <summary>
        /// 安装数量
        /// </summary>
        [Description("安装数量")]
        public int InstalledQuantity { get; set; }

        /// <summary>
        /// 注意事项
        /// </summary>
        [Description("注意事项")]
        public string Attention { get; set; }

        /// <summary>
        /// 新装备注
        /// </summary>
        [Description("新装备注")]
        public string XZRemarks { get; set; }

        /// <summary>
        /// 新装-是否退回
        /// </summary>
        [Description("新装是否退回")]
        public string XZISTH { get; set; }

        /// <summary>
        /// 派单-安装级别
        /// </summary>
        [Description("安装级别")]
        public string installLevel { get; set; }

        //----------------------仓库--------------------
        /// <summary>
        /// 设备名称备货数量
        /// </summary>
        [Description("设备名称备货数量")]
        public string EquipmentNumber { get; set; }

        /// <summary>
        /// 常规配件备货数量
        /// </summary>
        [Description("常规配件备货数量")]
        public string RegularAccessoriesNumber { get; set; }

        /// <summary>
        /// 摄像头配件备货数量
        /// </summary>
        [Description("摄像头配件备货数量")]
        public string CameraAccessoriesNumber { get; set; }

        /// <summary>
        /// 存储配件备货数量
        /// </summary>
        [Description("存储配件备货数量")]
        public string StorageAccessoriesNumber { get; set; }

        /// <summary>
        /// 计划完成备货时间
        /// </summary>
        [Description("计划完成备货时间")]
        public DateTime? PlannedCSTime { get; set; }

        /// <summary>
        /// 备货是否完整
        /// </summary>
        [Description("备货是否完整")]
        public bool CompleteStock { get; set; }

        /// <summary>
        /// 预计到货时间
        /// </summary>
        [Description("预计到货时间")]
        public DateTime? ExpectedArrivalTime { get; set; }

        /// <summary>
        /// 仓库备注
        /// </summary>
        [Description("仓库备注")]
        public string CKRemarks { get; set; }

        /// <summary>
        /// 仓库-是否退回
        /// </summary>
        [Description("仓库是否退回")]
        public string CKISTH { get; set; }

        //----------------------平台--------------------
        /// <summary>
        /// 平台名称
        /// </summary>
        [Description("平台名称")]
        public string PlatformName { get; set; }

        /// <summary>
        /// 平台要求
        /// </summary>
        [Description("平台要求")]
        public string PlatformRequirement { get; set; }

        /// <summary>
        /// 新老客户
        /// </summary>
        [Description("新老客户")]
        public string NewAndOldCostomer { get; set; }

        /// <summary>
        /// 新建账号
        /// </summary>
        [Description("新建账号")]
        public string NewAccount { get; set; }

        /// <summary>
        /// 加入账号
        /// </summary>
        [Description("加入账号")]
        public string JoinAccount { get; set; }

        /// <summary>
        /// 启动车辆联系电话
        /// </summary>
        [Description("启动车辆联系电话")]
        public string VehicleContact { get; set; }

        /// <summary>
        /// 加入平台
        /// </summary>
        [Description("加入平台")]
        public string JoinPlatform { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        [Description("隶属车队")]
        public string SubjectionMotorcade { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        [Description("车架号")]
        public string FrameNumber { get; set; }

        /// <summary>
        /// 计划安装数量
        /// </summary>
        [Description("计划安装数量")]
        public int PlanInstalledQuantity { get; set; }

        /// <summary>
        /// 开始安装时间
        /// </summary>
        [Description("开始安装时间")]
        public DateTime? StartInstallationTime { get; set; }

        /// <summary>
        /// 开始安装时间
        /// </summary>
        [Description("开始安装时间")]
        public string StartInstallationTimestring { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        [Description("下单人")]
        public string OaOperator { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [Description("下单时间")]
        public DateTime? Ordertime { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [Description("下单时间")]
        public string Ordertimestring { get; set; }

        /// <summary>
		/// 协调结单时间
		/// </summary>
        [Description("协调结单时间")]
        public DateTime? JdDistributeLeafletsTime { get; set; }
        public string JdDistributeLeafletsTimestring { get; set; }

        /// <summary>
        /// 跟进-结单协调
        /// </summary>
        [Description("结单协调")]
        public string Coordinate { get; set; }

        /// <summary>
        /// 跟进情况
        /// </summary>
        [Description("跟进情况")]
        public string followup { get; set; }

        /// <summary>
        /// 派单说明
        /// </summary>
        [Description("派单说明")]
        public string DispatchInstructions { get; set; }

        /// <summary>
        /// 历史跟进情况
        /// </summary>
        [Description("历史跟进情况")]
        public string Historicalfollowup { get; set; }

        /// <summary>
        /// 是否已备货
        /// </summary>
        [Description("是否已备货")]
        public string IsStock { get; set; }

        /// <summary>
        /// 是否已派单
        /// </summary>
        [Description("是否已派单")]
        public string IsdistributeLeaflets { get; set; }

        /// <summary>
        /// 是否上平台
        /// </summary>
        [Description("是否上平台")]
        public string OnThePlatform { get; set; }

        /// <summary>
        /// 平台备注
        /// </summary>
        [Description("平台备注")]
        public string PTRemarks { get; set; }

        /// <summary>
        /// 平台-是否退回
        /// </summary>
        [Description("平台是否退回")]
        public string PTISTH { get; set; }

        /// <summary>
        /// 是否结单
        /// </summary>
        [Description("是否结单")]
        public string Iscomplete { get; set; }

        /// <summary>
        /// 平台处理情况
        /// </summary>
        [Description("平台处理情况")]
        public string PtTreatment { get; set; }

        /// <summary>
        /// 开始审核日期
        /// </summary>
        [Description("开始审核日期")]
      
        public DateTime? ShStartTime { get; set; }

        /// <summary>
        ///平台开始日期
        /// </summary>

        [Description("平台开始日期")]
        public DateTime? PtStartTime { get; set; }

        //----------------------财务对接添加字段--------------------

        /// <summary>
        /// 第二车牌号
        /// </summary>
        [Description("第二车牌号")]
        public string SecondCarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Description("自编号")]
        public string SelfMadeNumber { get; set; }

        /// <summary>
        /// 车载号（终端ID号）
        /// </summary>
        [Description("车载号（终端ID号）")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 平台类别（车百路、爱车等）（下拉选择方式）（字典里维护）
        /// </summary>
        [Description("平台类别")]
        public string PlatformType { get; set; }

        /// <summary>
        /// 是否开证明（true、是  false、否  默认否）  bool  （下拉选择方式）
        /// </summary>
        [Description("是否开证明")]
        public bool IsProve { get; set; }

        /// <summary>
        /// 证明开始时间
        /// </summary>
        [Description("证明开始时间")]
        public DateTime? ProveStartDate { get; set; }

        /// <summary>
        /// 证明截止时间
        /// </summary>
        [Description("证明截止时间")]
        public DateTime? ProveEndDate { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Description("服务费")]
        public decimal? ServiceFee { get; set; }

        /// <summary>
        /// 服务费单位（月/年） （下拉选择方式）
        /// </summary>
        [Description("服务费单位")]
        public string ServiceFeeUnit { get; set; }

        /// <summary>
        /// 缴费方式（月付/季度付/半年付/年付/2年付/3年付/4年付/5年付）（下拉选择方式）（字典里维护）
        /// </summary>
        [Description("缴费方式")]
        public string PaymentMode { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        [Description("安装费")]
        public decimal? InstallFee { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Description("入账金额")]
        public decimal? EntryAmount { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Description("下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Description("入账时间")]
        public DateTime? EntryDate { get; set; }

        /// <summary>
        /// 入账方式（微信/工行/公户/POS等）（下拉选择方式）（字典里维护）
        /// </summary>
        [Description("入账方式")]
        public string EntryType { get; set; }

        /// 2020-12-17
        /// <summary>
        /// 巡检区域
        /// </summary>
        [Description("巡检区域")]
        public string xJAreaName { get; set; }

        //2020-12-25
        /// <summary>
        /// 数量是否异常
        /// </summary>
        [Description("数量是否异常")]
        public string NumberYNAbnormal { get; set; }

        //2020-12-30
        /// <summary>
        /// 是否查阅
        /// </summary>
        [Description("是否查阅")]
        public string YNConsult { get; set; }

        /// <summary>
        /// 是否解锁编辑
        /// </summary>
        [Description("是否解锁编辑")]
        public string YNUnlocking { get; set; }

        //2021-1-4
        /// <summary>
        /// 是否上货运
        /// </summary>
        [Description("是否上货运")]
        public string YNPlatformNameHY { get; set; }

        //2021-1-7
        /// <summary>
        /// 货运资料是否备齐
        /// </summary>
        [Description("货运资料是否备齐")]
        public bool HYZLSFBQ { get; set; }

        /// <summary>
        /// 上传附件
        /// </summary>
        [Description("附件")]
        public string Enclosure { get; set; }

        //2021-1-13
        /// <summary>
        /// 是否需要技术到现场
        /// </summary>
        [Description("是否需要技术到现场")]
        public bool YNTechnologyScene { get; set; }

        /// <summary>
        /// 是否需要仓库备货
        /// </summary>
        [Description("是否需要仓库备货")]
        public bool YNCKStockUp { get; set; }

        /// <summary>
        /// 车类型【行业车或是个人车辆】
        /// </summary>
        [Description("车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }

        /// <summary>
        /// 首次服务时间
        /// </summary>
        [Description("首次服务时间")]
        public DateTime? FirstServiceTime { get; set; }

        /// <summary>
        /// 金额备注
        /// </summary>
        [Description("金额备注")]
        public string AmountRemarks { get; set; }

        /// <summary>
        /// 协调是否短信通知
        /// </summary>
        [Description("协调是否短信通知")]
        public int CoordinateIsSmsNotice { get; set; }

        /// <summary>
        /// 协调短信通知电话
        /// </summary>
        [Description("协调短信通知电话")]
        public string CoordinateSmsNoticeTelephone { get; set; }

        ////_________________表关联________________
        ///// <summary>
        ///// 安装表关联ID：从
        ///// </summary>
        //[Description("子表")]
        //public virtual IList<CKSIMInfoEntity> CKSIMInfo { get; set; }

    }
}
