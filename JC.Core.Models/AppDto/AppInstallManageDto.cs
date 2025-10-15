using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AppDto
{
    //钉钉安装管理Dto
    public class AppInstallManageDto
    {
        // <summary>
        /// 主键Id
        /// </summary>
        [Display(Name = "主键Id")]
        public string Id { get; set; }

        // <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string Costomerunit { get; set; }

        // <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        public string ContactTel { get; set; }

        // <summary>
        /// 客户名字
        /// </summary>
        [Display(Name = "客户名字")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户付款情况
        /// </summary>
        [Display(Name = "客户付款情况")]
        public string CustomerPayment { get; set; }

        // <summary>
        /// 计划安装时间字符串
        /// </summary>
        [Display(Name = "计划安装时间字符串")]
        public string PlannedInstallationTimeString { get; set; }

        // <summary>
        /// 首次服务时间字符串
        /// </summary>
        [Display(Name = "首次服务时间字符串")]
        public string FirstServiceTimeString { get; set; }

        /// <summary>
        /// 计划安装数量
        /// </summary>
        [Display(Name = "计划安装数量")]
        public int PlanInstalledQuantity { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        [Display(Name = "安装费")]
        public decimal? InstallFee { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Display(Name = "服务费")]
        public decimal? ServiceFee { get; set; }

        /// <summary>
        /// 服务费单位（月/年） （下拉选择方式）
        /// </summary>
        [Display(Name = "服务费单位")]
        public string ServiceFeeUnit { get; set; }

        /// <summary>
        /// 缴费方式（月付/季度付/半年付/年付/2年付/3年付/4年付/5年付）（下拉选择方式）（字典里维护）
        /// </summary>
        [Display(Name = "缴费方式")]
        public string PaymentMode { get; set; }

        /// <summary>
        /// 显示车的计划安装数、派单数、安装数
        /// </summary>
        [Display(Name = "显示车的计划安装数、派单数、安装数")]
        public string Carsdetailext { get; set; }

        // <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        [Display(Name = "设备ID")]
        public string EquipmentId { get; set; }

        // <summary>
        /// 协调派单时间字符串
        /// </summary>
        [Display(Name = "协调派单时间字符串")]
        public string XTDistributeLeafletsTimeString { get; set; }

        // <summary>
        /// 业务负责人
        /// </summary>
        [Display(Name = "业务负责人")]
        public string Bussiness { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CostomerType { get; set; }

        // <summary>
        /// 业务负责人Id
        /// </summary>
        [Display(Name = "业务负责人Id")]
        public string BussinessId { get; set; }

        // <summary>
        /// 安装区域
        /// </summary>
        [Display(Name = "安装区域")]
        public string InstallLevelRegion { get; set; }

        /// <summary>
        /// 安装模式
        /// </summary>
        [Display(Name = "安装模式")]
        public string InstallationMode { get; set; }

        /// <summary>
        /// 安装标准
        /// </summary>
        [Display(Name = "安装标准")]
        public string InstallationStandard { get; set; }

        // <summary>
        /// 安装时间字符串
        /// </summary>
        [Display(Name = "安装时间字符串")]
        public string InstallTimeString { get; set; }

        // <summary>
        /// 异常时间字符串
        /// </summary>
        [Display(Name = "异常时间字符串")]
        public string AbnormaltimeString { get; set; }

        // <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        public string ThisDriverTel { get; set; }

        // <summary>
        /// 联系人
        /// </summary>
        [Display(Name = "联系人")]
        public string ThisContact { get; set; }

        /// <summary>
        /// 本次联系人姓名
        /// </summary>
        [Display(Name = "本次联系人姓名")]
        /// 
        public string ThisContactName { get; set; }

        // <summary>
        /// 安装车辆数
        /// </summary>
        [Display(Name = "安装车辆数")]
        public int InstallCarNum { get; set; }

        /// <summary>
        /// 是否带证明
        /// </summary>
        [Display(Name = "是否带证明")]
        public string IsTakeProve { get; set; }

        /// <summary>
        /// 是否带合同
        /// </summary>
        [Display(Name = "是否带合同")]
        public string IsTakeContract { get; set; }

        /// <summary>
        /// 是否需要转网
        /// </summary>
        [Display(Name = "是否需要转网")]
        public string IsNeedTurnTheNet { get; set; }

        /// <summary>
        /// 是否搜集货运资料
        /// </summary>
        [Display(Name = "是否搜集货运资料")]
        public string IsCollectFreightInfo { get; set; }

        /// <summary>
        /// 是否需要技术到现场
        /// </summary>
        [Display(Name = "是否需要技术到现场")]
        public string YNTechnologyScene { get; set; }

        /// <summary>
        /// 现场要求
        /// </summary>
        [Display(Name = "现场要求")]
        public string SiteRequirements { get; set; }

        /// <summary>
        /// 是否上平台
        /// </summary>
        [Display(Name = "是否上平台")]
        public string OnThePlatform { get; set; }

        /// <summary>
        /// 新老客户
        /// </summary>
        [Display(Name = "新老客户")]
        public string NewAndOldCostomer { get; set; }

        /// <summary>
        /// 车百路账号
        /// </summary>
        [Display(Name = "车百路账号")]
        public string ChebaiRoadAccountNumber { get; set; }

        // <summary>
        /// 平台名称
        /// </summary>
        [Display(Name = "平台名称")]
        public string PlatformName { get; set; }

        /// <summary>
        /// 平台要求
        /// </summary>
        [Display(Name = "平台要求")]
        public string PlatformRequirement { get; set; }

        /// <summary>
        /// 平台备注
        /// </summary>
        [Display(Name = "平台备注")]
        public string PTRemarks { get; set; }

        /// <summary>
        /// 是否需要仓库备货
        /// </summary>
        [Display(Name = "是否需要仓库备货")]
        public string YNCKStockUp { get; set; }

        /// <summary>
        /// 是否已备货
        /// </summary>
        [Display(Name = "是否已备货")]
        public string IsStock { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        [Display(Name = "下单人")]
        public string OaOperator { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [Display(Name = "下单时间")]
        public string Ordertimestring { get; set; }

        /// <summary>
        /// 任务类型（报表、销售、报停、退网）
        /// </summary>
        [Display(Name = "任务类型")]
        public string TaskType { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        [Display(Name = "客户单位")]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 任务描述
        /// </summary>
        [Display(Name = "任务描述")]
        public string TaskDescribe { get; set; }

        /// <summary>
        /// 客服处理状态（已处理、跟进）
        /// </summary>
        [Display(Name = "客服处理状态")]
        public string CustomerHandleState { get; set; }

        /// <summary>
        /// 客服跟进情况（内容+操作人+操作时间）
        /// </summary>
        [Display(Name = "客服跟进情况")]
        public string CostomerFollowSituation { get; set; }

        /// <summary>
        /// 车类型【行业车或是个人车辆】
        /// </summary>
        [Display(Name = "车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 已安装的数量
        /// </summary>
        [Display(Name = "已安装的数量")]
        public string Installedcount { get; set; }

        /// <summary>
        /// 已派单的数量
        /// </summary>
        [Display(Name = "已派单的数量")]
        public string FinishDispatchQuantity { get; set; }

        /// <summary>
        /// 设备类型名字
        /// </summary>
        [Display(Name = "设备类型名字")]
        public string TypeName { get; set; }

        /// <summary>
        /// 设备数量
        /// </summary>
        [Display(Name = "设备数量")]
        public string TypeNum { get; set; }

        /// <summary>
        /// 设备信息
        /// </summary>
        [Display(Name = "设备信息")]
        public string EquipmentShowStr { get; set; }

        /// <summary>
        /// 设备名字字符串
        /// </summary>
        [Display(Name = "设备名字字符串")]
        public string EquipmentNameStr { get; set; }

        /// <summary>
        /// 设备数量字符串
        /// </summary>
        [Display(Name = "设备数量字符串")]
        public string EquipmentNumStr { get; set; }

        /// <summary>
        /// 常规配件信息
        /// </summary>
        [Display(Name = "常规配件信息")]
        public string RoutineFittingsShowStr { get; set; }

        /// <summary>
        /// 常规配件信息字符串
        /// </summary>
        [Display(Name = "常规配件信息字符串")]
        public string RoutineFittingsNameStr { get; set; }

        /// <summary>
        /// 常规配件数量字符串
        /// </summary>
        [Display(Name = "常规配件数量字符串")]
        public string RoutineFittingsNumStr { get; set; }

        /// <summary>
        /// 摄像头配件信息
        /// </summary>
        [Display(Name = "摄像头配件信息")]
        public string CameraFittingsShowStr { get; set; }

        /// <summary>
        /// 摄像头配件信息字符串
        /// </summary>
        [Display(Name = "摄像头配件信息字符串")]
        public string CameraFittingsNameStr { get; set; }

        /// <summary>
        /// 摄像头配件数量字符串
        /// </summary>
        [Display(Name = "摄像头配件数量字符串")]
        public string CameraFittingsNumStr { get; set; }

        /// <summary>
        /// 存储配件信息
        /// </summary>
        [Display(Name = "存储配件信息")]
        public string StorageFittingsShowStr { get; set; }

        /// <summary>
        /// 存储配件信息字符串
        /// </summary>
        [Display(Name = "存储配件信息字符串")]
        public string StorageFittingsNameStr { get; set; }

        /// <summary>
        /// 存储配件数量字符串
        /// </summary>
        [Display(Name = "存储配件数量字符串")]
        public string StorageFittingsNumStr { get; set; }

        /// <summary>
        /// 车辆信息
        /// </summary>
        [Display(Name = "车辆信息")]
        public string CarMessageStr { get; set; }

        /// <summary>
        /// 旧车牌号字符串
        /// </summary>
        [Display(Name = "旧车牌号字符串")]
        public string UsedCarStr { get; set; }

        /// <summary>
        /// 车牌号字符串
        /// </summary>
        [Display(Name = "车牌号字符串")]
        public string CarNumStr { get; set; }

        /// <summary>
        /// 车主认证号码字符串
        /// </summary>
        [Display(Name = "车主认证号码字符串")]
        public string OwnerPhoneStr { get; set; }

        /// <summary>
        /// 车架号字符串
        /// </summary>
        [Display(Name = "车架号字符串")]
        public string FrameNumBerStr { get; set; }

        /// <summary>
        /// 设备ID字符串
        /// </summary>
        [Display(Name = "设备ID字符串")]
        public string EquipmentIdStr { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [Display(Name = "设备型号")]
        public string EquipmentModel { get; set; }

        /// <summary>
        /// 车辆资料是否齐全字符串
        /// </summary>
        [Display(Name = "车辆资料是否齐全字符串")]
        public string CarInfoiscompleteStr { get; set; }

        /// <summary>
        /// 货运资料是否备齐字符串
        /// </summary>
        [Display(Name = "货运资料是否备齐字符串")]
        public string ZlsfbqStr { get; set; }

        /// <summary>
        /// CKSIMInfo表id
        /// </summary>
        [Display(Name = "CKSIMInfo表id")]
        public string CKSIMInfoId { get; set; }

        /// <summary>
        /// SIM卡号
        /// </summary>
        [Display(Name = "SIM卡号")]
        public string SimNumber { get; set; }

        /// <summary>
        /// 合同号
        /// </summary>
        [Display(Name = "合同号")]
        public string ContractNo { get; set; }

        /// <summary>
        /// 证明编号
        /// </summary>
        [Display(Name = "证明编号")]
        public string CertificateNo { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        [Display(Name = "车架号")]
        public string FrameNumber { get; set; }

        /// <summary>
        /// 是否上货运
        /// </summary>
        [Display(Name = "是否上货运")]
        public string YNPlatformNameHY { get; set; }

        /// <summary>
        /// 货运资料是否备齐
        /// </summary>
        [Display(Name = "货运资料是否备齐")]
        public string ZLSFBQ { get; set; }

        /// <summary>
        /// 项目负责人
        /// </summary>
        [Display(Name = "项目负责人")]
        public string XMPerson { get; set; }

        /// <summary>
        /// 协调是否派单
        /// </summary>
        [Display(Name = "协调是否派单")]
        public string XTYNDistributeLeaflets { get; set; }


        /// <summary>
        /// 协调是否派单跟技服名称
        /// </summary>
        [Display(Name = "协调是否派单跟技服名称")]
        public string XTYNDistributeLeafletsAndWorkMan { get; set; }

        /// <summary>
        /// 派单协调
        /// </summary>
        [Display(Name = "派单协调")]
        public string PdCoordinate { get; set; }

        /// <summary>
        /// 协调派单时间字符串
        /// </summary>
        [Display(Name = "协调派单世家字符串")]
        public string XTDistributeLeafletsTimeStr { get; set; }

        /// <summary>
        /// 派单-安装级别
        /// </summary>
        [Display(Name = "派单-安装级别")]
        public string InstallLevel { get; set; }

        /// <summary>
        /// 派单-安装时间字符串
        /// </summary>
        [Display(Name = "派单-安装时间字符串")]
        public string InstallTimeStr { get; set; }

        /// <summary>
        /// 安装人
        /// </summary>
        [Display(Name = "安装人")]
        public string InstallersPeople { get; set; }

        /// <summary>
        /// 安装联系电话
        /// </summary>
        [Display(Name = "安装联系电话")]
        public string VehicleUserPhone { get; set; }

        /// <summary>
        /// 技术是否结单(已结单/未结单)
        /// </summary>
        [Display(Name = "技术是否结单(已结单/未结单)")]
        public string JSYNComplete { get; set; }

        /// <summary>
        /// 技服是否安装(技服的完成状态)
        /// </summary>
        [Display(Name = "技服是否安装(技服的完成状态)")]
        public string JFSFWCAZ { get; set; }

        /// <summary>
        /// 技服完成时间字符串
        /// </summary>
        [Display(Name = "技服完成时间字符串")]
        public string JFCompleteTimeStr { get; set; }

        /// <summary>
        /// 协调是否审核
        /// </summary>
        [Display(Name = "协调是否审核")]
        public string XTYNExamine { get; set; }

        /// <summary>
        /// 审核协调
        /// </summary>
        [Display(Name = "审核协调")]
        public string ShCoordinate { get; set; }

        /// <summary>
        /// 审核完成时间字符串
        /// </summary>
        [Display(Name = "审核完成时间字符串")]
        public string ShCompleteTimeStr { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public string CarNumber { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        [Display(Name = "车队名称")]
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 车队联系人
        /// </summary>
        [Display(Name = "车队联系人")]
        public string MotorCadeTel { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Display(Name = "异常类型")]
        public string AbnormalType { get; set; }

        /// <summary>
        /// 异常时间字符串
        /// </summary>
        [Display(Name = "异常时间字符串")]
        public string AbnormalTimeStr { get; set; }

        /// <summary>
        /// 异常时长
        /// </summary>
        [Display(Name = "异常时长")]
        public string AbnormalDate { get; set; }

        /// <summary>
        /// 是否安排维护
        /// </summary>
        [Display(Name = "是否安排维护")]
        public string IsMaintain { get; set; }

        /// <summary>
        /// 技术是否完成
        /// </summary>
        [Display(Name = "技术是否完成")]
        public string IsOver { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Display(Name = "客户级别")]
        public string CostomerLevel { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [Display(Name = "区域")]
        public string Area { get; set; }

        /// <summary>
        /// 维护级别
        /// </summary>
        [Display(Name = "维护级别")]
        public string Maintainlevel { get; set; }

        /// <summary>
        /// 维护日期字符串
        /// </summary>
        [Display(Name = "维护日期字符串")]
        public string MaintainDateStr { get; set; }

        /// <summary>
        /// 派单日期字符串
        /// </summary>
        [Display(Name = "派单日期字符串")]
        public string DetailsDateStr { get; set; }

        /// <summary>
        /// 派单人
        /// </summary>
        [Display(Name = "派单人")]
        public string DetailsName { get; set; }

        /// <summary>
        /// 设备种类
        /// </summary>
        [Display(Name = "设备种类")]
        public string SBType { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [Display(Name = "设备类型")]
        public string SBLX { get; set; }

        /// <summary>
        /// 录单人
        /// </summary>
        [Display(Name = "录单人")]
        public string Recorder { get; set; }

        /// <summary>
        /// 维护日期字符串
        /// </summary>
        [Display(Name = "维护日期字符串")]
        public string RecorderTimeStr { get; set; }

        /// <summary>
        /// 安装联系电话
        /// </summary>
        [Display(Name ="安装联系电话")]
        public string VehicleOwnerTel { get; set; }


        /// <summary>
        /// 车辆启动联系电话
        /// </summary>
        [Display(Name = "车辆启动联系电话")]
        public string VehicleContact { get; set; }

        /// <summary>
        /// 安装地址
        /// </summary>
        [Display(Name = "安装地址")]
        public string InstallAddress { get; set; }

        /// <summary>
        /// 代收金额
        /// </summary>
        [Display(Name = "代收金额")]
        public string CollectingAmount { get; set; }

        /// <summary>
        /// 注意事项
        /// </summary>
        [Display(Name = "注意事项")]
        public string Attention { get; set; }

        /// <summary>
        /// 金额备注
        /// </summary>
        [Display(Name = "金额备注")]
        public string AmountRemarks { get; set; }

        /// <summary>
        /// 新建账号
        /// </summary>
        [Display(Name = "新建账号")]
        public string NewAccount { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        [Display(Name = "隶属车队")]
        public string SubjectionMotorcade { get; set; }

        /// <summary>
        /// 是否查阅
        /// </summary>
        [Display(Name = "是否查阅")]
        public string YNConsult { get; set; }

        /// <summary>
        /// 是否异常单
        /// </summary>
        [Display(Name = "是否异常单")]
        public string InstallAbnormal { get; set; }

        /// <summary>
        /// 下单时间字符串
        /// </summary>
        [Display(Name = "下单时间字符串")]
        public string CreateDateTimeString { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        [Display(Name = "下单人")]
        public string Creator { get; set; }

        /// <summary>
        /// 技服1
        /// </summary>
        [Display(Name = "技服1")]
        public string WorkMan { get; set; }

        /// <summary>
        /// 技服2
        /// </summary>
        [Display(Name = "技服2")]
        public string WorkMan2 { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        [Display(Name = "负责人")]
        public string DutyMan { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        [Display(Name = "故障描述")]
        public string TroubleMess { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        [Display(Name = "维护注意事项")]
        public string MaintainMatter { get; set; }

        /// <summary>
        /// 本次跟进情况
        /// </summary>
        [Display(Name = "本次跟进情况")]
        public string ThisMaintainMess { get; set; }

        /// <summary>
        /// 故障类型
        /// </summary>
        [Display(Name = "故障类型")]
        public string FaultType { get; set; }

        /// <summary>
        /// 异常情况
        /// </summary>
        [Display(Name = "异常情况")]
        public string AbnormalSituation { get; set; }

        /// <summary>
        /// 下次预约时间字符串
        /// </summary>
        [Display(Name = "下次预约时间字符串")]
        public string NexTimeOfAppointmentStr { get; set; }

        /// <summary>
        /// 技术建议
        /// </summary>
        [Display(Name = "技术建议")]
        public string TechnicalProposal { get; set; }

        /// <summary>
        /// 油针（长宽高）
        /// </summary>
        [Display(Name = "油针（长宽高）")]
        public string OilNeedle { get; set; }

        /// <summary>
        /// 异常备注
        /// </summary>
        [Display(Name = "异常备注")]
        public string AbnormalRegister { get; set; }

        /// <summary>
        /// 技服备注
        /// </summary>
        [Display(Name = "技服备注")]
        public string JFRemarks { get; set; }

        /// <summary>
        /// 是否收款
        /// </summary>
        [Display(Name = "是否收款")]
        public string CollectionOrNot { get; set; }

        /// <summary>
        /// 收款金额
        /// </summary>
        [Display(Name = "收款金额")]
        public string AmountCollectedStr { get; set; }

        /// <summary>
        /// 未收款原因
        /// </summary>
        [Display(Name = "未收款原因")]
        public string UncollectedReason { get; set; }

        /// <summary>
        /// 近半月安装未完成
        /// </summary>
        [Display(Name = "近半月未完成")]
        public int NearHalfMonthNotFinishInstallTaskCount { get; set; }

        /// <summary>
        /// 超半月安装未完成
        /// </summary>
        [Display(Name = "超半月安装未完成")]
        public int SurpassHalfMonthNotFinishInstallTaskCount { get; set; }

        /// <summary>
        /// 超一个月安装未完成
        /// </summary>
        [Display(Name = "超一个月未完成")]
        public int SurpassOneMonthNotFinishInstallTaskCount { get; set; }

        /// <summary>
        /// 近一周维护未完成
        /// </summary>
        [Display(Name = "近一周维护未完成")]
        public int NearOneWeekNotFinishMaintenanceTaskCount { get; set; }

        /// <summary>
        /// 超一周维护未完成
        /// </summary>
        [Display(Name = "超一周维护未完成")]
        public int SurpassOneWeekNotFinishMaintenanceTaskCount { get; set; }

        /// <summary>
        /// 超半个月维护未完成
        /// </summary>
        [Display(Name = "超半个月维护未完成")]
        public int SurpassHalfMonthNotFinishMaintenanceTaskCount { get; set; }
    }
}
